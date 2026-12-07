namespace PCStoreMaui
{
    public class Item
    {
        public int id { get; set; }
        public string name { get; set; }
        public string category { get; set; }
        public string brand { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public int stock { get; set; }
        public string image { get; set; }
        public ImageSource picture { get; set; }
    }

    public class Order
    {
        public int id { get; set; }
        public int itemId { get; set; }
        public string itemName { get; set; }
        public int quantity { get; set; }
        public decimal totalPrice { get; set; }
        public DateTime orderDate { get; set; }
        public string status { get; set; }
    }

    public class LoginResult
    {
        public string token { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public string role { get; set; }
    }
}
