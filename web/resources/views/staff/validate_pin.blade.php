<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Scanner Staff - Validation</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-gray-100 flex items-center justify-center min-h-screen">
    <div class="bg-white p-8 rounded-lg shadow-lg max-w-md w-full text-center">
        <h1 class="text-2xl font-bold mb-2 text-indigo-900">STAFF ONLY</h1>
        <p class="text-gray-500 mb-6">Zone réservée au personnel</p>

        @if(session('error'))
            <div class="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded relative mb-4" role="alert">
                <span class="block sm:inline">{{ session('error') }}</span>
            </div>
        @endif

        <form action="{{ route('ticket.process_validation', $uuid) }}" method="POST">
            @csrf
            
            <div class="mb-6">
                <label for="password" class="block text-left text-sm font-medium text-gray-700 mb-2">Mot de passe de sécurité</label>
                <input type="password" name="password" id="password" required autofocus minlength="12"
                    class="w-full px-4 py-3 rounded-lg border border-gray-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 text-lg"
                    placeholder="Mot de passe sécurisé">
            </div>

            <button type="submit" 
                class="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-bold py-3 px-4 rounded-lg transition duration-200">
                VALIDER LE TICKET
            </button>
        </form>

        <p class="mt-6 text-xs text-gray-400">
            Scanner ID: #{{ $uuid }}
        </p>
    </div>
</body>
</html>
