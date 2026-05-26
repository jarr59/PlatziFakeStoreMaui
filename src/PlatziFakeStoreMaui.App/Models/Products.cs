namespace PlatziFakeStoreMaui.App.Models
{
    public class Products
    {
        public int id { get; set; }
        public string title { get; set; }
        public string slug { get; set; }
        public int price { get; set; }
        public string description { get; set; }
        public Category category { get; set; }
        public string[] images { get; set; }
    }

}
