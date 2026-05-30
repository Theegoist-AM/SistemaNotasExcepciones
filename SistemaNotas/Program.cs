using System;

namespace SistemaNotas
{

    public class Estudiante
    {
        public string Nombre { get; set; }

        public double[] Notas { get; set; }

   
        public double Promedio { get; private set; }

        public Estudiante(string nombre, double[] notas)
        {
            Nombre = nombre;
            Notas = notas;

            CalcularPromedio();
        }


        private void CalcularPromedio()
        {
            double suma = 0;

            foreach (double nota in Notas)
            {
                suma += nota;
            }

            Promedio = suma / Notas.Length;
        }

  
        public bool Aprueba()
        {
            return Promedio >= 70;
        }

     
        public string ObtenerEstado()
        {
            return Aprueba() ? "APROBADO" : "REPROBADO";
        }

 
        public void MostrarResultado()
        {
            Console.WriteLine();
            Console.WriteLine("===== RESULTADO =====");

            Console.WriteLine("Estudiante: " + Nombre);

            for (int i = 0; i < Notas.Length; i++)
            {
                Console.WriteLine("Nota " + (i + 1) + ": " + Notas[i]);
            }

            Console.WriteLine("Promedio: " + Promedio.ToString("F2"));
            Console.WriteLine("Estado: " + ObtenerEstado());

            Console.WriteLine("=====================");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool repetirPrograma = true;

            while (repetirPrograma)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("===== SISTEMA DE NOTAS =====");
                    Console.WriteLine();

                    
                    Console.Write("Ingrese el nombre del estudiante: ");
                    string nombre = Console.ReadLine();

                    
                    double[] notas = new double[4];

                    
                    for (int i = 0; i < 4; i++)
                    {
                        Console.Write("Ingrese la nota " + (i + 1) + " (0 - 100): ");

                        double nota = Convert.ToDouble(Console.ReadLine());

                     
                        if (nota < 0 || nota > 100)
                        {
                            throw new Exception("La nota debe estar entre 0 y 100.");
                        }

                        notas[i] = nota;
                    }

                    
                    Estudiante estudiante = new Estudiante(nombre, notas);

                 
                    estudiante.MostrarResultado();
                }
                catch (FormatException)
                {
                    Console.WriteLine();
                    Console.WriteLine("ERROR: Debe ingresar solamente numeros.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("ERROR: " + ex.Message);
                }

                
                Console.WriteLine();
                Console.Write("¿Desea intentarlo de nuevo? (S/N): ");
                string respuesta = Console.ReadLine().ToUpper();

                if (respuesta != "S")
                {
                    repetirPrograma = false;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }
    }
}
