using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

public class AnalisisService
{
    private readonly AnalisisDbContext _context;

    public AnalisisService(AnalisisDbContext context)
    {
        _context = context;
    }

    public async Task<object> ProcesarArchivo(IFormFile archivo, string idioma)
    {
        using var reader = new StreamReader(archivo.OpenReadStream());
        var contenido = await reader.ReadToEndAsync();

        // Normalizar texto
        var palabras = Regex.Split(contenido.ToLower(), @"\W+")
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .ToList();

        if (!palabras.Any())
            throw new Exception("El archivo no contiene palabras válidas.");

        // Contar frecuencias
        var frecuencia = palabras
            .GroupBy(p => p)
            .Select(g => new { Palabra = g.Key, Conteo = g.Count() })
            .ToList();

        // Diccionarios básicos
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

        // Clasificación
        var listaPronombres = new List<string>();
        var listaNombres = new List<string>();
        var listaSustantivos = new List<string>();
        var listaVerbos = new List<string>();
        var listaOtros = new List<string>();

        foreach (var palabra in palabras.Distinct())
        {
            if (pronombres.Contains(palabra))
                listaPronombres.Add(palabra);
            else if (Regex.IsMatch(palabra, @"^[A-ZÁÉÍÓÚÑ]")) // Empieza en mayúscula → nombre propio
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

        // Guardar en BD (simplificado)
        var analisis = new AnalisisLexico
        {
            Idioma = idioma,
            ArchivoNombre = archivo.FileName,
            TotalPalabras = palabras.Count,
            Fecha = DateTime.Now,
            Detalles = frecuencia.Select(f => new AnalisisDetalle
            {
                Palabra = f.Palabra,
                Tipo = ClasificarPalabra(f.Palabra, idioma, pronombres),
                Frecuencia = f.Conteo
            }).ToList()
        };

        _context.AnalisisLexico.Add(analisis);
        await _context.SaveChangesAsync();

        // Retornar desglose
        return new
        {
            TotalPalabras = palabras.Count,
            TopFrecuentes = frecuencia.OrderByDescending(f => f.Conteo).Take(5),
            MenosFrecuentes = frecuencia.OrderBy(f => f.Conteo).Take(5),
            Pronombres = listaPronombres,
            Nombres = listaNombres,
            Sustantivos = listaSustantivos,
            Verbos = listaVerbos,
            Otros = listaOtros
        };
    }

    private string ClasificarPalabra(string palabra, string idioma, string[] pronombres)
    {
        if (pronombres.Contains(palabra)) return "pronombre";
        if (palabra.Any(char.IsUpper)) return "nombre";
        if (Regex.IsMatch(palabra, @"^\d+$") || palabra.Contains("@") || palabra.StartsWith("http")) return "otro";

        if (idioma == "es" && (palabra.EndsWith("ar") || palabra.EndsWith("er") || palabra.EndsWith("ir"))) return "verbo";
        if (idioma == "en" && (palabra.EndsWith("ing") || palabra.EndsWith("ed"))) return "verbo";

        return "sustantivo";
    }
}