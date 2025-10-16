using System;
class Disparo : Sprite
{
    public bool Activo { get; private set; }
    private bool esDisparoEnemigo;

    public Disparo()
    {
        this.imagen = "|";
    }

    public void Lanzar(int x, int y, bool activo = true, bool esDisparoEnemigo = false)
    {
        MoverA(x, y);
        Activo = activo;
        this.esDisparoEnemigo = esDisparoEnemigo;
    }

    public void Mover()
    {
        if (Activo)
        {
            if (esDisparoEnemigo)
            {
                MoverA(x, y + 1);
                if (y >= Console.WindowHeight) Desactivar();
            }
            else
            {
                MoverA(x, y - 1);
                if (y < 0) Desactivar();
            }
        }
    }

    public void Desactivar()
    {
        Activo = false;
        Borrar();
    }

    public override void Dibujar()
    {
        if (Activo)
        {
            base.Dibujar();
        }
        else
        {
            Borrar();
        }
    }

    public bool ColisionaCon(Sprite otro)
    {
        if (Activo && base.ColisionaCon(otro))
        {
            Desactivar();
            return true;
        }
        return false;
    }
}