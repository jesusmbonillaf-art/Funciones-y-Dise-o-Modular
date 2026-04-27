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
        Console.WriteLine("\n--- Modo Calibración ---");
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
                double ajusteTecnico = 2.5;
        // Usamos 'ref' para indicar que lecturaSensor cambiará
        CalibrarSensor(ref lecturaSensor, ajusteTecnico); 
        Console.WriteLine($"Temperatura tras calibración de +{ajusteTecnico}°C: {lecturaSensor}°C");
    }
    // Añadir al bloque de métodos:

    // Paso por referencia (modifica la variable original en memoria)
    static void CalibrarSensor(ref double temperatura, double ajuste)
    {
        temperatura += ajuste;
    }
}
