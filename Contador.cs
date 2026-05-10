using System;

namespace SistemaEmpleados
{
    public class Contador : Empleado
    {
        // Propiedades adicionales
        public int HorasExtras { get; set; }
        public double PagoPorHoraExtra { get; set; }

        // Constructor
        public Contador(string nombre, int id, double salarioBase,
                         int horasExtras, double pagoPorHoraExtra)
            : base(nombre, id, salarioBase)
        {
            HorasExtras = horasExtras;
            PagoPorHoraExtra = pagoPorHoraExtra;
        }

        // Implementación de métodos abstractos
        public override double CalcularSalarioAnual()
        {
            return (SalarioBase * 12) + (HorasExtras * PagoPorHoraExtra);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("===== CONTADOR =====");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Salario Base: {SalarioBase}");
            Console.WriteLine($"Horas Extras: {HorasExtras}");
            Console.WriteLine($"Pago por Hora Extra: {PagoPorHoraExtra}");
            Console.WriteLine($"Salario Anual: {CalcularSalarioAnual()}");
            Console.WriteLine();
        }
    }
}