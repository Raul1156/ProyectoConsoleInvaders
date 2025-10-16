using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Juego
{
    public void Lanzar()
    {
        bool salir = false;

        while (!salir)
        {
            Bienvenida bienvenida = new Bienvenida();
            bienvenida.Lanzar();

            salir = bienvenida.GetSalir();

            if (!salir)
            {
                Partida partida = new Partida();
                partida.Lanzar();
                salir = true; 
            }
        }

        Console.WriteLine("Saliendo del juego");
    }
}
