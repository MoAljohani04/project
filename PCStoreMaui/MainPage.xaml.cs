using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace PCStoreMaui
{
    public partial class MainPage : ContentPage
    {
        HttpClient httpClient = new HttpClient();
        static string host = DeviceInfo.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost";
        string usersUrl = "http://" + host + ":5001/api/Users/";
        string itemsUrl = "http://" + host + ":5002/";
        string ordersUrl = "http://" + host + ":5003/api/Orders/";

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Login_Clicked(object sender, EventArgs e)
        {
            var login = new { email = email.Text, password = password.Text };
            var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(usersUrl + "login", content);

            if (response.IsSuccessStatusCode)
            {
                var result = JsonConvert.DeserializeObject<LoginResult>(await response.Content.ReadAsStringAsync());
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.token);
                res.Text = "Welcome " + result.name;
            }
            else
            {
                res.Text = "Invalid email or password";
            }
        }

        private async void List_Clicked(object sender, EventArgs e)
        {
            var response = await httpClient.GetAsync(itemsUrl + "api/Items");
            var items = JsonConvert.DeserializeObject<List<Item>>(await response.Content.ReadAsStringAsync());

            string ta = "";
            foreach (var i in items)
            {
                ta += i.id + " - " + i.name + " - " + i.price + " SAR - Stock: " + i.stock + "\n";
            }
            res.Text = ta;
        }

        private async void Detail_Clicked(object sender, EventArgs e)
        {
            var response = await httpClient.GetAsync(itemsUrl + "api/Items/" + itemId.Text);

            if (!response.IsSuccessStatusCode)
            {
                res.Text = "Product not found";
                return;
            }

            var i = JsonConvert.DeserializeObject<Item>(await response.Content.ReadAsStringAsync());
            itemImage.Source = ImageSource.FromUri(new Uri(itemsUrl + "images/" + i.image));
            res.Text = i.name + "\n" + i.category + " - " + i.brand + "\n" + i.description + "\nPrice: " + i.price + " SAR\nStock: " + i.stock;
        }

        private async void Buy_Clicked(object sender, EventArgs e)
        {
            var buy = new { itemId = int.Parse(itemId.Text), quantity = int.Parse(quantity.Text) };
            var content = new StringContent(JsonConvert.SerializeObject(buy), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(ordersUrl + "buy", content);

            if (response.IsSuccessStatusCode)
            {
                var o = JsonConvert.DeserializeObject<Order>(await response.Content.ReadAsStringAsync());
                res.Text = "Order " + o.id + " completed\n" + o.itemName + " x " + o.quantity + "\nTotal: " + o.totalPrice + " SAR";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                res.Text = "Please login first";
            }
            else
            {
                res.Text = await response.Content.ReadAsStringAsync();
            }
        }

        private async void Orders_Clicked(object sender, EventArgs e)
        {
            var response = await httpClient.GetAsync(ordersUrl);

            if (!response.IsSuccessStatusCode)
            {
                res.Text = "Please login first";
                return;
            }

            var orders = JsonConvert.DeserializeObject<List<Order>>(await response.Content.ReadAsStringAsync());

            string ta = "";
            foreach (var o in orders)
            {
                ta += o.id + " - " + o.itemName + " x " + o.quantity + " - " + o.totalPrice + " SAR - " + o.status + "\n";
            }
            res.Text = ta;
        }
    }
}
