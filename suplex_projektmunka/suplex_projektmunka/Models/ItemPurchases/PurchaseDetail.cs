using suplex_projektmunka.Models.UserData;
using System.ComponentModel.DataAnnotations;

namespace suplex_projektmunka.Models.ItemPurchases
{
    public class PurchaseDetail
    {
        [Key]
        public int Id { get; set; }
        public int User_id { get; set; }
        public int Total { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

        
        public User User { get; set; } = null!;
        public int PurchaseItemId { get; set; }
        public PurchaseItem PurchaseItem { get; set; } = null!;
    }
}
