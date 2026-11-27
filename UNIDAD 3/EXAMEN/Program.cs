using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen2daOp
{
    //Ejercicio 4: Moderacion automatizada de contenido de redes sociales

    public class Regla
    {
        public string Nombre;
        public int Prioridad;

        public Regla(string nombre, int prioridad)
        {
            Nombre = nombre;
            Prioridad = prioridad;
        }
    }
    class Program
    {
        static bool Regla1(List<string> hechos)
        {
            if (hechos.Contains("PALABRAS_OFENSIVAS") && !hechos.Contains("USUARIO_VERIFICADO") && !hechos.Contains("CONTENIDO_TOXICO"))
            {
                hechos.Add("CONTENIDO_TOXICO");
                return true;
            }
            else
                return false;
        }
        static bool Regla2(List<string> hechos)
        {
            if (hechos.Contains("CONTENIDO_TOXICO") && hechos.Contains("CUENTA_NUEVA") && !hechos.Contains("INFRACCION_GRAVE"))
            {
                hechos.Add("INFRACCION_GRAVE");
                return true;
            }
            else
                return false;
        }
        static bool Regla3(List<string> hechos)
        {
            if (hechos.Contains("INFRACCION_GRAVE") && hechos.Contains("REPORTES_MULTIPLES") && !hechos.Contains("SUSPENDER_CUENTA"))
            {
                hechos.Add("SUSPENDER_CUENTA");
                return true;
            }
            else
                return false;
        }
        static bool Regla4(List<string> hechos)
        {
            if (hechos.Contains("CONTENIDO_TOXICO") && !hechos.Contains("CUENTA_NUEVA") && !hechos.Contains("OCULTAR_PUBLICACION"))
            {
                hechos.Add("OCULTAR_PUBLICACION");
                return true;
            }
            else
                return false;
        }

        static void Ejecutar(string titulo, List<string> hechos, Regla r1, Regla r2, Regla r3, Regla r4)
        {
            Console.WriteLine(titulo);
            Console.WriteLine($"Hechos iniciales: {{ {string.Join(", ", hechos)} }}");

            bool huboCambio = true;
            bool disparoAlguna = false;

            while (huboCambio)
            {
                huboCambio = false;

                if (Regla1(hechos))
                {
                    Console.WriteLine($"Disparando {r1.Nombre} (Prioridad: {r1.Prioridad} -> +CONTENIDO_TOXICO");
                    huboCambio = true;
                    disparoAlguna = true;
                }
                if (Regla2(hechos))
                {
                    Console.WriteLine($"Disparando {r2.Nombre} (Prioridad: {r2.Prioridad} -> +INFRACCION_GRAVE");
                    huboCambio = true;
                    disparoAlguna = true;
                }
                if (Regla3(hechos))
                {
                    Console.WriteLine($"Disparando {r3.Nombre} (Prioridad: {r3.Prioridad} -> +SUSPENDER_CUENTA");
                    huboCambio = true;
                    disparoAlguna = true;
                }
                if (Regla4(hechos))
                {
                    Console.WriteLine($"Disparando {r4.Nombre} (Prioridad: {r4.Prioridad} -> +OCULTAR_PUBLICACION");
                    huboCambio = true;
                    disparoAlguna = true;
                }
            }

            if(disparoAlguna == false)
            {
                Console.WriteLine("Punto fijo alcanzado sin disparos");
            }

            Console.WriteLine($"Hechos finales: {{ { string.Join(", ", hechos) } }} \n");
        }

        static void Main(string[] args)
        {
            Regla R1 = new Regla("R1", 65);
            Regla R2 = new Regla("R2", 80);
            Regla R3 = new Regla("R3", 90);
            Regla R4 = new Regla("R4", 70);

            var caso1 = new List<string> { "PALABRAS_OFENSIVAS", "CUENTA_NUEVA", "REPORTES_MULTIPLES" };
            Ejecutar("CASO 1: ", caso1, R1, R2, R3, R4);

            var caso2 = new List<string> { "PALABRAS_OFENSIVAS" };
            Ejecutar("CASO 2: ", caso2, R1, R2, R3, R4);

            var caso3 = new List<string> { "PALABRAS_OFENSIVAS", "USUARIO_VERIFICADO" };
            Ejecutar("CASO 3: ", caso3, R1, R2, R3, R4);
        }
    }
}
