using System.ComponentModel.DataAnnotations;

namespace suplex_projektmunka.Models.ItemPurchases
{
    public class CartItems
    {
        public int Item_id { get; set; }
        public int Cart_id { get; set; }
        public int Quantity { get; set; }



        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

    }
}
