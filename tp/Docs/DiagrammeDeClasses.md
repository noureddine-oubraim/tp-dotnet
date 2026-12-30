> ⚠️ Ancienne version (avant panier persistant / commandes). Version à jour : dossier `Diagrammes/PDF/`

# Diagramme de classes : RpMovie

> Pour voir le diagramme : ouvre ce fichier dans Visual Studio (aperçu Markdown),
> ou colle le bloc `mermaid` sur https://mermaid.live

```mermaid
classDiagram
    direction LR

    %% ===== Models =====
    class Movie {
        +int Id
        +string Title
        +DateTime ReleaseDate
        +string Genre
        +decimal Price
        +string Rating
        +string? ImageUrl
    }
    class CartItem {
        +int MovieId
        +string Title
        +decimal Price
        +string? ImageUrl
        +int Quantity
        +decimal Total
    }
    class Customer {
        +string FullName
        +string Email
    }
    class OmdbMovie {
        +string Title
        +string Released
        +string Genre
        +string Rated
        +string Poster
        +string Response
    }

    %% ===== Data =====
    class tpContext {
        +DbSet~Movie~ Movie
    }

    %% ===== Services =====
    class CartService {
        <<static>>
        +GetCart(ISession) List~CartItem~
        +Add(ISession, Movie)
        +Increase(ISession, int)
        +Decrease(ISession, int)
        +Remove(ISession, int)
        +Clear(ISession)
        +Count(ISession) int
        +Total(ISession) decimal
    }
    class EmailService {
        +SendOrderEmailsAsync(Customer, string, List~CartItem~)
        +SendAsync(string to, string subject, string html)
    }
    class OmdbService {
        +GetMovieAsync(string title) OmdbMovie?
        +GetPosterAsync(string title) string?
        +ToMovie(OmdbMovie)$ Movie
    }

    %% ===== Pages client (_Layout) =====
    class HomeIndexModel {
        +OnGetAsync()
    }
    class ShopIndexModel {
        +OnGetAsync()
        +OnPostAddToCartAsync(int id)
    }
    class CartIndexModel {
        +List~CartItem~ Items
        +OnGet()
        +OnPostIncrease(int id)
        +OnPostDecrease(int id)
        +OnPostRemove(int id)
        +OnPostClear()
    }
    class CheckoutIndexModel {
        +Customer Customer
        +List~CartItem~ Items
        +OnGet()
        +OnPostAsync()
    }
    class ConfirmationModel {
        +OnGet()
    }

    %% ===== Pages admin (_AdminLayout) =====
    class DashboardModel {
        +OnGetAsync()
    }
    class ImportModel {
        +string Titles
        +OnPostAsync()
    }
    class MoviePagesModels {
        Index, Create, Edit, Details, Delete
    }

    %% ===== Relations =====
    tpContext --> Movie
    CartService ..> CartItem : stocke en Session
    CartService ..> Movie
    OmdbService ..> OmdbMovie
    OmdbService ..> Movie : crée
    EmailService ..> CartItem
    EmailService ..> Customer

    HomeIndexModel --> tpContext
    ShopIndexModel --> tpContext
    ShopIndexModel ..> CartService
    CartIndexModel ..> CartService
    CheckoutIndexModel ..> CartService
    CheckoutIndexModel --> EmailService
    CheckoutIndexModel --> Customer
    CheckoutIndexModel ..> ConfirmationModel : redirige

    DashboardModel --> tpContext
    ImportModel --> tpContext
    ImportModel --> OmdbService
    MoviePagesModels --> tpContext
    MoviePagesModels --> OmdbService
```

## Organisation des dossiers

| Dossier | Contenu |
|---|---|
| `Models/` | Les classes de données : `Movie`, `CartItem`, `Customer`, `OmdbMovie`, `SeedData` |
| `Data/` | `tpContext` : la connexion à la base |
| `Services/` | `CartService` (panier en Session), `EmailService` (emails), `OmdbService` (API films) |
| `Pages/` (racine), `Shop/`, `Cart/`, `Checkout/` | **Partie client** : layout `Shared/_Layout.cshtml` (menu en haut) |
| `Pages/Admin/`, `Pages/MoviePages/` | **Partie administration** : layout `Shared/_AdminLayout.cshtml` (menu latéral), choisi par le `_ViewStart.cshtml` de chaque dossier |
| `Docs/` | Les diagrammes |
