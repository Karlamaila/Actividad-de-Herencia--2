// Herencia Hibrida
// Karla Baez 25-0661

using System;
class Dispositivo
{
    public void Encender()
    {
        Console.WriteLine("El dispositivo se encendió");
    }
}

class Computadora : Dispositivo
{
    public void ProcesarDatos()
    {
        Console.WriteLine("La computadora está procesando datos");
    }
}

class Laptop : Computadora
{
    public void UsarBateria()
    {
        Console.WriteLine("La laptop está usando batería");
    }
}

class Tablet : Dispositivo
{
    public void TocarPantalla()
    {
        Console.WriteLine("La tablet está usando pantalla de esa que se tocan");
    }
}

class Program
{
    static void Main()
    {
        Laptop l = new Laptop();
        Tablet t = new Tablet();

        l.Encender();
        l.ProcesarDatos();
        l.UsarBateria();

        t.Encender();
        t.TocarPantalla();
    }
}
