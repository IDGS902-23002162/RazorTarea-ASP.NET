using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorTarea_ASP.NET.Pages
{
    public class Programa3Model : PageModel
    {
        [BindProperty]
        public double A { get; set; }

        [BindProperty]
        public double B { get; set; }

        [BindProperty]
        public double X { get; set; }

        [BindProperty]
        public double Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double? Resultado { get; set; }
        public bool Calculado { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (N >= 0)
            {
                double suma = 0;

                for (int k = 0; k <= N; k++)
                {
                    double combinacion = CalcularCombinacion(N, k);
                    double term1 = Math.Pow(A * X, N - k);
                    double term2 = Math.Pow(B * Y, k);
                    suma += combinacion * term1 * term2;
                }

                Resultado = suma;
                Calculado = true;
            }
        }

        private double CalcularFactorial(int numero)
        {
            if (numero <= 1) return 1;

            double resultado = 1;
            for (int i = 2; i <= numero; i++)
            {
                resultado *= i;
            }
            return resultado;
        }

        private double CalcularCombinacion(int n, int k)
        {
            return CalcularFactorial(n) / (CalcularFactorial(k) * CalcularFactorial(n - k));
        }
    }
}