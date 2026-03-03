using System.ComponentModel.DataAnnotations;

namespace suplex_projektmunka.Models.ItemPurchases
{
    public class PurchaseDetails
    {
        [Key]
        public int Id { get; set; }
        public int User_id { get; set; }
        public int Total { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

    }
}
