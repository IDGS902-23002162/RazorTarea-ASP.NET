using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace RazorTarea_ASP.NET.Pages
{
    public class Programa1Model : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double? IMC { get; set; }
        public string Clasificacion { get; set; }
        public string RutaImagen { get; set; }

        public void OnGet()
        {

        }

        public void OnPost()
        {
 
            if (Altura > 0 && Peso > 0)
            {
 
                IMC = Peso / Math.Pow(Altura, 2);

                if (IMC < 18)
                {
                    Clasificacion = "Peso Bajo";
                    RutaImagen = "/images/peso_bajo.png";
                }
                else if (IMC >= 18 && IMC < 25)
                {
                    Clasificacion = "Peso Normal";
                    RutaImagen = "/images/peso_normal.png";
                }
                else if (IMC >= 25 && IMC < 27)
                {
                    Clasificacion = "Sobre peso";
                    RutaImagen = "/images/sobre_peso.png";
                }
                else if (IMC >= 27 && IMC < 30)
                {
                    Clasificacion = "Obesidad grado I";
                    RutaImagen = "/images/obesidad_1.png";
                }
                else if (IMC >= 30 && IMC < 40)
                {
                    Clasificacion = "Obesidad grado II";
                    RutaImagen = "/images/obesidad_2.png";
                }
                else
                {
                    Clasificacion = "Obesidad grado III";
                    RutaImagen = "/images/obesidad_3.png";
                }
            }
        }
    }
}