using Ejercicios_RP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Ejercicios_RP.Controllers
{
    public class HomeController : Controller
    {
        // ==========================
        // MENÚ PRINCIPAL
        // ==========================

        public IActionResult Index()
        {
            return View();
        }

        // ==========================
        // PROGRAMA 1 - IMC
        // ==========================

        public IActionResult IMC()
        {
            return View();
        }

        [HttpPost]
        public IActionResult IMC(ImcModel model)
        {
            model.Resultado = model.Peso / (model.Altura * model.Altura);

            if (model.Resultado < 18)
            {
                model.Clasificacion = "Peso Bajo";
                model.Imagen = "/img/bajo.png";
            }
            else if (model.Resultado < 25)
            {
                model.Clasificacion = "Peso Normal";
                model.Imagen = "/img/normal.png";
            }
            else if (model.Resultado < 27)
            {
                model.Clasificacion = "Sobrepeso";
                model.Imagen = "/img/sobrepeso.png";
            }
            else if (model.Resultado < 30)
            {
                model.Clasificacion = "Obesidad Grado I";
                model.Imagen = "/img/obesidad1.png";
            }
            else if (model.Resultado < 40)
            {
                model.Clasificacion = "Obesidad Grado II";
                model.Imagen = "/img/obesidad2.png";
            }
            else
            {
                model.Clasificacion = "Obesidad Grado III";
                model.Imagen = "/img/obesidad3.png";
            }

            return View(model);
        }

        // ==========================
        // PROGRAMA 2 - CIFRADO
        // ==========================

        public IActionResult Cifrado()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cifrado(CifradoModel model, string accion)
        {
            if (accion == "Codificar")
            {
                model.Resultado = Codificar(model.Mensaje, model.N);
            }
            else
            {
                model.Resultado = Decodificar(model.Mensaje, model.N);
            }

            return View(model);
        }

        public string Codificar(string texto, int n)
        {
            string abecedario = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            texto = texto.ToUpper();

            StringBuilder resultado = new StringBuilder();

            foreach (char letra in texto)
            {
                if (letra == ' ')
                {
                    resultado.Append(' ');
                }
                else
                {
                    int posicion = abecedario.IndexOf(letra);

                    int nuevaPosicion = (posicion + n) % 26;

                    resultado.Append(abecedario[nuevaPosicion]);
                }
            }

            return resultado.ToString();
        }

        public string Decodificar(string texto, int n)
        {
            string abecedario = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            texto = texto.ToUpper();

            StringBuilder resultado = new StringBuilder();

            foreach (char letra in texto)
            {
                if (letra == ' ')
                {
                    resultado.Append(' ');
                }
                else
                {
                    int posicion = abecedario.IndexOf(letra);

                    int nuevaPosicion = (posicion - n + 26) % 26;

                    resultado.Append(abecedario[nuevaPosicion]);
                }
            }

            return resultado.ToString();
        }

        // ==========================
        // PROGRAMA 3 - BINOMIO
        // ==========================

        public IActionResult Binomio()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Binomio(BinomioModel model)
        {
            model.Resultado = Math.Pow(
                (model.a * model.x) +
                (model.b * model.y),
                model.n
            );

            return View(model);
        }

        // ==========================
        // PROGRAMA 4 - ARREGLO
        // ==========================

        public IActionResult Arreglo()
        {
            Random rnd = new Random();

            List<int> numeros = new List<int>();

            for (int i = 0; i < 20; i++)
            {
                numeros.Add(rnd.Next(0, 101));
            }

            int suma = numeros.Sum();

            double promedio = numeros.Average();

            var grupos = numeros.GroupBy(x => x)
                                .OrderByDescending(g => g.Count());

            int maxFrecuencia = grupos.First().Count();

            var modas = grupos
                .Where(g => g.Count() == maxFrecuencia)
                .Select(g => g.Key);

            List<int> ordenados = numeros.OrderBy(x => x).ToList();

            double mediana =
                (ordenados[9] + ordenados[10]) / 2.0;

            ArregloModel model = new ArregloModel()
            {
                Numeros = numeros,
                Suma = suma,
                Promedio = promedio,
                Moda = string.Join(", ", modas),
                Mediana = mediana
            };

            return View(model);
        }
    }
}