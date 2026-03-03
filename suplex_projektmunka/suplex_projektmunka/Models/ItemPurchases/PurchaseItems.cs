using System.ComponentModel.DataAnnotations;

namespace suplex_projektmunka.Models.ItemPurchases
{
    public class PurchaseItems
    {
        [Key]
        public int Id { get; set; }
        public int Purchase_id { get; set; }
        public int Item_id { get; set; }
        public int Quantity { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
