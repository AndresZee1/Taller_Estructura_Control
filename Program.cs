using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estructura_de_control
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //clase #1, Ejercicio #1
            //Console.WriteLine("Ingrese un numero: ");

            //int numero = int.Parse(Console.ReadLine());

            //if (numero % 2 == 0)
            //{
            //    Console.WriteLine("El numero es par");
            //}
            //else
            //{
            //    Console.WriteLine("El numero es impar");
            //}

            // Ejercicio #2
            //Console.WriteLine("Ingrese la nota 1: ");
            //float nota1 = float.Parse(Console.ReadLine());
            //Console.WriteLine("Ingrese la nota 2: ");
            //float nota2 = float.Parse(Console.ReadLine());
            //Console.WriteLine("Ingrese la nota 3: ");
            //float nota3 = float.Parse(Console.ReadLine());

            //float promedio1 = nota1 * 0.20f;
            //float promedio2 = nota2 * 0.30f;
            //float promedio3 = nota3 * 0.50f;

            //float definitiva = promedio1 + promedio2 + promedio3;

            //Console.WriteLine("La nota definitiva es: " + definitiva.ToString("F2"));

            //if (definitiva >= 3.0f)
            //    Console.WriteLine("El estudiante aprobó.");
            //else
            //    Console.WriteLine("El estudiante no aprobó.");

            //Console.ReadKey();

            // Ejercicio #3 

            //Console.Write("Ingrese el precio del producto");
            //float precio = float.Parse(Console.ReadLine());

            //float descuento = 0.20f;

            //if (precio >= 100000)
            //{   float totalDescuento = precio * descuento;
            //    float precioFinal = precio - totalDescuento;
            //    Console.WriteLine("El precio final con descuento es: " + precioFinal.ToString("F2"));
            //}
            //else
            //{
            //    Console.WriteLine("El precio final es: " + precio.ToString("F2"));

            // Clase 2, Ejercicio #1

            //Console.Write("Ingrese el monto del prestamo: ");
            //double montoPrestamo = double.Parse(Console.ReadLine());
            //double tasa = 0.05;
            //int años = 5;

            //double interesTotal = montoPrestamo * tasa * años;
            //double interesAnual = montoPrestamo / tasa;
            //double interesTrimestre = interesAnual / 4; 
            //double interesmensual12 = interesAnual / 12;
            //double totalpagar = montoPrestamo + interesTotal;

            //Console.WriteLine(" Informe del prestamo ");
            //Console.WriteLine(" Interes pagado en un año: $" + interesAnual.ToString("F2"));
            //Console.WriteLine(" Interes pagado en un trimestre: $" + interesTrimestre.ToString("F2"));
            //Console.WriteLine(" Interes pagado en un mes: $" + interesmensual12.ToString("F2"));
            //Console.WriteLine(" Total a pagar al final del prestamo: $" + totalpagar.ToString("F2"));

            //Ejercicio #2

            //Console.Write("Ingresa el salario del empleado: ");
            //double salario = double.Parse(Console.ReadLine());
            //Console.Write("Ingrese el valor de ahorro mensual programado");
            //double ahorroMensual = double.Parse(Console.ReadLine());

            //float aportesalud = 12.5f;
            //float aportepension = 16.0f;

            //double deducciones = salario * (aportesalud + aportepension) / 100;
            //double salarioNeto = salario - deducciones;
            //double totalAhorro = ahorroMensual * 12;
            //Console.WriteLine(" Informe del empleado ");
            //Console.WriteLine(" Salario neto mensual: $" + salarioNeto.ToString("F2"));
            //Console.WriteLine(" Ahorro anual programado: $" + totalAhorro.ToString("F2"));
            //Console.WriteLine(" Deducciones por salud y pensión: $" + deducciones.ToString("F2"));


            //Ejercicio #3




            //Persona.PersonaCrud personaCrud = new Persona.PersonaCrud();
            //bool continuar = true;

            //while (continuar)
            //{
            //    Console.WriteLine("Seleccione una opción:");
            //    Console.WriteLine("1. Agregar Persona");
            //    Console.WriteLine("2. Editar Información");
            //    Console.WriteLine("3. Mostrar Personas");
            //    Console.WriteLine("4. Calcular Edad en Días");
            //    Console.WriteLine("5. Salir");
            //    int opcion = int.Parse(Console.ReadLine());
            //    switch (opcion)
            //    {
            //        case 1:
            //            personaCrud.AgregarPersona(null);
            //            break;
            //        case 2:
            //            personaCrud.EditarInformacion();
            //            break;
            //        case 3:
            //            personaCrud.MostrarPersonas();
            //            break;
            //        case 4:
            //            personaCrud.CalcularEdadEnDias();
            //            break;
            //        case 5:
            //            continuar = false;
            //            break;
            //        default:
            //            Console.WriteLine("Opción no válida. Intente de nuevo.");
            //            break;
            //    }
            //}
            // Ejercicio #4



            //Libro.BibliotecaCrud bibliotecaCrud = new Libro.BibliotecaCrud();
            //bool continuarBiblioteca = true;

            //while (continuarBiblioteca)
            //{
            //    Console.WriteLine("===== ADMINISTRACIÓN DE BIBLIOTECA =====");
            //    Console.WriteLine("1. Agregar Libro");
            //    Console.WriteLine("2. Listar Libros");
            //    Console.WriteLine("3. Buscar Libro por Título");
            //    Console.WriteLine("4. Salir");
            //    Console.Write("Seleccione una opción: ");
            //    int opcion = int.Parse(Console.ReadLine());

            //    switch (opcion)
            //    {
            //        case 1:
            //            bibliotecaCrud.AgregarLibro(null);
            //            break;
            //        case 2:
            //            bibliotecaCrud.ListarLibros();
            //            break;
            //        case 3:
            //            bibliotecaCrud.BuscarLibroPorTitulo();
            //            break;
            //        case 4:
            //            continuarBiblioteca = false;
            //            break;
            //        default:
            //            Console.WriteLine("Opción no válida. Intente de nuevo.\n");
            //            break;
            //    }
            //}

            // Ejercicio #5



            //MatriculaUniversitaria.MatriculaCrud matriculaCrud = new MatriculaUniversitaria.MatriculaCrud();
            //bool continuarMatricula = true;

            //while (continuarMatricula)
            //{
            //    Console.WriteLine("===== PROCESO DE MATRÍCULA UNIVERSITARIA 2020-3 =====");
            //    Console.WriteLine("1. Agregar Estudiante");
            //    Console.WriteLine("2. Mostrar Estudiantes");
            //    Console.WriteLine("3. Mostrar Resumen General");
            //    Console.WriteLine("4. Salir");
            //    Console.Write("Seleccione una opción: ");
            //    int opcion = int.Parse(Console.ReadLine());

            //    switch (opcion)
            //    {
            //        case 1:
            //            matriculaCrud.AgregarEstudiante(null);
            //            break;
            //        case 2:
            //            matriculaCrud.MostrarEstudiantes();
            //            break;
            //        case 3:
            //            matriculaCrud.MostrarResumen();
            //            break;
            //        case 4:
            //            continuarMatricula = false;
            //            break;
            //        default:
            //            Console.WriteLine("Opción no válida. Intente de nuevo.\n");
            //            break;
            //    }
            //}

            // Ejercicio #6


            //Empleado.EmpleadoCrud empleadoCrud = new Empleado.EmpleadoCrud();
            //bool continuar = true;

            //while (continuar)
            //{
            //    Console.WriteLine("===== EMPRESA COMPUTRONIC - CONTROL DE VENTAS =====");
            //    Console.WriteLine("1. Agregar Empleado");
            //    Console.WriteLine("2. Mostrar Ventas y Bonificaciones por Empleado");
            //    Console.WriteLine("3. Mostrar Resumen General del Día");
            //    Console.WriteLine("4. Salir");
            //    Console.Write("Seleccione una opción: ");
            //    int opcion = int.Parse(Console.ReadLine());

            //    switch (opcion)
            //    {
            //        case 1:
            //            empleadoCrud.AgregarEmpleado(null);
            //            break;
            //        case 2:
            //            empleadoCrud.MostrarEmpleados();
            //            break;
            //        case 3:
            //            empleadoCrud.MostrarResumenGeneral();
            //            break;
            //        case 4:
            //            continuar = false;
            //            break;
            //        default:
            //            Console.WriteLine("Opción no válida. Intente de nuevo.\n");
            //            break;
            //    }
            //}

            // Ejercicio #7

            //Conductor.ConductorCrud conductorCrud = new Conductor.ConductorCrud();
            //bool continuarSeguros = true;

            //while (continuarSeguros)
            //{
            //    Console.WriteLine("===== OFICINA DE SEGUROS - ACCIDENTES DE TRÁNSITO =====");
            //    Console.WriteLine("1. Agregar Conductor");
            //    Console.WriteLine("2. Mostrar Estadísticas");
            //    Console.WriteLine("3. Salir");
            //    Console.Write("Seleccione una opción: ");
            //    int opcion = int.Parse(Console.ReadLine());

            //    switch (opcion)
            //    {
            //        case 1:
            //            conductorCrud.AgregarConductor(null);
            //            break;
            //        case 2:
            //            conductorCrud.MostrarEstadisticas();
            //            break;
            //        case 3:
            //            continuarSeguros = false;
            //            break;
            //        default:
            //            Console.WriteLine("Opción no válida. Intente de nuevo.\n");
            //            break;
            //    }
            //}

            // Ejercicio #8

            //EmpleadoTikTok.TikTokCrud tiktokCrud = new EmpleadoTikTok.TikTokCrud();
            //bool continuarTikTok = true;

            //while (continuarTikTok)
            //{
            //    Console.WriteLine("===== TIKTOK - BONIFICACIONES =====");
            //    Console.WriteLine("1. Agregar empleado");
            //    Console.WriteLine("2. Mostrar estadisticas de bonos");
            //    Console.WriteLine("3. Salir");
            //    Console.Write("Seleccione una opción: ");
            //    int opcion = int.Parse(Console.ReadLine());

            //    switch (opcion)
            //    {
            //        case 1:
            //            tiktokCrud.AgregarEmpleado();
            //            break;
            //        case 2:
            //            tiktokCrud.MostrarEstadisticas();
            //            break;
            //        case 3:
            //            continuarTikTok = false;
            //            break;
            //        default:
            //            Console.WriteLine("Opción no válida. Intente de nuevo.\n");
            //            break;
            //    }
            //}
            // Ejercicio #9



            DistribucionQuimicos.Distribucion distribucion = new DistribucionQuimicos.Distribucion();
            distribucion.IniciarCarga();






















        }

    }
}
