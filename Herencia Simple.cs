// Herencia Simple
// Karla Baez 25-0661

using System;
class Edificio
{
    public int NumeroDePisos { get; set; }
    public string Material { get; set; }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Número de pisos: {NumeroDePisos}");
        Console.WriteLine($"Material: {Material}");
    }
}
class Casa : Edificio
{
    public int NumeroDeHabitaciones { get; set; }

    public void MostrarInformacionCasa()
    {
        MostrarInformacion();
        Console.WriteLine($"Número de habitaciones: {NumeroDeHabitaciones}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Casa miCasa = new Casa();
        miCasa.NumeroDePisos = 2;
        miCasa.Material = "Blog de cemento";
        miCasa.NumeroDeHabitaciones = 4;

        miCasa.MostrarInformacionCasa();
    }
}

