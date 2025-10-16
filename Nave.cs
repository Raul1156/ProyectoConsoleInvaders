class Nave : Sprite
{
    public bool Activo { get; private set; } 

    public Nave()
    {
        this.imagen = "_/\\_";
        Activo = true;
    }

    public void MoverIzquierda()
    {
        MoverA(x - 1, y);
    }

    public void MoverDerecha()
    {
        MoverA(x + 1, y);
    }

    public override void Dibujar()
    {
        if (Activo)
        {
            base.Dibujar();
        }
    }

    public void Desactivar()
    {
        Activo = false;
        Borrar();
    }
}