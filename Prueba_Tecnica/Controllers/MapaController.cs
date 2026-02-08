using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prueba_Tecnica.Models;
using System.Text.Json;

namespace Prueba_Tecnica.Controllers
{
    [Authorize]
    public class MapaController : Controller
    {
        private const string SessionMarkers = "Markers";

        public IActionResult Index()
        {
            var markersJson = HttpContext.Session.GetString(SessionMarkers);
            List<Marker> markers;

            if (string.IsNullOrEmpty(markersJson))
            {
                markers = new List<Marker>
        {
            new Marker { Lat = 13.6929, Lng = -89.2182, Label = "Marcador 1", Color="red" },
            new Marker { Lat = 13.7000, Lng = -89.2100, Label = "Marcador 2", Color="blue" }
        };

                HttpContext.Session.SetString(SessionMarkers, JsonSerializer.Serialize(markers));
            }
            else
            {
                markers = JsonSerializer.Deserialize<List<Marker>>(markersJson);
            }

            return View(markers);
        }


        [HttpPost]
        public IActionResult GuardarMarcadores([FromBody] List<Marker> markers)
        {
            HttpContext.Session.SetString(SessionMarkers, JsonSerializer.Serialize(markers));
            return Ok();
        }


        // Pruebas realizadas para validar el middleware global de excepciones
        public IActionResult Error()
        {
            return View();
        }        
        public IActionResult Prueba()
        {

            return View();
        }
        
    }    
}
