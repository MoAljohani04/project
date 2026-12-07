namespace PCStoreMaui
{
    public static class Api
    {
        public static HttpClient Client = new HttpClient();
        static string host = DeviceInfo.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost";
        public static string UsersUrl = "http://" + host + ":5001/api/Users/";
        public static string ItemsUrl = "http://" + host + ":5002/";
        public static string OrdersUrl = "http://" + host + ":5003/api/Orders/";
        public static string UserName;
    }
}
