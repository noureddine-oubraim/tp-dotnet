using Microsoft.EntityFrameworkCore;
using tp.Models;

namespace tp.Services;

// Enregistrement et cycle de vie des commandes (utilisé par Checkout et Admin/Orders).
public class OrderService
{
    private readonly tpContext _context;   // accès à la base

    public OrderService(tpContext context)   // injecté automatiquement (enregistré dans Program.cs)
    {
        _context = context;
    }

    // Crée la commande (état Creee), l'enregistre, puis la confirme (état Confirmee).
    public async Task<Order> PlaceOrderAsync(Customer customer, List<CartItem> cart)
    {
        var order = Order.Create(customer, cart);   // 1) création de l'objet (état Créée)
        _context.Orders.Add(order);                 // 2) EF prépare l'INSERT (commande + lignes)
        await _context.SaveChangesAsync();          //    exécute l'INSERT en base (l'Id est généré)

        order.Confirm();                            // 3) Créée -> Confirmée
        await _context.SaveChangesAsync();          //    exécute l'UPDATE de l'état
        return order;
    }

    // Toutes les commandes avec leurs lignes, les plus récentes d'abord.
    // AsNoTracking : lecture seule (plus rapide). Include : charge aussi les lignes (évite N requêtes).
    public Task<List<Order>> GetAllAsync() =>
        _context.Orders.AsNoTracking().Include(o => o.Lines).OrderByDescending(o => o.CreatedAt).ToListAsync();

    // Applique une transition d'état (Ship / Deliver / Cancel). Lève une exception si interdite.
    public async Task ChangeStatusAsync(int orderId, Action<Order> transition)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId)   // cherche la commande
                    ?? throw new InvalidOperationException("Commande introuvable.");  // ?? : si null -> exception
        transition(order);                    // ex : order.Ship() (peut lever une exception si interdite)
        await _context.SaveChangesAsync();    // enregistre le nouvel état
    }
}
