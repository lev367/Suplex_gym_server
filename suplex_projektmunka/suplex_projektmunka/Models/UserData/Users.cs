using suplex_projektmunka.Models.ItemPurchases;
using System.ComponentModel.DataAnnotations;

namespace suplex_projektmunka.Models.UserData
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        
        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(15)]
        public string? Username { get; set; }

        [MaxLength(20)]
        public string? PasswordHash { get; set; }

        [MaxLength(255)]
        public string? JWT_token { get; set; }


        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public bool IsActive { get; set; } 


        public int Role_id { get; set; }
        public int BillingAddress_id { get; set; }
        public int Settings_id { get; set; }


        public PurchaseDetails? PurchaseDetails { get; set; }
        public Cart Cart { get; set; }
    }
}
