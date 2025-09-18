namespace WeatherAppMvc.Models
{
    public class WeatherResponse
    {
        public Main main { get; set; }
        public List<Weather> weather { get; set; }
        public string name { get; set; }
    }

    public class Main
    {
        public double temp { get; set; }
        public double humidity { get; set; }
    }

    public class Weather
    {
        public string main { get; set; }
        public string description { get; set; }
    }
}

