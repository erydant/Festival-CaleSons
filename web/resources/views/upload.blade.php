<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Garage - Gestion des fichiers</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <style>
        .file-item {
            animation: slideIn 0.3s ease-out;
        }

        @keyframes slideIn {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .drag-over {
            background-color: rgb(239, 246, 255);
            border-color: rgb(59, 130, 246);
        }
    </style>
</head>
<body class="bg-gray-50">
    <div class="min-h-screen py-12 px-4 sm:px-6 lg:px-8">
        <div class="max-w-2xl mx-auto">
            <!-- Header -->
            <div class="mb-8">
                <h1 class="text-3xl font-bold text-gray-900">Garage Storage</h1>
                <p class="text-gray-600 mt-2">Stockage de fichiers persistant via Garage S3</p>
            </div>

            @if (isset($error))
                <div class="mb-6 p-4 bg-red-50 border border-red-200 rounded-lg">
                    <p class="text-red-800">Oh oh... {{ $error }}</p>
                </div>
            @endif

            <!-- Upload Box -->
            <div class="mb-8">
                <div id="dropZone"
                    class="border-2 border-dashed border-gray-300 rounded-lg p-12 text-center cursor-pointer transition hover:border-blue-500 hover:bg-blue-50"
                    ondrop="handleDrop(event)"
                    ondragover="handleDragOver(event)"
                    ondragleave="handleDragLeave(event)">
                    <svg class="mx-auto h-12 w-12 text-gray-400" stroke="currentColor" fill="none" viewBox="0 0 48 48">
                        <path d="M28 8H12a4 4 0 00-4 4v20a4 4 0 004 4h24a4 4 0 004-4V20" stroke-width="2"
                            stroke-linecap="round" stroke-linejoin="round" />
                        <path d="M4 20h40M24 4v20" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
                    </svg>
                    <h3 class="mt-4 text-lg font-medium text-gray-900">Déposez vos fichiers ici</h3>
                    <p class="text-gray-500 mt-2">ou</p>
                    <button type="button" onclick="document.getElementById('fileInput').click()"
                        class="mt-4 inline-block px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition">
                        Cliquez pour sélectionner
                    </button>
                    <p class="text-gray-400 text-sm mt-4">Tous les types de fichier sont acceptés (images, PDF, SQL, etc.)</p>
                </div>

                <input type="file" id="fileInput" class="hidden" onchange="handleFileSelect(event)" />
            </div>

            <!-- Upload Progress -->
            <div id="uploadProgress" class="mb-8 hidden">
                <div class="bg-white rounded-lg p-4 border border-gray-200">
                    <div class="flex items-center justify-between mb-2">
                        <span id="uploadFileName" class="text-sm font-medium text-gray-900"></span>
                        <span id="uploadPercent" class="text-sm text-gray-600">0%</span>
                    </div>
                    <div class="w-full bg-gray-200 rounded-full h-2">
                        <div id="uploadBar" class="bg-blue-600 h-2 rounded-full transition-all" style="width: 0%"></div>
                    </div>
                </div>
            </div>

            <!-- Files List -->
            <div class="bg-white rounded-lg border border-gray-200 overflow-hidden">
                <div class="px-6 py-4 border-b border-gray-200">
                    <h2 class="text-lg font-semibold text-gray-900">Fichiers stockés
                        <span id="fileCount"
                            class="ml-2 text-sm font-medium text-gray-500">({{ count($files) }})</span>
                    </h2>
                </div>

                <div id="filesList" class="divide-y divide-gray-200">
                    @forelse ($files as $file)
                        <div class="file-item px-6 py-4 flex items-center justify-between hover:bg-gray-50 group"
                            data-filename="{{ $file['key'] }}">
                            <div class="flex items-center flex-1 min-w-0">
                                <div class="flex-shrink-0">
                                    <svg class="h-8 w-8 text-gray-400" fill="currentColor" viewBox="0 0 20 20">
                                        <path fill-rule="evenodd"
                                            d="M8 4a3 3 0 00-3 3v4a5 5 0 0010 0V7a1 1 0 112 0v4a7 7 0 11-14 0V7a5 5 0 0110 0v4a3 3 0 11-6 0V7a1 1 0 012 0v4a1 1 0 102 0V7a3 3 0 00-3-3z"
                                            clip-rule="evenodd" />
                                    </svg>
                                </div>
                                <div class="ml-4 flex-1 min-w-0">
                                    <button onclick="window.open('/view/{{ urlencode($file['key']) }}', '_blank')"
                                        class="text-blue-600 hover:text-blue-800 truncate font-medium bg-none border-none cursor-pointer text-left">
                                        {{ basename($file['key']) }}
                                    </button>
                                    <div class="text-sm text-gray-500">
                                        {{ number_format($file['size'] / 1024, 2) }} KB • {{ $file['lastModified'] }}
                                    </div>
                                </div>
                            </div>
                            <button onclick="deleteFile('{{ $file['key'] }}')"
                                class="ml-4 text-gray-400 hover:text-red-600 transition opacity-0 group-hover:opacity-100">
                                <svg class="h-5 w-5" fill="currentColor" viewBox="0 0 20 20">
                                    <path fill-rule="evenodd"
                                        d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z"
                                        clip-rule="evenodd" />
                                </svg>
                            </button>
                        </div>
                    @empty
                        <div class="px-6 py-12 text-center">
                            <svg class="mx-auto h-12 w-12 text-gray-400" stroke="currentColor" fill="none"
                                viewBox="0 0 48 48">
                                <path d="M8 20h32M24 8v24M8 8h32a2 2 0 012 2v28a2 2 0 01-2 2H8a2 2 0 01-2-2V10a2 2 0 012-2z"
                                    stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
                            </svg>
                            <p class="mt-4 text-gray-600 font-medium">Aucun fichier pour le moment</p>
                            <p class="text-gray-500 text-sm">Commencez par en uploader un!</p>
                        </div>
                    @endforelse
                </div>
            </div>

            <!-- Info -->
            <div class="mt-8 p-4 bg-blue-50 border border-blue-200 rounded-lg">
                <p class="text-blue-800 text-sm">
                    Les fichiers sont stockés de façon persistante dans Garage <br>
                    Aucune validation n'est appliquée, tous les types de fichiers sont acceptés <br>
                    Les fichiers restent accessibles même après un redémarrage du serveur
                    M.Brosseau, Tom Nook et les Jemerys (excluant Jeremy.L) seront content :>
                </p>
            </div>
        </div>
    </div>

    <script>
        const dropZone = document.getElementById('dropZone');

        function handleDragOver(e) {
            e.preventDefault();
            e.stopPropagation();
            dropZone.classList.add('drag-over');
        }

        function handleDragLeave(e) {
            e.preventDefault();
            e.stopPropagation();
            dropZone.classList.remove('drag-over');
        }

        function handleDrop(e) {
            e.preventDefault();
            e.stopPropagation();
            dropZone.classList.remove('drag-over');

            const files = e.dataTransfer.files;
            if (files.length > 0) {
                uploadFile(files[0]);
            }
        }

        function handleFileSelect(e) {
            const files = e.target.files;
            if (files.length > 0) {
                uploadFile(files[0]);
            }
        }

        function uploadFile(file) {
            const formData = new FormData();
            formData.append('file', file);

            const uploadProgress = document.getElementById('uploadProgress');
            const uploadFileName = document.getElementById('uploadFileName');
            const uploadBar = document.getElementById('uploadBar');
            const uploadPercent = document.getElementById('uploadPercent');

            uploadFileName.textContent = file.name;
            uploadProgress.classList.remove('hidden');

            const xhr = new XMLHttpRequest();

            xhr.upload.addEventListener('progress', (e) => {
                if (e.lengthComputable) {
                    const percentComplete = (e.loaded / e.total) * 100;
                    uploadBar.style.width = percentComplete + '%';
                    uploadPercent.textContent = Math.round(percentComplete) + '%';
                }
            });

            xhr.addEventListener('load', () => {
                if (xhr.status === 200) {
                    const response = JSON.parse(xhr.responseText);
                    addFileToList(response);
                    uploadProgress.classList.add('hidden');
                    document.getElementById('fileInput').value = ''; // Reset input
                } else {
                    const error = JSON.parse(xhr.responseText);
                    alert('Erreur: ' + error.error);
                    uploadProgress.classList.add('hidden');
                }
            });

            xhr.addEventListener('error', () => {
                alert('Erreur lors de l\'upload');
                uploadProgress.classList.add('hidden');
            });

            xhr.addEventListener('timeout', () => {
                alert('Timeout: le fichier prend trop de temps à uploader');
                uploadProgress.classList.add('hidden');
            });

            xhr.open('POST', '{{ route('upload.store') }}');
            xhr.timeout = 300000;  // 5 minutes            xhr.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
            xhr.setRequestHeader('X-CSRF-TOKEN', '{{ csrf_token() }}');
            xhr.send(formData);
        }

        function addFileToList(file) {
            const filesList = document.getElementById('filesList');
            const emptyMessage = filesList.querySelector('div:has(> svg)');

            if (emptyMessage) {
                emptyMessage.remove();
            }

            const fileItem = document.createElement('div');
            fileItem.className = 'file-item px-6 py-4 flex items-center justify-between hover:bg-gray-50 group';
            fileItem.setAttribute('data-filename', file.key);

            // Conteneur principal
            const mainContainer = document.createElement('div');
            mainContainer.className = 'flex items-center flex-1 min-w-0';

            // Icône
            const iconDiv = document.createElement('div');
            iconDiv.className = 'flex-shrink-0';
            const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
            svg.setAttribute('class', 'h-8 w-8 text-gray-400');
            svg.setAttribute('fill', 'currentColor');
            svg.setAttribute('viewBox', '0 0 20 20');
            const path = document.createElementNS('http://www.w3.org/2000/svg', 'path');
            path.setAttribute('fill-rule', 'evenodd');
            path.setAttribute('d', 'M8 4a3 3 0 00-3 3v4a5 5 0 0010 0V7a1 1 0 112 0v4a7 7 0 11-14 0V7a5 5 0 0110 0v4a3 3 0 11-6 0V7a1 1 0 012 0v4a1 1 0 102 0V7a3 3 0 00-3-3z');
            path.setAttribute('clip-rule', 'evenodd');
            svg.appendChild(path);
            iconDiv.appendChild(svg);

            // Texte
            const textDiv = document.createElement('div');
            textDiv.className = 'ml-4 flex-1 min-w-0';

            const link = document.createElement('button');
            link.type = 'button';
            link.className = 'text-blue-600 hover:text-blue-800 truncate font-medium block text-left bg-none border-none cursor-pointer';
            link.textContent = file.name; // ✅ textContent au lieu de innerHTML
            link.addEventListener('click', function() {
                window.open('/view/' + encodeURIComponent(file.key), '_blank');
            });

            const metaDiv = document.createElement('div');
            metaDiv.className = 'text-sm text-gray-500';
            metaDiv.textContent = (file.size / 1024).toFixed(2) + ' KB • ' + file.lastModified;

            textDiv.appendChild(link);
            textDiv.appendChild(metaDiv);

            mainContainer.appendChild(iconDiv);
            mainContainer.appendChild(textDiv);

            // Conteneur pour les boutons
            const buttonContainer = document.createElement('div');
            buttonContainer.className = 'ml-4 flex gap-2 opacity-0 group-hover:opacity-100 transition';

            // Bouton download
            const downloadBtn = document.createElement('button');
            downloadBtn.className = 'text-gray-400 hover:text-blue-600 transition';
            downloadBtn.type = 'button';
            downloadBtn.title = 'Télécharger';
            downloadBtn.addEventListener('click', function() {
                downloadFile(file.key);
            });

            const downloadSvg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
            downloadSvg.setAttribute('class', 'h-5 w-5');
            downloadSvg.setAttribute('fill', 'none');
            downloadSvg.setAttribute('stroke', 'currentColor');
            downloadSvg.setAttribute('viewBox', '0 0 24 24');
            const downloadPath = document.createElementNS('http://www.w3.org/2000/svg', 'path');
            downloadPath.setAttribute('stroke-linecap', 'round');
            downloadPath.setAttribute('stroke-linejoin', 'round');
            downloadPath.setAttribute('stroke-width', '2');
            downloadPath.setAttribute('d', 'M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4');
            downloadSvg.appendChild(downloadPath);
            downloadBtn.appendChild(downloadSvg);

            // Bouton delete
            const deleteBtn = document.createElement('button');
            deleteBtn.className = 'text-gray-400 hover:text-red-600 transition';
            deleteBtn.type = 'button';
            deleteBtn.title = 'Supprimer';
            deleteBtn.addEventListener('click', function() {
                deleteFile(file.key);
            });

            const deleteSvg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
            deleteSvg.setAttribute('class', 'h-5 w-5');
            deleteSvg.setAttribute('fill', 'currentColor');
            deleteSvg.setAttribute('viewBox', '0 0 20 20');
            const deletePath = document.createElementNS('http://www.w3.org/2000/svg', 'path');
            deletePath.setAttribute('fill-rule', 'evenodd');
            deletePath.setAttribute('d', 'M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z');
            deletePath.setAttribute('clip-rule', 'evenodd');
            deleteSvg.appendChild(deletePath);
            deleteBtn.appendChild(deleteSvg);

            buttonContainer.appendChild(downloadBtn);
            buttonContainer.appendChild(deleteBtn);

            fileItem.appendChild(mainContainer);
            fileItem.appendChild(buttonContainer);


            filesList.insertBefore(fileItem, filesList.firstChild);
            updateFileCount();
        }

        function downloadFile(filename) {
            const link = document.createElement('a');
            link.href = `/download/${encodeURIComponent(filename)}`;
            link.download = filename;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }

        function deleteFile(filename) {
            if (!confirm('Êtes-vous sûr de vouloir supprimer ce fichier?')) {
                return;
            }

            const xhr = new XMLHttpRequest();

            xhr.addEventListener('load', () => {
                if (xhr.status === 200) {
                    const fileItem = document.querySelector(`[data-filename="${filename}"]`);
                    if (fileItem) {
                        fileItem.style.opacity = '0';
                        setTimeout(() => {
                            fileItem.remove();
                            updateFileCount();
                        }, 300);
                    }
                } else {
                    const error = JSON.parse(xhr.responseText);
                    alert('Erreur: ' + error.error);
                }
            });

            xhr.addEventListener('error', () => {
                alert('Erreur lors de la suppression');
            });

            xhr.open('DELETE', `/upload/${filename}`);
            xhr.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
            xhr.setRequestHeader('X-CSRF-TOKEN', '{{ csrf_token() }}');
            xhr.send();
        }

        function updateFileCount() {
            const fileCount = document.getElementById('fileCount');
            const filesList = document.getElementById('filesList');
            const items = filesList.querySelectorAll('[data-filename]');
            fileCount.textContent = `(${items.length})`;

            if (items.length === 0) {
                filesList.innerHTML = `
                <div class="px-6 py-12 text-center">
                    <svg class="mx-auto h-12 w-12 text-gray-400" stroke="currentColor" fill="none" viewBox="0 0 48 48">
                        <path d="M8 20h32M24 8v24M8 8h32a2 2 0 012 2v28a2 2 0 01-2 2H8a2 2 0 01-2-2V10a2 2 0 012-2z" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
                    </svg>
                    <p class="mt-4 text-gray-600 font-medium">Aucun fichier pour le moment</p>
                    <p class="text-gray-500 text-sm">Commencez par en uploader un!</p>
                </div>
            `;
            }
        }
    </script>
</body>
</html>
