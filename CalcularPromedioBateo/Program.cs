using System;
    using System.Collections.Generic;

    namespace CalcularPromedioBateo
    {
       
        public class Jugador
        {
            
            public string Nombre { get; set; }
           
            public string Equipo { get; set; }
          
            public int Hits { get; set; }
           
            public int JuegosJugados { get; set; }
           
            public int Carreras { get; set; }

           
            public Jugador(string nombre, string equipo, int hits, int juegos, int carreras)
            {
                Nombre = nombre;
                Equipo = equipo;
                Hits = hits;
                JuegosJugados = juegos;
                Carreras = carreras;
            }

            
            public double CalPromedio()
            {
                if (JuegosJugados == 0) return 0;
                return (double)Hits / JuegosJugados;
            }
        }

      
        class Program
        {
            static void Main(string[] args)
            {
             
                List<Jugador> jugadores = new List<Jugador>
                {
                  new Jugador("Juan Soto", "Tigres del Licey", 52, 45, 28),
                  new Jugador("Vladimir Guerrero Jr", "Leones del Escogido", 61, 48, 35),
                  new Jugador("Fernando Tatis Jr", "Águilas Cibaeñas", 48, 42, 30),
                  new Jugador("Julio Rodríguez", "Estrellas Orientales", 58, 50, 32),
                  new Jugador("Rafael Devers", "Toros del Este", 55, 47, 29),
                  new Jugador("Wander Franco", "Tigres del Licey", 45, 40, 25)
                };

          
                    Console.WriteLine("SISTEMA DE GESTION DE BEISBOL DOMINICANO ===\n");
                    Console.WriteLine("Promedio de bateo por jugador:\n");

                
                foreach (var jugador in jugadores)
                {
                    double promedio = jugador.CalPromedio();
                    Console.WriteLine($"{jugador.Nombre} ({jugador.Equipo}): {promedio:F3}");
                }
            }
        }
    }
