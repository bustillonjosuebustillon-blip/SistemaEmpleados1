using System;

namespace SistemaEmpleados
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear objetos y precargar datos

            Gerente gerente1 = new Gerente(
                "Carlos Mendoza",
                101,
                25000,
                50000
            );

            Desarrollador desarrollador1 = new Desarrollador(
                "Ana López",
                102,
                18000,
                "C#"
            );

            Contador contador1 = new Contador(
                "Luis Martínez",
                103,
                15000,
                40,
                200
            );

            // Mostrar información

            gerente1.MostrarInformacion();

            desarrollador1.MostrarInformacion();

            contador1.MostrarInformacion();

            Console.ReadKey();
        }
    }
}