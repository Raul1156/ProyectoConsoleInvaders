using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Enemigo3 : Enemigo
{
    public Enemigo3(int x, int y) : base(x, y)
    {
        this.imagen = "O()O";
    }

    public Enemigo3() : this(8, 2) { }

    public override void Dibujar()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        base.Dibujar();
        Console.ResetColor();
    }
}
