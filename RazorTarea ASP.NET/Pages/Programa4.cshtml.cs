using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorTarea_ASP.NET.Pages
{
    public class Programa4Model : PageModel
    {
        public int[] Numeros { get; set; }
        public int[] NumerosOrdenados { get; set; }
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Moda { get; set; }
        public double Mediana { get; set; }
        public bool Generado { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            Random rnd = new Random();
            Numeros = new int[20];

            for (int i = 0; i < 20; i++)
            {
                Numeros[i] = rnd.Next(0, 101);
            }

            Suma = Numeros.Sum();
            Promedio = Numeros.Average();
            NumerosOrdenados = Numeros.OrderBy(n => n).ToArray();

            var agrupados = Numeros.GroupBy(n => n);
            int maxRepeticiones = agrupados.Max(g => g.Count());
            Moda = agrupados.Where(g => g.Count() == maxRepeticiones).Select(g => g.Key).ToList();

            int mitad = NumerosOrdenados.Length / 2;
            Mediana = (NumerosOrdenados[mitad - 1] + NumerosOrdenados[mitad]) / 2.0;

            Generado = true;
        }
    }
}