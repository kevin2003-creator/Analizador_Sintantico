using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalisisController : ControllerBase
    {
        private readonly AnalisisDbContext _context;

        public AnalisisController(AnalisisDbContext context)
        {
            _context = context;
        }

        // GET: api/analisis
        [HttpGet]
        public async Task<IActionResult> GetAnalisis()
        {
            var lista = await _context.AnalisisLexico
                .Include(a => a.Detalles)
                .ToListAsync();

            return Ok(lista);
        }

        // GET: api/analisis/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnalisisById(int id)
        {
            var analisis = await _context.AnalisisLexico
                .Include(a => a.Detalles)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (analisis == null)
                return NotFound(new { mensaje = "No se encontró el análisis." });

            return Ok(analisis);
        }

        // POST: api/analisis (crear manual desde JSON)
        [HttpPost]
        public async Task<IActionResult> CrearAnalisis([FromBody] AnalisisLexico analisis)
        {
            if (analisis == null)
                return BadRequest(new { mensaje = "Datos inválidos" });

            _context.AnalisisLexico.Add(analisis);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Análisis creado correctamente", id = analisis.Id });
        }

        // POST: api/analisis/procesar (subir archivo .txt y analizar)
        [HttpPost("procesar")]
        public async Task<IActionResult> ProcesarArchivo(IFormFile archivo, [FromQuery] string idioma = "es")
        {
            if (archivo == null || archivo.Length == 0)
                return BadRequest(new { mensaje = "Debe subir un archivo válido." });

            // 1. Leer el contenido del archivo
            string contenido;
            using (var reader = new StreamReader(archivo.OpenReadStream()))
            {
                contenido = await reader.ReadToEndAsync();
            }

            // 2. Normalizar texto: quitar puntuación y pasar a minúsculas
            var palabras = Regex.Split(contenido.ToLower(), @"\W+")
                                .Where(p => !string.IsNullOrWhiteSpace(p))
                                .ToList();

            if (!palabras.Any())
                return BadRequest(new { mensaje = "El archivo no contiene palabras válidas." });

            // 3. Contar frecuencias
            var frecuencia = palabras
                .GroupBy(p => p)
                .Select(g => new { Palabra = g.Key, Conteo = g.Count() })
                .ToList();

            // Diccionarios básicos de pronombres
            var pronombresEs = new[] { "yo", "tú", "vos", "él", "ella", "nosotros", "ustedes", "ellos" };
            var pronombresEn = new[] { "i", "you", "he", "she", "we", "they" };
            var pronombresZh = new[] { "我", "你", "他", "她", "我们", "你们", "他们" };

            var pronombres = idioma switch
            {
                "es" => pronombresEs,
                "en" => pronombresEn,
                "zh" => pronombresZh,
                _ => Array.Empty<string>()
            };

            // 4. Clasificación de palabras
            var listaPronombres = new List<string>();
            var listaNombres = new List<string>();
            var listaSustantivos = new List<string>();
            var listaVerbos = new List<string>();
            var listaOtros = new List<string>();

            foreach (var palabra in palabras.Distinct())
            {
                if (pronombres.Contains(palabra))
                    listaPronombres.Add(palabra);
                else if (Regex.IsMatch(palabra, @"^[A-ZÁÉÍÓÚÑ]")) // Empieza en mayúscula
                    listaNombres.Add(palabra);
                else if (Regex.IsMatch(palabra, @"^\d+$") || palabra.Contains("@") || palabra.StartsWith("http"))
                    listaOtros.Add(palabra);
                else if (idioma == "es" && (palabra.EndsWith("ar") || palabra.EndsWith("er") || palabra.EndsWith("ir")))
                    listaVerbos.Add(palabra);
                else if (idioma == "en" && (palabra.EndsWith("ing") || palabra.EndsWith("ed")))
                    listaVerbos.Add(palabra);
                else
                    listaSustantivos.Add(palabra);
            }

            // 5. Guardar en BD
            var analisis = new AnalisisLexico
            {
                UsuarioId = null, // luego lo ligas al login
                Idioma = idioma,
                ArchivoNombre = archivo.FileName,
                TotalPalabras = palabras.Count,
                Fecha = DateTime.Now,
                Detalles = frecuencia.Select(f => new AnalisisDetalle
                {
                    Palabra = f.Palabra,
                    Tipo = "otro", // puedes mejorar para guardar clasificación real
                    Frecuencia = f.Conteo
                }).ToList()
            };

            _context.AnalisisLexico.Add(analisis);
            await _context.SaveChangesAsync();

            // 6. Devolver respuesta completa
            return Ok(new
            {
                mensaje = "Análisis procesado y guardado correctamente.",
                analisis.Id,
                analisis.ArchivoNombre,
                analisis.TotalPalabras,
                TopFrecuentes = frecuencia.OrderByDescending(f => f.Conteo).Take(5),
                MenosFrecuentes = frecuencia.OrderBy(f => f.Conteo).Take(5),
                Pronombres = listaPronombres,
                Nombres = listaNombres,
                Sustantivos = listaSustantivos,
                Verbos = listaVerbos,
                Otros = listaOtros
            });
        }
    }
}