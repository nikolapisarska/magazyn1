using magazyn.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace magazyn.Service
{
    public interface IGraffitiService
    {
        // Metoda zwróci produkt na podstawie zeskanowanego kodu lub indeksu
        Task<Product?> PobierzProduktPoKodzieLubIndeksieAsync(string identyfikator);
    }
}