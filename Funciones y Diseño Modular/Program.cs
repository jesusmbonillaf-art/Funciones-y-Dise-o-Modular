using System;

class MonitoreoIndustrial
{
    // 1. Alcance Global (a nivel de clase)
    static double LimiteAlertaGlobal = 85.0;

    // 2. Función sin retorno (void)
    static void MostrarEncabezado()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    SISTEMA DE MONITOREO INDUSTRIAL     ");
        Console.WriteLine("========================================");
    }

    // 3. Función con retorno
    static bool ValidarTemperatura(double tempActual)
    {
        // Uso de variable local y global
        if (tempActual > LimiteAlertaGlobal)
        {
            return true; // Hay alerta
        }
        return false; // Todo normal
    }

    static void Main()
    {
        MostrarEncabezado();
        Console.Write("Ingrese la temperatura del motor (°C): ");
        double lecturaSensor = double.Parse(Console.ReadLine());

        if (ValidarTemperatura(lecturaSensor))
        {
            Console.WriteLine("¡PELIGRO! Temperatura excede el límite operativo.");
        }
        else
        {
            Console.WriteLine("Estado del motor: Operativo y estable.");
        }
    }
}