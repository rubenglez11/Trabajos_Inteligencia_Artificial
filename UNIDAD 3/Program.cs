using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBR
{ 
    public enum Hecho
    {
        A, //Monto Superior al límite
        B, //Ubicación extranjera no habitual
        C, //Intervalo de tiempo entre operaciones bajo (< 1 hora) 
        D, //Distancia geográfica entre operaciones alto (> 500 km)}
        E, //Alto número de intentos fallidos de NIP (>= 3)  
        F, //Intento de acceso en cajero automático
        G, //Monto muy bajo (< $50)
        H, //Alta frecuencia de intentos en pocos minutos
        I, //Alerta de fraude
        J, //Bloqueo temporal de transacción
        K, //Notificación al cliente
        L, //Paso a revisión manual 
        M, //Registro previo de aviso de viaje del usuario 
        N, //Aprobación de transacción
        O, //Bloqueo de cuenta
        P //Bloqueo de tarjeta
    }

    public class ReglaProduccion
    {
        public string Nombre { get; set; }
        public int Prioridad { get; set; }
        public Func<HashSet<Hecho>, bool> Antecedente { get; set; }
        public List<Hecho> ConsecuenteAdd { get; set; } = new List<Hecho>();
        public List<Hecho> ConsecuenteRemove { get; set; } = new List<Hecho>();

        public bool Evaluar(HashSet<Hecho> baseHechos) => Antecedente(baseHechos);
    }

    public class MotorInferencia
    {
        private readonly HashSet<Hecho> _baseHechos = new HashSet<Hecho>();
        private readonly List<ReglaProduccion> _baseConocimiento = new List<ReglaProduccion>();
        private readonly HashSet<string> _reglasDisparadas = new HashSet<string>();

        public MotorInferencia(IEnumerable<Hecho> hechosIniciales)
        {
            foreach (var h in hechosIniciales) _baseHechos.Add(h);
            CargarReglas();
        }

        private void CargarReglas()
        {
            // R1: ( A ∧ B ) -> ( I ∧ J )  (Prioridad 90) 
            _baseConocimiento.Add(new ReglaProduccion
            {
                Nombre = "R1",
                Prioridad = 90,
                Antecedente = bh => bh.Contains(Hecho.A) && bh.Contains(Hecho.B),
                ConsecuenteAdd = new List<Hecho> { Hecho.I, Hecho.J }
            });

            // R2: ( C ∧ D ) -> ( I ∧ J )  (Prioridad 85) 
            _baseConocimiento.Add(new ReglaProduccion
            {
                Nombre = "R2",
                Prioridad = 85,
                Antecedente = bh => bh.Contains(Hecho.C) && bh.Contains(Hecho.D),
                ConsecuenteAdd = new List<Hecho> { Hecho.I, Hecho.J }
            });

            // R3: ( E ∧ F ) -> ( J ∧ K ) (Prioridad 80) 
            _baseConocimiento.Add(new ReglaProduccion
            {
                Nombre = "R3",
                Prioridad = 80,
                Antecedente = bh => bh.Contains(Hecho.E) && bh.Contains(Hecho.F),
                ConsecuenteAdd = new List<Hecho> { Hecho.J, Hecho.K }
            });

            // R4: ( G ∧ H ) -> ( I ∧ L )  (Prioridad 70) 
            _baseConocimiento.Add(new ReglaProduccion
            {
                Nombre = "R4",
                Prioridad = 70,
                Antecedente = bh => bh.Contains(Hecho.G) && bh.Contains(Hecho.H),
                ConsecuenteAdd = new List<Hecho> { Hecho.I, Hecho.L }
            });

            // R5: ( A ∧ B ∧ M ) -> ( ¬I ∧ N ) (Prioridad 40) 
            _baseConocimiento.Add(new ReglaProduccion
            {
                Nombre = "R5",
                Prioridad = 40,
                Antecedente = bh => bh.Contains(Hecho.A) && bh.Contains(Hecho.B) && bh.Contains(Hecho.M),
                ConsecuenteAdd = new List<Hecho> { Hecho.N },
                ConsecuenteRemove = new List<Hecho> { Hecho.I }
            });
        }

        public void EjecutarCiclo()
        {
            Console.WriteLine($"Base de Hechos Inicial: {{ {string.Join(", ", _baseHechos)} }}\n");
            bool cambio = true;
            int paso = 1;

            while (cambio)
            {
                cambio = false;
                ReglaProduccion rMax = null;

                foreach (var r in _baseConocimiento)
                {
                    if (!_reglasDisparadas.Contains(r.Nombre) && r.Evaluar(_baseHechos))
                    {
                        if (rMax == null || r.Prioridad > rMax.Prioridad)
                            rMax = r;
                    }
                }
                    
                if (rMax == null) break;

                Console.WriteLine($"[Paso {paso++}] Disparando {rMax.Nombre} (Prioridad: {rMax.Prioridad})");
                _reglasDisparadas.Add(rMax.Nombre);

                foreach (var h in rMax.ConsecuenteAdd)
                {
                    if (_baseHechos.Add(h))
                    {
                        Console.WriteLine($"   + Hecho deducido/añadido: {h}");
                        cambio = true;
                    }
                }

                foreach (var h in rMax.ConsecuenteRemove)
                {
                    if (_baseHechos.Remove(h))
                    {
                        Console.WriteLine($"   - Hecho retractado/eliminado: {h}");
                        cambio = true;
                    }
                }
            }

            Console.WriteLine($"Base de Hechos Final: {{ {string.Join(", ", _baseHechos)} }}");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            Console.WriteLine(" Escenario de Detección de Monto Alto en Extranjero (A, B)");
            var hechosCaso1 = new List<Hecho> { Hecho.A, Hecho.B, Hecho.M };
            var motor1 = new MotorInferencia(hechosCaso1);
            motor1.EjecutarCiclo();

            Console.WriteLine(new string('-', 60));

            Console.WriteLine("Escenario de Bloqueo por Intentos Fallidos de NIP (E, F)");
            var hechosCaso2 = new List<Hecho> { Hecho.E, Hecho.F };
            var motor2 = new MotorInferencia(hechosCaso2);
            motor2.EjecutarCiclo();
        }
    }
}
