<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;

class GarageController extends Controller
{
    private $endpoint;
    private $region = 'garage';
    private $bucket;
    private $accessKey;
    private $secretKey;

    public function __construct()
    {
        $this->endpoint = env('AWS_ENDPOINT', 'http://garage_storage:3900');
        $this->accessKey = env('AWS_ACCESS_KEY_ID', 'minioadmin');
        $this->secretKey = env('AWS_SECRET_ACCESS_KEY', 'minioadmin');
        $this->bucket = env('AWS_BUCKET', 'laravel-assets');
    }

    public function index()
    {
        try {
            $this->ensureBucketExists();
            $files = $this->listFiles();
            return view('upload', ['files' => $files]);
        } catch (\Exception $e) {
            return view('upload', [
                'files' => [],
                'error' => 'Erreur de connexion à Garage: ' . $e->getMessage()
            ]);
        }
    }

    public function store(Request $request)
    {
        try {
            $this->ensureBucketExists();

            if (!$request->hasFile('file')) {
                return response()->json(['error' => 'Aucun fichier fourni'], 400);
            }

            $file = $request->file('file');
            $filename = time() . '_' . $file->getClientOriginalName();

            $this->uploadFile($filename, $file);

            // ✅ Attendre que le fichier soit vraiment disponible
            sleep(1);
            $uploadedFile = $this->getFileInfo($filename);

            if (!$uploadedFile) {
                throw new \Exception('Fichier uploadé mais non trouvé dans Garage');
            }

            return response()->json([
                'success' => true,
                'key' => $uploadedFile['key'],
                'name' => basename($uploadedFile['key']),
                'size' => $uploadedFile['size'],
                'lastModified' => $uploadedFile['lastModified'],
                'url' => $uploadedFile['url']
            ]);
        } catch (\Exception $e) {
            return response()->json(['error' => $e->getMessage()], 500);
        }
    }

    public function delete(Request $request, $filename)
    {
        try {
            $this->deleteFile($filename);
            sleep(1); // ✅ Attendre la suppression
            return response()->json(['success' => true]);
        } catch (\Exception $e) {
            return response()->json(['error' => $e->getMessage()], 500);
        }
    }

    public function download($filename)
    {
        try {
            $decodedFilename = urldecode($filename);
            $fileData = $this->getFileFromGarage($decodedFilename);
            
            return response($fileData, 200)
                ->header('Content-Type', 'application/octet-stream')
                ->header('Content-Disposition', 'attachment; filename="' . addslashes($decodedFilename) . '"')
                ->header('Content-Length', strlen($fileData));
        } catch (\Exception $e) {
            return response()->json(['error' => $e->getMessage()], 500);
        }
    }

    public function view($filename)
    {
        try {
            $decodedFilename = urldecode($filename);
            $fileData = $this->getFileFromGarage($decodedFilename);
            
            // Détecter le type MIME basé sur l'extension
            $ext = strtolower(pathinfo($decodedFilename, PATHINFO_EXTENSION));
            $mimeTypes = [
                'jpg' => 'image/jpeg',
                'jpeg' => 'image/jpeg',
                'png' => 'image/png',
                'gif' => 'image/gif',
                'webp' => 'image/webp',
                'svg' => 'image/svg+xml',
                'pdf' => 'application/pdf',
                'txt' => 'text/plain',
                'mp3' => 'audio/mpeg',
                'mp4' => 'video/mp4',
                'webm' => 'video/webm',
            ];
            
            $mimeType = $mimeTypes[$ext] ?? 'application/octet-stream';
            
            return response($fileData, 200)
                ->header('Content-Type', $mimeType)
                ->header('Content-Disposition', 'inline; filename="' . addslashes($decodedFilename) . '"')
                ->header('Content-Length', strlen($fileData));
        } catch (\Exception $e) {
            return response()->json(['error' => $e->getMessage()], 500);
        }
    }

    private function makeRequest($method, $path, $body = null, $headers = [], $retries = 3)
    {
        $url = $this->endpoint . $path;
        $lastError = null;

        for ($attempt = 0; $attempt < $retries; $attempt++) {
            try {
                // Create date header
                $dateTime = new \DateTime('now', new \DateTimeZone('UTC'));
                $amzDate = $dateTime->format('Ymd\THis\Z');
                $datestamp = $dateTime->format('Ymd');

                // Add required headers
                $bodyForHash = $body ?? '';
                $contentHash = hash('sha256', $bodyForHash);
                $headers['X-Amz-Content-Sha256'] = $contentHash;
                $headers['X-Amz-Date'] = $amzDate;

                // Extract hostname from endpoint for signature
                $urlParts = parse_url($this->endpoint);
                $hostname = $urlParts['host'];
                if (isset($urlParts['port'])) {
                    $hostname .= ':' . $urlParts['port'];
                }

                // Add auth header
                $authHeader = $this->getAuthHeader($method, $path, $headers, $bodyForHash, $hostname, $amzDate, $datestamp);
                $headers['Authorization'] = $authHeader;

                $ch = curl_init($url);
                curl_setopt($ch, CURLOPT_CUSTOMREQUEST, $method);
                curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
                curl_setopt($ch, CURLOPT_TIMEOUT, 300);
                curl_setopt($ch, CURLOPT_CONNECTTIMEOUT, 30);

                $headerArray = [];
                foreach ($headers as $key => $value) {
                    $headerArray[] = "$key: $value";
                }
                curl_setopt($ch, CURLOPT_HTTPHEADER, $headerArray);

                if ($body !== null) {
                    curl_setopt($ch, CURLOPT_POSTFIELDS, $body);
                }

                $response = curl_exec($ch);
                $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
                $curlError = curl_error($ch);
                curl_close($ch);

                if ($curlError) {
                    throw new \Exception("cURL Error: $curlError");
                }

                if ($httpCode >= 400) {
                    throw new \Exception("Garage error: HTTP $httpCode - $response");
                }

                return $response;
            } catch (\Exception $e) {
                $lastError = $e;
                if ($attempt < $retries - 1) {
                    usleep(500000); // ✅ Attendre 500ms avant retry
                }
            }
        }

        throw $lastError;
    }

