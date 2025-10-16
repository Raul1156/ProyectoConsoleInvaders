using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Enemigo1 : Enemigo
{
    public Enemigo1(int x, int y) : base(x, y)
    {
        this.imagen = ";/\\;";
    }

    public Enemigo1() : this(8, 2) { }

    public override void Dibujar()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        base.Dibujar();
        Console.ResetColor();
    }
}

