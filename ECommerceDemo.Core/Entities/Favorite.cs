namespace ECommerceDemo.Core.Entities
{
    // Üyenin favorilerine eklediği ürün
    public class Favorite : IEntity
    {
        public int Id { get; set; }
        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
