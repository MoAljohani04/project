using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace PCStoreMaui
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void Login_Clicked(object sender, EventArgs e)
        {
            var login = new { email = email.Text, password = password.Text };
            var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");

            try
            {
                var response = await Api.Client.PostAsync(Api.UsersUrl + "login", content);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<LoginResult>(await response.Content.ReadAsStringAsync());
                    Api.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.token);
                    Api.UserName = result.name;
                    res.Text = "";
                    password.Text = "";
                    await Shell.Current.GoToAsync("//MainPage");
                }
                else
                {
                    res.Text = "Invalid email or password";
                }
            }
            catch
            {
                res.Text = "Cannot connect to the server";
            }
        }
    }
}
