namespace ECommerceDemo.Models
{
    public class ReviewViewModel
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreateDate { get; set; }

        // Üyenin soyadı açık yazılmaz: "Ayşe Y."
        public string Author => string.IsNullOrWhiteSpace(Surname) ? Name : $"{Name} {Surname.Trim()[0]}.";
    }
}
