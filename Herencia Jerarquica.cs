// Herencia Jearquica
// Karla Baez 25-0661

using System;
class Animal    
{
    public void Respirar()
    {
        Console.WriteLine("El animal está respirando");
    }
}
class Perro : Animal
{
    public void Ladrar()
    {
        Console.WriteLine("El perro está ladrando");
    }
}
class Gato : Animal
{
    public void Maullar()
    {
        Console.WriteLine("El gato esta haciendo miau");
    }
}
class Program
{
    static void Main()
    {
        Perro miPerro = new Perro();
        Gato miGato = new Gato();

        miPerro.Respirar();
        miPerro.Ladrar();
        miGato.Respirar();
        miGato.Maullar();
    }
}


