using IronPython.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Scripting.Hosting;
using MiniSistemaDeAnalisis.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Text.Json;


namespace MiniSistemaDeAnalisis.Pages
{
    public class IndexModel : PageModel
    {
       // private readonly MyDbContext _context;

        public string TextoAnalizar { get; set; }

        public int NumeroTotalPalabras { get; set; }

        public int NumeroTotalCaracteres { get; set; }

        public List<(string Palabra, int Frecuencia)> PalabrasMasFrecuentes { get; set; } = new();

        public int NumeroLetrasTotal { get; set; }

        public List<(string Letra, int Frecuencia)> ConteoLetras { get; set; } = new();

        public double LongitudMediaPalabras { get; set; }

        public string Etiquetas { get; set; } = "[]";

        public string Valores { get; set; } = "[]";

        public string EtiquetasLetras { get; set; } = "[]";

        public string ValoresLetras { get; set; } = "[]";



        public void OnGet()
        {

        }

        public void OnPostSubmit(Texto t)
        {
      
            this.TextoAnalizar = t.TextoAAnalizar;

          
         

            string pathPy = @"C:\Users\Prueba_Técnica\Reebeca\analisis.py";


            //Ejecución del script de python
            ScriptRuntime py = Python.CreateRuntime();
            dynamic pyprogram = py.UseFile(pathPy); 
            dynamic resultado = pyprogram.analizar(this.TextoAnalizar);
            string jsonString = JsonSerializer.Serialize(resultado);
            
            
            NumeroTotalPalabras = resultado["Numero total de palabras:"];
            NumeroTotalCaracteres = resultado["Numero total de caracteres (sin contar espacios):"];

            
            foreach (var r in resultado["Las 5 palabras mas frecuentes (no case sensitive):"])
            {
                string palabra = r[0].ToString();
                int frecuencia = Convert.ToInt32(r[1]);
                PalabrasMasFrecuentes.Add((palabra, frecuencia));

            }

            //Valores para grafo palabras
            Etiquetas = JsonSerializer.Serialize(PalabrasMasFrecuentes.Select(p => p.Palabra).ToList());
            Valores = JsonSerializer.Serialize(PalabrasMasFrecuentes.Select(p => p.Frecuencia).ToList());


            foreach (var r in resultado["Conteo por letra:"])
            {
                string letra = r[0].ToString();
                int frecuencia = Convert.ToInt32(r[1]);
                ConteoLetras.Add((letra, frecuencia));

            }

            //Valores para grafo letras
            EtiquetasLetras = JsonSerializer.Serialize(ConteoLetras.Select(p => p.Letra).ToList());
            ValoresLetras = JsonSerializer.Serialize(ConteoLetras.Select(p => p.Frecuencia).ToList());


            NumeroLetrasTotal = resultado["Conteo de letras total:"];
            LongitudMediaPalabras = resultado["Longitud media de las palabras"];
            LongitudMediaPalabras = Math.Truncate(LongitudMediaPalabras * 100) / 100;

            //TEST: LA CONEXION FUNCIONA
            //string pathPyTest = @"C:\Users\Prueba_Técnica\Reebeca\hola.py";
            //dynamic pyprogram = py.UseFile(pathPyTest);
            //pyprogram.prueba(this.TextoAnalizar);

        }


    }
}
