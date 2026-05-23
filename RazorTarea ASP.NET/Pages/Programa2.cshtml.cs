using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorTarea_ASP.NET.Pages
{
    public class Programa2Model : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; }

        [BindProperty]
        public int N { get; set; }

        [BindProperty]
        public string Accion { get; set; }

        public string Resultado { get; set; }
        public string MensajeOriginal { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!string.IsNullOrEmpty(Mensaje) && N > 0)
            {
                string alfabeto = "ABCDEFGHIJKLMNOPQRSTUVXYZ";
                string mensajeLimpio = Mensaje.ToUpper();
                string textoProcesado = "";

                foreach (char c in mensajeLimpio)
                {
                    int index = alfabeto.IndexOf(c);

                    if (index != -1)
                    {
                        if (Accion == "Codificar")
                        {
                            int nuevoIndex = (index + N) % 25;
                            textoProcesado += alfabeto[nuevoIndex];
                        }
                        else
                        {
                            int nuevoIndex = (index - N) % 25;
                            if (nuevoIndex < 0)
                            {
                                nuevoIndex += 25;
                            }
                            textoProcesado += alfabeto[nuevoIndex];
                        }
                    }
                    else
                    {
                        textoProcesado += c;
                    }
                }

                Resultado = textoProcesado;
                MensajeOriginal = Mensaje;
            }
        }
    }
}