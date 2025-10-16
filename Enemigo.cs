class Enemigo : Sprite
{
    protected bool activo = true;

    public bool Activo
    {
        get { return activo; }
    }

    public Enemigo(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public override void Dibujar()
    {
        if (activo)
        {
            base.Dibujar();
        }
    }

    public void Desactivar()
    {
        activo = false;
        Borrar();
    }

    public bool PuedeDisparar()
    {
        return activo;
    }

    public void Desaparecer()
    {
        activo = false;
        Borrar();
        x = -1; 
        y = -1; 
    }
}
