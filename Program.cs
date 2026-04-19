namespace gestion_de_estados
{
    using System;
    using System.Collections.Generic;

    namespace SistemaGestionSolicitudes
    {
        enum EstadoSolicitud
        {
            Pendiente,
            EnProceso,
            Completada,
            Cancelada
        }

        class Solicitud
        {
            public int Id { get; set; }
            public string NombreCliente { get; set; }
            public string Descripcion { get; set; }
            public EstadoSolicitud Estado { get; set; }

            public Solicitud(int id, string nombre, string descripcion)
            {
                Id = id;
                NombreCliente = nombre;
                Descripcion = descripcion;
                Estado = EstadoSolicitud.Pendiente;
            }

            public void MostrarInfo()
            {
                Console.WriteLine("-----------------------------");
                Console.WriteLine("ID: " + Id);
                Console.WriteLine("Cliente: " + NombreCliente);
                Console.WriteLine("Descripcion: " + Descripcion);
                Console.WriteLine("Estado: " + Estado);
                Console.WriteLine("-----------------------------");
            }
        }

        class Program
        {
            static List<Solicitud> solicitudes = new List<Solicitud>();
            static int nextId = 1;

            static void Main(string[] args)
            {
                int opcion;

                do
                {
                    Console.WriteLine("\n--- MENU PRINCIPAL ---");
                    Console.WriteLine("1. Registrar solicitud");
                    Console.WriteLine("2. Ver todas las solicitudes");
                    Console.WriteLine("3. Cambiar estado");
                    Console.WriteLine("4. Buscar por ID");
                    Console.WriteLine("5. Salir");
                    Console.Write("Opcion: ");

                    opcion = int.Parse(Console.ReadLine());

                    if (opcion == 1)
                    {
                        RegistrarSolicitud();
                    }
                    else if (opcion == 2)
                    {
                        VerSolicitudes();
                    }
                    else if (opcion == 3)
                    {
                        CambiarEstado();
                    }
                    else if (opcion == 4)
                    {
                        BuscarPorId();
                    }
                    else if (opcion == 5)
                    {
                        Console.WriteLine("Saliendo...");
                    }
                    else
                    {
                        Console.WriteLine("Opcion no valida, intente de nuevo");
                    }

                } while (opcion != 5);
            }

            static void RegistrarSolicitud()
            {
                Console.WriteLine("\n-- Registrar nueva solicitud --");

                Console.Write("Nombre del cliente: ");
                string nombre = Console.ReadLine();

                Console.Write("Descripcion: ");
                string desc = Console.ReadLine();

                Solicitud s = new Solicitud(nextId, nombre, desc);
                solicitudes.Add(s);
                nextId++;

                Console.WriteLine("Solicitud registrada! ID asignado: " + s.Id);
            }

            static void VerSolicitudes()
            {
                Console.WriteLine("\n-- Lista de solicitudes --");

                if (solicitudes.Count == 0)
                {
                    Console.WriteLine("No hay solicitudes registradas");
                    return;
                }

                for (int i = 0; i < solicitudes.Count; i++)
                {
                    solicitudes[i].MostrarInfo();
                }
            }

            static void CambiarEstado()
            {
                Console.WriteLine("\n-- Cambiar estado --");
                Console.Write("Ingrese el ID de la solicitud: ");
                int id = int.Parse(Console.ReadLine());

                Solicitud encontrada = null;

                for (int i = 0; i < solicitudes.Count; i++)
                {
                    if (solicitudes[i].Id == id)
                    {
                        encontrada = solicitudes[i];
                    }
                }

                if (encontrada == null)
                {
                    Console.WriteLine("No se encontro ninguna solicitud con ese ID");
                    return;
                }

                Console.WriteLine("Solicitud encontrada:");
                encontrada.MostrarInfo();

                Console.WriteLine("Seleccione nuevo estado:");
                Console.WriteLine("1. Pendiente");
                Console.WriteLine("2. EnProceso");
                Console.WriteLine("3. Completada");
                Console.WriteLine("4. Cancelada");
                Console.Write("Opcion: ");

                int op = int.Parse(Console.ReadLine());

                if (op == 1)
                {
                    encontrada.Estado = EstadoSolicitud.Pendiente;
                }
                else if (op == 2)
                {
                    encontrada.Estado = EstadoSolicitud.EnProceso;
                }
                else if (op == 3)
                {
                    encontrada.Estado = EstadoSolicitud.Completada;
                }
                else if (op == 4)
                {
                    encontrada.Estado = EstadoSolicitud.Cancelada;
                }
                else
                {
                    Console.WriteLine("Opcion invalida");
                    return;
                }

                Console.WriteLine("Estado actualizado a: " + encontrada.Estado);
            }

            static void BuscarPorId()
            {
                Console.WriteLine("\n-- Buscar solicitud --");
                Console.Write("Ingrese el ID: ");
                int id = int.Parse(Console.ReadLine());

                Solicitud encontrada = null;

                for (int i = 0; i < solicitudes.Count; i++)
                {
                    if (solicitudes[i].Id == id)
                    {
                        encontrada = solicitudes[i];
                    }
                }

                if (encontrada == null)
                {
                    Console.WriteLine("No se encontro ninguna solicitud con ese ID");
                }
                else
                {
                    encontrada.MostrarInfo();
                }
            }
        }
    }
}
