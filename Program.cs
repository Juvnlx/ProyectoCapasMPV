using System;
using System.Data;
using ProyectoCapasMPV.logica;
using ProyectoCapasMPV.modelo;

namespace ProyectoCapasMPV
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" INICIO ");

            ClienteBLL bll = new ClienteBLL();

            Console.WriteLine("Ingrese nombre:");
            string nombre = Console.ReadLine() ?? "";

            Console.WriteLine("Ingrese correo:");
            string correo = Console.ReadLine() ?? "";

            Cliente c = new Cliente()
            {
                Nombre = nombre,
                Correo = correo
            };

            bll.Guardar(c);

            Console.WriteLine("\n Guardado correctamente\n");

            DataTable datos = bll.Obtener();

            Console.WriteLine(" LISTA DE CLIENTES:");

            foreach (DataRow row in datos.Rows)
            {
                Console.WriteLine($"{row["id"]} - {row["nombre"]} - {row["correo"]}");
            }
        }
    }
}