using System.Text;
using Newtonsoft.Json;

namespace PCStoreMaui
{
    public partial class MainPage : ContentPage
    {
        Item selected;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            welcome.Text = "Welcome " + Api.UserName;
            await LoadProducts();
        }

        private async Task LoadProducts()
        {
            try
            {
                var response = await Api.Client.GetAsync(Api.ItemsUrl + "api/Items");
                var items = JsonConvert.DeserializeObject<List<Item>>(await response.Content.ReadAsStringAsync());

                foreach (var i in items)
                {
                    string file = string.IsNullOrEmpty(i.image) ? "nopic.png" : i.image;
                    i.picture = ImageSource.FromUri(new Uri(Api.ItemsUrl + "images/" + file));
                }
                products.ItemsSource = items;
            }
            catch
            {
                res.Text = "Cannot load products";
            }
        }

        private void Products_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selected = e.CurrentSelection.FirstOrDefault() as Item;

            if (selected != null)
            {
                itemImage.Source = selected.picture;
                itemImage.IsVisible = true;
                details.Text = selected.name + "\n" + selected.category + " - " + selected.brand + "\n" + selected.description;
                res.Text = "";
            }
        }

        private async void Buy_Clicked(object sender, EventArgs e)
        {
            if (selected == null)
            {
                res.Text = "Select a product first";
                return;
            }

            if (!int.TryParse(quantity.Text, out int qty))
            {
                res.Text = "Enter a valid quantity";
                return;
            }

            var buy = new { itemId = selected.id, quantity = qty };
            var content = new StringContent(JsonConvert.SerializeObject(buy), Encoding.UTF8, "application/json");
            var response = await Api.Client.PostAsync(Api.OrdersUrl + "buy", content);

            if (response.IsSuccessStatusCode)
            {
                var o = JsonConvert.DeserializeObject<Order>(await response.Content.ReadAsStringAsync());
                res.Text = "Order " + o.id + " completed\n" + o.itemName + " x " + o.quantity + "\nTotal: " + o.totalPrice + " SAR";
                await LoadProducts();
            }
            else
            {
                res.Text = await response.Content.ReadAsStringAsync();
            }
        }

        private async void Orders_Clicked(object sender, EventArgs e)
        {
            var response = await Api.Client.GetAsync(Api.OrdersUrl);
            var orders = JsonConvert.DeserializeObject<List<Order>>(await response.Content.ReadAsStringAsync());

            string ta = "";
            foreach (var o in orders)
            {
                ta += o.id + " - " + o.itemName + " x " + o.quantity + " - " + o.totalPrice + " SAR - " + o.status + "\n";
            }
            await DisplayAlert("My Orders", ta == "" ? "No orders yet" : ta, "OK");
        }

        private async void Logout_Clicked(object sender, EventArgs e)
        {
            Api.Client.DefaultRequestHeaders.Authorization = null;
            Api.UserName = null;
            selected = null;
            itemImage.IsVisible = false;
            details.Text = "";
            res.Text = "";
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
