<?php

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers\Api\PostController;

// Blague pour ceux qui cliquent sur /api/
Route::get('/', function () {
    $message = str_repeat("Utilise un endpoint réel! ", 50);
    return response()->json([
        'message' => $message,
        'hint' => 'Tu as des problèmes avec ta famille ? Tu te sens en retard mentalement par rapport aux autres ? Tant mieux REGARDE LA DOC API !',
        'warning' => "C'est un peu vide ta requête",
        "monologue_mr_hippo" => "Ah, mon ami, vous vous asseyez ? C’est bien. Prenez une chaise, ou peut-être restez debout, après tout, le mouvement est une forme de progrès, n'est-ce pas ? Enfin, c’est ce que mon vieil ami Orville me disait toujours alors que nous étions assis sur un banc de parc, en train de nourrir les canards. Quoique, pour être honnête, ce n'étaient pas vraiment des canards, c'étaient des oies, et les oies... eh bien, elles sont bien plus impolies qu'on ne le pense.\n\nMais cela me fait penser à quelque chose. Le DevSecOps.\n\nVous savez, Orville m'a demandé une fois : \"Hippo, qu'est-ce que c'est que cette histoire de pipeline ?\" Et je l'ai regardé, avec un morceau de pain de seigle à la main — le seigle est excellent pour la digestion, vous devriez essayer — et je lui ai dit : \"Orville, imagine que tu construis une sandwicherie.\"\n\nVoyez-vous, dans le temps, on faisait le sandwich, on le donnait au client, et puis, seulement après qu'il ait mordu dedans, on se demandait : \"Tiens, est-ce que j'ai bien vérifié si le jambon était encore bon ?\" C’était ça, le développement traditionnel. On construisait tout, et la sécurité arrivait à la fin, comme un oncle grincheux à une fête d'anniversaire qui se plaint que le gâteau est trop sucré.\n\nMais le DevSecOps... ah, c'est une tout autre mélodie. C'est comme si, pendant que tu étales la moutarde — et j'aime la moutarde de Dijon, celle qui pique un peu le nez, vous voyez ? — tu avais déjà quelqu'un qui vérifie la date de péremption du pot. Et quand tu poses la laitue, quelqu'un regarde si elle a été bien lavée.\n\nCe n'est pas juste \"faire\" et \"vérifier\". C'est une danse. Une rotation constante. Planifier, coder, construire, tester... et au milieu de tout ça, la sécurité est là, comme le sel dans la pâte. Si vous mettez le sel à la fin, sur la croûte du pain, c'est désagréable. Mais si vous l'intégrez dès le début... ah, là, vous avez un pain qui a du caractère.\n\nOn appelle ça le \"Shift Left\", ou \"Glissement à gauche\". Orville pensait que c'était une direction de danse de salon. \"Un pas à gauche, Hippo !\" disait-il. Mais non, c'est simplement l'idée de ne pas attendre que le feu soit déclaré pour acheter un extincteur. C'est automatiser les tests. Parce que les humains, mon ami, nous sommes faillibles. Nous oublions des choses. J'ai une fois oublié mes clés dans le réfrigérateur, et ne me demandez pas comment elles ont fini dans le bac à légumes, c'est une histoire pour un autre jour.\n\nLe DevSecOps, c'est cette culture où tout le monde est responsable. Le développeur, l'opérateur, le gars de la sécurité... ils sont tous dans le même bateau. Et si le bateau a une fuite, on ne se demande pas qui a percé le trou, on bouche le trou ensemble pendant qu'on continue de ramer. C'est une boucle infinie, comme ce parc où Orville et moi marchions. On pensait avoir fait le tour, mais on revenait toujours au point de départ, plus instruits, un peu plus fatigués, mais avec la certitude que le système était solide.\n\nAlors, quand vous pensez au DevSecOps, ne voyez pas ça comme des logiciels compliqués ou des lignes de code rébarbatives. Voyez ça comme une conversation. Une très, très longue conversation, autour d'un thé à la camomille, où l'on s'assure que personne ne va trébucher sur le tapis parce qu'on a pris soin de le clouer au sol dès le début.\n\nMais bon, je parle, je parle, et les oies ont probablement déjà mangé tout le pain. C'est le problème avec les oies, elles n'ont aucune notion de la sécurité périmétrale...",]);
});

// Routes publiques

// Auth
Route::post('/connexion', [PostController::class, 'connexion']);
Route::post('/connexionstaff', [PostController::class, 'connexionStaff']);
Route::post('/inscription', [PostController::class, 'inscription']);

// Festival
Route::get('/festivals', [PostController::class, 'getAllfestival']);
Route::get('/festival/{idfestival}/manifestations', [PostController::class, 'getmanifestation']);
Route::get('/manifestation/{idmanifestation}', [PostController::class, 'getdetailsmanifestation']);

// Actualité
Route::get('/actualites', [PostController::class, 'getAllActu']);
Route::get('/actualite/{idactu}', [PostController::class, 'getActu']);

// Documentation API Swagger
Route::get('/documentation', function () {
    $spec = file_get_contents(storage_path('api-docs/api-docs.yaml'));
    return view('swagger.index', ['spec' => $spec]);
});

// Routes protégées 
Route::middleware('auth:sanctum')->group(function () {
    
    // Utilisateur
    Route::get('/user', function (Request $request) {
        return $request->user();
    });
    
    // Staff
    Route::get('/staff/{idstaff}/festivals', [PostController::class, 'getfestivalstaff']);

    Route::get('/profil/{iduser}', [PostController::class, 'getprofil']);
    Route::put('/profil/{iduser}', [PostController::class, 'updateprofil']);

    // Suppression de compte
    Route::post('/supprimer-compte', [PostController::class, 'supprimerCompte']);

    // Reservation
    Route::post('/reserver', [PostController::class, 'reserver']);
    Route::post('/reservation', [PostController::class, 'postReservation']);
    Route::get('/reservations/{iduser}', [PostController::class, 'getreservations']);
    Route::delete('/reservation/{idreservation}', [PostController::class, 'annulerreservation']);
    Route::get('/reservation/{idreservation}/qrcode', [PostController::class, 'getQrCode']);

    // Commentaire
    Route::post('/commentaire', [PostController::class, 'postCommentaire']);
    Route::get('/manifestation/{idmanifestation}/commentaires', [PostController::class, 'getCommentaires']);

});

// Test Daitaku Helios
Route::get('/test-daitaku', [PostController::class, 'DaitakuHelios']);


