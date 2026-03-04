using Microsoft.EntityFrameworkCore;
using suplex_projektmunka.Models.FrontendExtraData;
using suplex_projektmunka.Models.ItemPurchases;
using suplex_projektmunka.Models.UserData;
using System.Reflection.Emit;

namespace suplex_projektmunka.Models.Context
{
    public class GymContext : DbContext
    {
        public GymContext(DbContextOptions<GymContext> options)
            : base(options)
        {
        }

        public DbSet<Item> Items { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<PurchaseItem> PurchaseItems { get; set; } = null!;
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; } = null!;
        public DbSet<Types> Types { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Equipment> Equipments { get; set; } = null!;
        public DbSet<News> News { get; set; } = null!;
        public DbSet<BillingAddress> BillingAddress { get; set; } = null!;
        public DbSet<Roles> Roles { get; set; } = null!;
        public DbSet<Settings> Settings { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1-to-1 kapcsolat: Item -> CartItem
            modelBuilder.Entity<Item>()
                .HasOne(i => i.CartItem)
                .WithOne(ci => ci.Item)
                .HasForeignKey<CartItem>(ci => ci.Item_id);

            // 1-to-many kapcsolat: Item -> PurchaseItems
            modelBuilder.Entity<Item>()
                .HasMany(i => i.PurchaseItems)
                .WithOne(pi => pi.Item)
                .HasForeignKey(pi => pi.Item_id);

            modelBuilder.Entity<Types>()
                .HasMany(t => t.Items)
                .WithOne(i => i.Type)
                .HasForeignKey(i => i.Type_id);

            modelBuilder.Entity<User>()
                .HasOne(u => u.PurchaseDetail)
                .WithOne(pd => pd.User)
                .HasForeignKey<PurchaseDetail>(pd => pd.User_id);

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.PurchaseDetail)
                .WithOne(pd => pd.PurchaseItem)
                .HasForeignKey<PurchaseDetail>(pd => pd.PurchaseItemId);

            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)       // CartItems: a gyűjtemény property
                .WithOne(ci => ci.Cart)          // Cart: navigációs property CartItem-ben
                .HasForeignKey(ci => ci.Cart_id);

            modelBuilder.Entity<User>()
                .HasMany(c => c.Carts)       
                .WithOne(ci => ci.User)          
                .HasForeignKey(ci => ci.User_id);

            modelBuilder.Entity<Roles>()
               .HasMany(c => c.Users)
               .WithOne(ci => ci.Roles)
               .HasForeignKey(ci => ci.Role_id);

            modelBuilder.Entity<BillingAddress>()
               .HasMany(c => c.Users)
               .WithOne(ci => ci.BillingAddress)
               .HasForeignKey(ci => ci.BillingAddress_id);

            modelBuilder.Entity<Settings>()
               .HasMany(c => c.Users)
               .WithOne(ci => ci.Settings)
               .HasForeignKey(ci => ci.Settings_id);
        }
    }
}
