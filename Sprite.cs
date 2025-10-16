class Sprite
{
    protected int x;
    protected int y;
    protected int xAnterior;
    protected int yAnterior;
    protected string imagen;

    public int X { get { return x; } }
    public int Y { get { return y; } }
    public string Imagen { get; set; }

    public void MoverA(int nuevax, int nuevay)
    {
        xAnterior = x;
        yAnterior = y;
        x = nuevax;
        y = nuevay;
    }

    public virtual void Dibujar()
    {
        Borrar();
        Console.SetCursorPosition(x, y);
        Console.Write(imagen);
    }

    public void Borrar()
    {
        Console.SetCursorPosition(xAnterior, yAnterior);
        Console.Write(new string(' ', imagen.Length));
    }

    public bool ColisionaCon(Sprite otro)
    {
        int ancho = imagen.Length;
        int alto = 1;

        int otroAncho = otro.imagen.Length;
        int otroAlto = 1;

        bool colisionX = false;
        bool colisionY = false;

        if (x < otro.x + otroAncho)
        {
            if (x + ancho > otro.x)
            {
                colisionX = true;
            }
        }

        if (y < otro.y + otroAlto)
        {
            if (y + alto > otro.y)
            {
                colisionY = true;
            }
        }

        if (colisionX)
        {
            if (colisionY)
            {
                return true;
            }
        }

        return false;
    }

}