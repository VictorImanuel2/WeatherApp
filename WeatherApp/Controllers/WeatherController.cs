using Microsoft.AspNetCore.Mvc;
using WeatherAppMvc.Services;

public class WeatherController : Controller
{
    private readonly WeatherService _weatherService = new WeatherService();

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(string city)
    {
        // sjekk for tom input
        if (string.IsNullOrWhiteSpace(city))
        {
            ViewBag.Error = "Skriv inn et bynavn.";
            return View();
        }

        // sjekk for maks lengde (for å unngå veldig lange strenger)
        if (city.Length > 50) // du kan velge antall tegn
        {
            ViewBag.Error = "Bynavnet er for langt (maks 50 tegn).";
            return View();
        }

        // hent værdata
        var data = await _weatherService.GetWeatherAsync(city);

        // hvis API ikke finner noe → ugyldig by
        if (data is null)
        {
            ViewBag.Error = $"Fant ingen værdata for '{city}'. Sjekk bynavnet.";
            return View();
        }

        return View(data);
    }

}
