class TorreDefensiva : Sprite
{
    private int impactos;

    public TorreDefensiva(int x, int y)
    {
        this.x = x;
        this.y = y;
        this.imagen = "#####";
        this.impactos = 0;
    }

    public TorreDefensiva() : this(40, 18) { }

    public override void Dibujar()
    {
        if (impactos < 3)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            base.Dibujar();
            Console.ResetColor();
        }
    }

    public void Impactar()
    {
        impactos++;
        if (impactos >= 3)
        {
            Borrar();
        }
    }
}