    private function getAuthHeader($method, $path, $headers, $body = '', $hostname = 'garage_storage:3900', $amzDate = '', $datestamp = '')
    {
        if (empty($amzDate)) {
            $dateTime = new \DateTime('now', new \DateTimeZone('UTC'));
            $amzDate = $dateTime->format('Ymd\THis\Z');
            $datestamp = $dateTime->format('Ymd');
        }

        $credentialScope = "$datestamp/$this->region/s3/aws4_request";
        $canonicalUri = $path;
        $canonicalQuerystring = '';
        
        $headersList = [];
        $headersList['host'] = $hostname;
        $headersList['x-amz-content-sha256'] = $headers['X-Amz-Content-Sha256'] ?? hash('sha256', '');
        $headersList['x-amz-date'] = $amzDate;
        
        ksort($headersList);
        
        $canonicalHeaders = '';
        foreach ($headersList as $key => $value) {
            $canonicalHeaders .= strtolower($key) . ':' . trim($value) . "\n";
        }
        
        $signedHeaders = implode(';', array_keys($headersList));
        $hashedPayload = hash('sha256', $body);

        $canonicalRequest = "$method\n$canonicalUri\n$canonicalQuerystring\n$canonicalHeaders\n$signedHeaders\n$hashedPayload";
        $hashedCanonicalRequest = hash('sha256', $canonicalRequest);
        $stringToSign = "AWS4-HMAC-SHA256\n$amzDate\n$credentialScope\n$hashedCanonicalRequest";

        $kDate = hash_hmac('sha256', $datestamp, "AWS4" . $this->secretKey, true);
        $kRegion = hash_hmac('sha256', $this->region, $kDate, true);
        $kService = hash_hmac('sha256', "s3", $kRegion, true);
        $kSigning = hash_hmac('sha256', "aws4_request", $kService, true);
        $signature = hash_hmac('sha256', $stringToSign, $kSigning);

        return "AWS4-HMAC-SHA256 Credential={$this->accessKey}/$credentialScope, SignedHeaders=$signedHeaders, Signature=$signature";
    }

    private function listFiles()
    {
        $path = "/{$this->bucket}";
        $response = $this->makeRequest('GET', $path);

        $files = [];
        
        try {
            $xml = simplexml_load_string($response);
            if ($xml && isset($xml->Contents)) {
                foreach ($xml->Contents as $object) {
                    $key = (string)$object->Key;
                    if (!empty($key)) {
                        $files[] = [
                            'key' => $key,
                            'size' => (int)$object->Size,
                            'lastModified' => $this->formatDate((string)$object->LastModified),
                            'url' => "{$this->endpoint}/{$this->bucket}/{$key}"
                        ];
                    }
                }
            }
        } catch (\Exception $e) {
            return [];
        }

        // ✅ Trier par date décroissante (plus recents en premier)
        usort($files, function($a, $b) {
            return strtotime($b['lastModified']) - strtotime($a['lastModified']);
        });

        return $files;
    }

    private function getFileInfo($filename)
    {
        try {
            $path = "/{$this->bucket}";
            $response = $this->makeRequest('GET', $path);
            $xml = simplexml_load_string($response);

            if ($xml && isset($xml->Contents)) {
                foreach ($xml->Contents as $object) {
                    $key = (string)$object->Key;
                    if ($key === $filename) {
                        return [
                            'key' => $key,
                            'size' => (int)$object->Size,
                            'lastModified' => $this->formatDate((string)$object->LastModified),
                            'url' => "{$this->endpoint}/{$this->bucket}/{$key}"
                        ];
                    }
                }
            }
        } catch (\Exception $e) {
            return null;
        }

        return null;
    }

    private function uploadFile($filename, $file)
    {
        $path = "/{$this->bucket}/" . rawurlencode($filename);
        $fileContent = file_get_contents($file->getPathname());

        $headers = [
            'Content-Type' => $file->getMimeType() ?: 'application/octet-stream',
            'Content-Length' => strlen($fileContent)
        ];

        $this->makeRequest('PUT', $path, $fileContent, $headers, 5); // ✅ 5 retries
    }

    private function deleteFile($filename)
    {
        $path = "/{$this->bucket}/" . rawurlencode($filename);
        $this->makeRequest('DELETE', $path, null, [], 3);
    }

    private function getFileFromGarage($filename)
    {
        $path = "/{$this->bucket}/" . rawurlencode($filename);
        return $this->makeRequest('GET', $path);
    }

    private function ensureBucketExists()
    {
        try {
            $this->makeRequest('GET', "/{$this->bucket}");
        } catch (\Exception $e) {
            if (strpos($e->getMessage(), '404') !== false || strpos($e->getMessage(), 'NoSuchBucket') !== false) {
                $this->makeRequest('PUT', "/{$this->bucket}");
            } else {
                throw $e;
            }
        }
    }

    private function formatDate($dateString)
    {
        try {
            $date = new \DateTime($dateString, new \DateTimeZone('UTC'));
            return $date->format('d/m/Y H:i:s');
        } catch (\Exception $e) {
            return $dateString;
        }
    }
}
