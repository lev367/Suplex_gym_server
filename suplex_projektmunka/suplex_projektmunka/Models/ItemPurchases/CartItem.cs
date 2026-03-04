using System.ComponentModel.DataAnnotations;

namespace suplex_projektmunka.Models.ItemPurchases
{
    public class CartItem
    {
        public int Item_id { get; set; }
        public int Cart_id { get; set; }
        public int Quantity { get; set; }



        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }


        public Item Item { get; set; } = null!;
        public Cart Cart { get; set; } = null!;
    }
}
