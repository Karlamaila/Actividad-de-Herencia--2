// Herencia multiple
// Karla Baez 25-0661

using System;
interface ICaminar
{
    void Caminar();
}

interface INadar
{
    void Nadar();
}

class Persona : ICaminar, INadar
{
    public void Caminar()
    {
        Console.WriteLine("La persona está caminando");
    }

    public void Nadar()
    {
        Console.WriteLine("La persona está nadando");
    }
}

class Program
{
    static void Main()
    {
        Persona p = new Persona();

        p.Caminar();
        p.Nadar();
    }
}