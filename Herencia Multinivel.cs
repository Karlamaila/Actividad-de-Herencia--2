// Herencia Multinivel
// Karla Baez 25-0661

using System;
class Vehiculo
{
    public void Encender()
    {
        Console.WriteLine("El vehículo se encendió");
    }
}

class Carro : Vehiculo
{
    public void Conducir()
    {
        Console.WriteLine("El carro está en movimiento");
    }
}

class CarroElectrico : Carro
{
    public void CargarBateria()
    {
        Console.WriteLine("El carro eléctrico está cargando batería");
    }
}

class Program
{
    static void Main()
    {
        CarroElectrico tesla = new CarroElectrico();

        tesla.Encender();
        tesla.Conducir();
        tesla.CargarBateria();
    }
}