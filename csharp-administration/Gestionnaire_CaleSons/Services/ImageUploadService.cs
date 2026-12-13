using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Gestionnaire_CaleSons.Services
{
    public class ImageUploadService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "http://localhost:3900";
        private readonly string _accessKey = "GK2ce4897d527d1a340a1c8668";
        private readonly string _secretKey = "4d1acd7ab97ce49ae369ebd217b7779a388672b96c60baebd486fa52b870a6d5";
        private readonly string _bucketName = "laravel-assets";
        private readonly string _region = "garage";

        public ImageUploadService()
        {
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Upload une image et retourne l'URL
        /// </summary>
        public async Task<string> UploadImageAsync(string localFilePath, string fileName = null)
        {
            try
            {
                // Générer un nom unique si non fourni
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = $"{Guid.NewGuid()}{Path.GetExtension(localFilePath)}";
                }

                // Lire le fichier
                byte[] fileData = await File.ReadAllBytesAsync(localFilePath);

                // Upload
                return await UploadFileAsync(fileName, fileData);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'upload : {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Upload depuis un stream (plus flexible)
        /// </summary>
        public async Task<string> UploadImageFromStreamAsync(Stream imageStream, string fileName)
        {
            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageStream.CopyToAsync(memoryStream);
                    byte[] fileData = memoryStream.ToArray();
                    return await UploadFileAsync(fileName, fileData);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'upload : {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Upload un fichier avec signature AWS S3v4
        /// </summary>
        private async Task<string> UploadFileAsync(string fileName, byte[] fileData)
        {
            try
            {
                var url = $"{_endpoint}/{_bucketName}/{fileName}";
                var now = DateTime.UtcNow;
                var dateStamp = now.ToString("yyyyMMdd");
                var amzDate = now.ToString("yyyyMMdd'T'HHmmss'Z'");

                // Créer la requête
                var request = new HttpRequestMessage(HttpMethod.Put, url)
                {
                    Content = new ByteArrayContent(fileData)
                };

                // Content type basé sur l'extension
                var contentType = GetContentType(fileName);
                request.Content.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

                // Headers requis pour signature
                request.Headers.Add("Host", $"localhost:3900");
                request.Headers.Add("x-amz-date", amzDate);
                request.Headers.Add("x-amz-content-sha256", "UNSIGNED-PAYLOAD");

                // Calculer la signature
                var authorization = CalculateAuthorizationHeader(
                    fileName,
                    amzDate,
                    dateStamp,
                    contentType
                );
                request.Headers.Add("Authorization", authorization);

                // Envoyer la requête
                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    return $"http://garage_storage:9000/{_bucketName}/{fileName}";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Upload failed: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'upload du fichier : {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Supprimer une image
        /// </summary>
        public async Task DeleteImageAsync(string imageUrl)
        {
            try
            {
                // Extraire le nom du fichier de l'URL
                string fileName = imageUrl.Split('/').Last();

                var url = $"{_endpoint}/{_bucketName}/{fileName}";
                var now = DateTime.UtcNow;
                var dateStamp = now.ToString("yyyyMMdd");
                var amzDate = now.ToString("yyyyMMdd'T'HHmmss'Z'");

                var request = new HttpRequestMessage(HttpMethod.Delete, url);
                request.Headers.Add("Host", "localhost:3900");
                request.Headers.Add("x-amz-date", amzDate);
                request.Headers.Add("x-amz-content-sha256", "UNSIGNED-PAYLOAD");

                var authorization = CalculateAuthorizationHeader(
                    fileName,
                    amzDate,
                    dateStamp,
                    "",
                    "DELETE"
                );
                request.Headers.Add("Authorization", authorization);

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Delete failed: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la suppression : {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Calculer l'en-tête d'autorisation AWS S3v4
        /// </summary>
        private string CalculateAuthorizationHeader(
            string fileName,
            string amzDate,
            string dateStamp,
            string contentType,
            string method = "PUT")
        {
            // Canonical request
            var canonicalUri = $"/{_bucketName}/{fileName}";
            var canonicalQueryString = "";
            var canonicalHeaders = $"host:localhost:3900\nx-amz-content-sha256:UNSIGNED-PAYLOAD\nx-amz-date:{amzDate}\n";
            var signedHeaders = "host;x-amz-content-sha256;x-amz-date";
            var payloadHash = "UNSIGNED-PAYLOAD";

            var canonicalRequest = $"{method}\n{canonicalUri}\n{canonicalQueryString}\n{canonicalHeaders}\n{signedHeaders}\n{payloadHash}";

            // String to sign
            var algorithm = "AWS4-HMAC-SHA256";
            var credentialScope = $"{dateStamp}/{_region}/s3/aws4_request";
            var canonicalRequestHash = ComputeSHA256Hash(canonicalRequest);
            var stringToSign = $"{algorithm}\n{amzDate}\n{credentialScope}\n{canonicalRequestHash}";

            // Signing key
            var signingKey = GetSignatureKey(_secretKey, dateStamp, _region, "s3");
            var signature = ComputeHMACSHA256(stringToSign, signingKey);

            // Authorization header
            return $"{algorithm} Credential={_accessKey}/{credentialScope}, SignedHeaders={signedHeaders}, Signature={signature}";
        }

        private byte[] GetSignatureKey(string key, string dateStamp, string regionName, string serviceName)
        {
            byte[] kSecret = Encoding.UTF8.GetBytes("AWS4" + key);
            byte[] kDate = ComputeHMACSHA256Bytes(dateStamp, kSecret);
            byte[] kRegion = ComputeHMACSHA256Bytes(regionName, kDate);
            byte[] kService = ComputeHMACSHA256Bytes(serviceName, kRegion);
            byte[] kSigning = ComputeHMACSHA256Bytes("aws4_request", kService);
            return kSigning;
        }

        private string ComputeHMACSHA256(string data, byte[] key)
        {
            using (var hmac = new HMACSHA256(key))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private byte[] ComputeHMACSHA256Bytes(string data, byte[] key)
        {
            using (var hmac = new HMACSHA256(key))
            {
                return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            }
        }

        private string ComputeSHA256Hash(string data)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream"
            };
        }
    }
}
