using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estructura_de_control
{
    internal class Estudiante
    {
        public int _Id { get; set; }
        public string _Nombre { get; set; }
        public string _Programa { get; set; }
        public int _Creditos { get; set; }
        public double _ValorMatricula { get; set; }

        public Estudiante(int id, string nombre, string programa, int creditos, double valorMatricula)
        {
            _Id = id;
            _Nombre = nombre;
            _Programa = programa;
            _Creditos = creditos;
            _ValorMatricula = valorMatricula;
        }

        public class MatriculaCrud
        {
            public List<Estudiante> estudiantes = new List<Estudiante>();
            public int siguienteId = 1;
            public const double VALOR_CREDITO = 200000;

            public void AgregarEstudiante(Estudiante estudiante)
            {
                Console.Write("Ingrese el nombre del estudiante: ");
                string nombre = Console.ReadLine();

                Console.WriteLine("Seleccione el programa académico:");
                Console.WriteLine("1. Ingeniería de Sistemas (20 créditos)");
                Console.WriteLine("2. Administración de Empresas (18 créditos)");
                Console.WriteLine("3. Contaduría Pública (16 créditos)");
                Console.WriteLine("4. Derecho (22 créditos)");
                Console.WriteLine("5. Psicología (19 créditos)");
                Console.Write("Opción: ");
                int opcionPrograma = int.Parse(Console.ReadLine());

                string programa = "";
                int creditos = 0;

                switch (opcionPrograma)
                {
                    case 1:
                        programa = "Ingeniería de Sistemas";
                        creditos = 20;
                        break;
                    case 2:
                        programa = "Administración de Empresas";
                        creditos = 18;
                        break;
                    case 3:
                        programa = "Contaduría Pública";
                        creditos = 16;
                        break;
                    case 4:
                        programa = "Derecho";
                        creditos = 22;
                        break;
                    case 5:
                        programa = "Psicología";
                        creditos = 19;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. No se registró el estudiante.\n");
                        return;
                }

                double valorMatricula = creditos * VALOR_CREDITO;

                estudiante = new Estudiante(siguienteId++, nombre, programa, creditos, valorMatricula);
                estudiantes.Add(estudiante);

                Console.WriteLine("Estudiante agregado correctamente.\n");
            }

            public void MostrarEstudiantes()
            {
                if (estudiantes.Count == 0)
                {
                    Console.WriteLine("No hay estudiantes registrados.\n");
                    return;
                }

                Console.WriteLine("Lista de estudiantes matriculados:");
                foreach (var estudiante in estudiantes)
                {
                    Console.WriteLine($"ID: {estudiante._Id}, Nombre: {estudiante._Nombre}, Programa: {estudiante._Programa}, Créditos: {estudiante._Creditos}, Valor Matrícula: ${estudiante._ValorMatricula:N0}");
                }
                Console.WriteLine();
            }

            public void BuscarEstudiantePorNombre()
            {
                Console.Write("Ingrese el nombre del estudiante a buscar: ");
                string nombreBusqueda = Console.ReadLine();

                var resultados = estudiantes.Where(e => e._Nombre.ToLower().Contains(nombreBusqueda.ToLower())).ToList();

                if (resultados.Count > 0)
                {
                    Console.WriteLine("Estudiantes encontrados:");
                    foreach (var estudiante in resultados)
                    {
                        Console.WriteLine($"ID: {estudiante._Id}, Nombre: {estudiante._Nombre}, Programa: {estudiante._Programa}, Créditos: {estudiante._Creditos}, Valor Matrícula: ${estudiante._ValorMatricula:N0}");
                    }
                }
                else
                {
                    Console.WriteLine("No se encontraron estudiantes con ese nombre.\n");
                }
            }
        }
    }
}
