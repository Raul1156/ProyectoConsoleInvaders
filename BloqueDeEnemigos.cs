using System;
class BloqueDeEnemigos
{
    private Enemigo[] enemigos;
    private bool moverDerecha = true;

    public Enemigo[] Enemigos
    {
        get { return enemigos; }
    }

    public BloqueDeEnemigos()
    {
        enemigos = new Enemigo[30];
        for (int i = 0; i < enemigos.Length; i++)
        {
            int fila = i / 10;
            int columna = i % 10;
            if (fila == 0)
            {
                enemigos[i] = new Enemigo1();
            }
            else if (fila == 1)
            {
                enemigos[i] = new Enemigo2();
            }
            else
            {
                enemigos[i] = new Enemigo3();
            }
            enemigos[i].MoverA(6 + columna * 5, 3 + fila * 2);
        }
    }

    public void Dibujar()
    {
        for (int i = 0; i < enemigos.Length; i++)
        {
            enemigos[i].Dibujar();          
        }
    }

    public void Mover()
    {
        int enemigoDerecha = -1;
        int enemigoIzquierda = -1;

        for (int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i].Activo)
            {
                if (enemigoIzquierda == -1 || enemigos[i].X < enemigos[enemigoIzquierda].X)
                {
                    enemigoIzquierda = i;
                }
                if (enemigoDerecha == -1 || enemigos[i].X > enemigos[enemigoDerecha].X)
                {
                    enemigoDerecha = i;
                }
            }
        }

        if (enemigoDerecha == -1 || enemigoIzquierda == -1)
        {
            return; 
        }

        if (moverDerecha)
        {
            if (enemigos[enemigoDerecha].X < Console.WindowWidth - 1)
            {
                for (int i = 0; i < enemigos.Length; i++)
                {
                    if (enemigos[i].Activo)
                    {
                        enemigos[i].MoverA(enemigos[i].X + 1, enemigos[i].Y);
                    }
                }
            }
            else
            {
                moverDerecha = false;
                for (int i = 0; i < enemigos.Length; i++)
                {
                    if (enemigos[i].Activo)
                    {
                        enemigos[i].MoverA(enemigos[i].X, enemigos[i].Y + 1);
                    }
                }
            }
        }
        else
        {
            if (enemigos[enemigoIzquierda].X > 0)
            {
                for (int i = 0; i < enemigos.Length; i++)
                {
                    if (enemigos[i].Activo)
                    {
                        enemigos[i].MoverA(enemigos[i].X - 1, enemigos[i].Y);
                    }
                }
            }
            else
            {
                moverDerecha = true;
                for (int i = 0; i < enemigos.Length; i++)
                {
                    if (enemigos[i].Activo)
                    {
                        enemigos[i].MoverA(enemigos[i].X, enemigos[i].Y + 1);
                    }
                }
            }
        }
    }
}
