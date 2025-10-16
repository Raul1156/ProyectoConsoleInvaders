class Ovni : Enemigo
{
    private static Random random = new Random();

    public Ovni(int x, int y) : base(x, y)
    {
        this.imagen = "<OOO>";
    }

    public Ovni() : this(0, 1) { }

    public override void Dibujar()
    {
        if (activo)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            base.Dibujar();
            Console.ResetColor();
        }
    }

    public void Mover()
    {
        if (!activo && random.Next(100) < 3)
        {
            activo = true;
            x = 0;
        }

        if (activo)
        {
            if (x < Console.WindowWidth - imagen.Length)
            {
                MoverA(x + 1, y);
            }
            else
            {
                activo = false;
            }
        }
    }
}