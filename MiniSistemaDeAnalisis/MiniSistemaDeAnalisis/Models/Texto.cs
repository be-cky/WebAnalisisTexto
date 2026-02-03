using Microsoft.AspNetCore.Mvc;

namespace MiniSistemaDeAnalisis.Models
{
    public class Texto
    {
        

        [BindProperty]
        public string TextoAAnalizar { get; set; }


    }
}
