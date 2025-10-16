using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Bienvenida
{
    bool salir = false;

    public void Lanzar()
    {
        Console.WriteLine("Bienvenido a Console Invaders.");
        Console.WriteLine("Intro para jugar o ESC para salir");

        ConsoleKeyInfo tecla = Console.ReadKey();

        if (tecla.Key == ConsoleKey.Escape)
        {
            salir = true;
        }
    }

    public bool GetSalir()
    {
        return salir;
    }
}
