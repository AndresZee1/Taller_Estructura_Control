using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estructura_de_control
{
    internal class Persona

    {
        public int _Id { get; set; }

        public string _Nombre { get; set; }
        public int _Edad { get; set; }

        public string _Genero { get; set; }

        public string _Telefono {get; set; }

        public Persona(int id,string nombre, int edad, string genero, string telefono)
        {
            _Id = id;
            _Nombre = nombre;
            _Edad = edad;
            _Genero = genero;
            _Telefono = telefono;
        }

        public class PersonaCrud
        {
            public List<Persona> personas = new List<Persona>();
            public int siguienteId = 1;

            public void AgregarPersona(Persona persona)
            {
                Console.Write("Ingrese su nombre: ");
                string nombre = Console.ReadLine();
                Console.Write("Ingrese su edad: ");
                int edad = int.Parse(Console.ReadLine());
                Console.Write("Ingrese su genero: ");
                string genero = Console.ReadLine();
                Console.Write("Ingrese su telefono: ");
                string telefono = (Console.ReadLine());
                persona = new Persona(siguienteId++, nombre, edad, genero, telefono);


                personas.Add(persona);

            }

            public void EditarInformacion()
            { 
                Console.Write("Ingrese el ID de la persona a editar: ");
                int id = int.Parse(Console.ReadLine());
                Persona persona = personas.FirstOrDefault(p => p._Id == id);
                if (persona != null)
                {
                    Console.Write("Ingrese el nuevo nombre: ");
                    persona._Nombre = Console.ReadLine();
                    Console.Write("Ingrese la nueva edad: ");
                    persona._Edad = int.Parse(Console.ReadLine());
                    Console.Write("Ingrese el nuevo genero: ");
                    persona._Genero = Console.ReadLine();
                    Console.Write("Ingrese el nuevo telefono: ");
                    persona._Telefono = (Console.ReadLine());
                }
                else
                {
                    Console.WriteLine("Persona no encontrada.");
                }


            }
            public void MostrarPersonas()
            {
                foreach (var persona in personas)
                {
                    Console.WriteLine($"ID: {persona._Id}, Nombre: {persona._Nombre}, Edad: {persona._Edad}, Genero: {persona._Genero}, Telefono: {persona._Telefono}");
                }
            }

            public void CalcularEdadEnDias()
            {
                Console.Write("Ingrese el ID de la persona para calcular su edad en días: ");
                int id = int.Parse(Console.ReadLine());
                Persona persona = personas.FirstOrDefault(p => p._Id == id);
                if (persona != null)
                {
                    int edadEnDias = persona._Edad * 365;
                    Console.WriteLine($"La edad de {persona._Nombre} en días es: {edadEnDias} días.");
                }
                else
                {
                    Console.WriteLine("Persona no encontrada.");
                   
                }
            }
        }
    }
}
