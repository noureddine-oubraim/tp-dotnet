> ⚠️ Ancienne version (avant panier persistant / commandes). Version à jour : dossier `Diagrammes/PDF/`

# Diagrammes de séquence : RpMovie

> Pour voir les diagrammes : ouvre ce fichier dans Visual Studio (aperçu Markdown),
> ou colle chaque bloc `mermaid` sur https://mermaid.live

## 1. Ajouter un film au panier (client)

```mermaid
sequenceDiagram
    actor Client
    participant Shop as Shop/Index (page)
    participant DB as tpContext (base)
    participant Cart as CartService
    participant Session

    Client->>Shop: Clic « Ajouter au panier » (POST, id)
    Shop->>DB: Movie.FindAsync(id)
    DB-->>Shop: movie
    Shop->>Cart: Add(session, movie)
    Cart->>Session: GetString("Cart")
    Session-->>Cart: panier en JSON
    Cart->>Cart: ajoute le film ou quantité + 1
    Cart->>Session: SetString("Cart", JSON)
    Shop-->>Client: Redirection vers Shop + message « ajouté au panier »
```

## 2. Valider le panier et notifier par email (client)

```mermaid
sequenceDiagram
    actor Client
    participant Checkout as Checkout/Index (page)
    participant Cart as CartService
    participant Email as EmailService
    participant SMTP as Serveur SMTP (ou App_Data/Emails)
    participant Confirm as Checkout/Confirmation

    Client->>Checkout: Envoie nom + email (POST)
    Checkout->>Cart: GetCart(session)
    Cart-->>Checkout: items
    alt panier vide
        Checkout-->>Client: Redirection vers le panier
    else formulaire invalide
        Checkout-->>Client: Réaffiche le formulaire avec les erreurs
    else OK
        Checkout->>Checkout: crée le numéro de commande
        Checkout->>Email: SendOrderEmailsAsync(customer, numéro, items)
        Email->>SMTP: email de confirmation au client
        Email->>SMTP: email « nouvelle commande » à l'admin
        Checkout->>Cart: Clear(session)
        Checkout-->>Client: Redirection
        Client->>Confirm: GET
        Confirm-->>Client: « Merci pour votre commande »
    end
```

## 3. Importer des films depuis OMDb (admin)

```mermaid
sequenceDiagram
    actor Admin
    participant Import as Admin/Import (page)
    participant Omdb as OmdbService
    participant API as API OMDb
    participant DB as tpContext (base)

    Admin->>Import: Envoie la liste des titres (POST)
    loop pour chaque titre
        Import->>Omdb: GetMovieAsync(titre)
        Omdb->>API: GET ?t=titre&apikey=...
        API-->>Omdb: JSON (titre, genre, affiche...)
        Omdb-->>Import: OmdbMovie (ou null)
        alt introuvable
            Import->>Import: résultat « introuvable »
        else déjà en base
            Import->>DB: AnyAsync(titre)
            Import->>Import: résultat « déjà dans le catalogue »
        else nouveau film
            Import->>Omdb: ToMovie(data)
            Import->>DB: Add(movie) + SaveChangesAsync()
            Import->>Import: résultat « importé »
        end
    end
    Import-->>Admin: Liste des résultats
```

## 4. Créer un film avec affiche automatique (admin)

```mermaid
sequenceDiagram
    actor Admin
    participant Create as MoviePages/Create (page)
    participant Omdb as OmdbService
    participant API as API OMDb
    participant DB as tpContext (base)

    Admin->>Create: Envoie le formulaire (POST)
    alt formulaire invalide
        Create-->>Admin: Réaffiche avec les erreurs
    else champ Image vide
        Create->>Omdb: GetPosterAsync(titre)
        Omdb->>API: GET ?t=titre
        API-->>Omdb: JSON
        Omdb-->>Create: lien de l'affiche
    end
    Create->>DB: Add(movie) + SaveChangesAsync()
    Create-->>Admin: Redirection vers la liste des films
```
