using System.Linq;
using System.Threading.Tasks;
using magazyn.Model;


namespace magazyn.Service
{
    public class StorageManager
    {
        private readonly Storage _storage;
        private readonly IGraffitiService _graffitiService;

        public StorageManager(Storage storage, IGraffitiService graffitiService)
        {
            _storage = storage;
            _graffitiService = graffitiService;
        }

        // Metoda do pobierania kartonu po kodzie
        public Box? GetBox(string boxCode)
        {
            return _storage.AllBoxes.FirstOrDefault(b => b.BoxCode == boxCode);
        }

        // Metoda do dodawania produktu do kartonu
        public async Task<bool> AddProductToBoxAsync(string boxCode, string productId)
        {
            // 1. Szukamy produktu w Graffiti
            var product = await _graffitiService.PobierzProduktPoKodzieLubIndeksieAsync(productId);
            if (product == null) return false;

            // 2. Szukamy kartonu, jeśli nie ma tworzymy nowy
            var box = GetBox(boxCode);
            if (box == null)
            {
                box = new Box { BoxCode = boxCode };
                _storage.AllBoxes.Add(box);
            }

            // 3. Sprawdzamy czy produkt jest już w kartonie
            var existingItem = box.Items.FirstOrDefault(i => 
                i.Product.Code == product.Code || i.Product.GraffitiId == product.GraffitiId);

            if (existingItem != null)
            {
                existingItem.Quantity++; // Zwiększamy ilość, jeśli już był
            }
            else
            {
                box.Items.Add(new BoxItem { Product = product, Quantity = 1 }); // Dodajemy nowy przedmiot
            }

            return true;
        }

        // Aktualizacja wymiarów i wagi po zakończeniu pakowania kartonu
        public bool FinalizeBox(string boxCode, float weight, float height, float width, float length)
        {
            var box = GetBox(boxCode); 
            if (box == null) return false;                      

            box.Weight = weight;
            box.Height = height;
            box.Width = width;
            box.Length = length;
            return true;
        }
    }
}