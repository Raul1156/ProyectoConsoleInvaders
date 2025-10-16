using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Enemigo2 : Enemigo
{
    public Enemigo2(int x, int y) : base(x, y)
    {
        this.imagen = "X::X";
    }

    public Enemigo2() : this(8, 2) { }

    public override void Dibujar()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        base.Dibujar();
        Console.ResetColor();
    }
}
