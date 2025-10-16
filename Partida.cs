class Partida
{
    private bool continuar = true;
    private int puntuacion = 0;
    private int vidas = 3;
    private Random random = new Random();

    public void Lanzar()
    {
        Nave nave = new Nave();
        BloqueDeEnemigos bloqueDeEnemigos = new BloqueDeEnemigos();
        Disparo disparoNave = new Disparo();
        Disparo disparoEnemigo = new Disparo();
        Ovni ovni = new Ovni();
        TorreDefensiva[] torres = new TorreDefensiva[4];

        nave.MoverA(40, 20);

        for (int i = 0; i < torres.Length; i++)
        {
            torres[i] = new TorreDefensiva(20 + i * 20, 18);
        }

        while (continuar)
        {
            ComprobarTeclas(nave, disparoNave);
            MoverElementos(bloqueDeEnemigos, disparoNave, disparoEnemigo, ovni);
            ComprobarColisiones(nave, bloqueDeEnemigos, disparoNave, disparoEnemigo, ovni, torres);
            DibujarElementos(nave, bloqueDeEnemigos, disparoNave, disparoEnemigo, ovni, torres);
            Thread.Sleep(50);  
        }

        Console.WriteLine("Puntuacion final: {0}", puntuacion);
    }

    private void ComprobarTeclas(Nave nave, Disparo disparoNave)
    {
        while (Console.KeyAvailable)
        {
            ConsoleKeyInfo tecla = Console.ReadKey(true);
            if (tecla.Key == ConsoleKey.LeftArrow)
            {
                nave.MoverIzquierda();
            }
            if (tecla.Key == ConsoleKey.RightArrow)
            {
                nave.MoverDerecha();
            }
            if (tecla.Key == ConsoleKey.Spacebar && !disparoNave.Activo)
            {
                disparoNave.Lanzar(nave.X, nave.Y - 1);
            }
            if (tecla.Key == ConsoleKey.Escape)
            {
                continuar = false;
            }
        }
    }

    private void MoverElementos(BloqueDeEnemigos bloqueDeEnemigos, Disparo disparoNave, Disparo disparoEnemigo, Ovni ovni)
    {
        bloqueDeEnemigos.Mover();
        disparoNave.Mover();
        disparoEnemigo.Mover();
        ovni.Mover();

        if (!disparoEnemigo.Activo)
        {
            Enemigo enemigoDispara = EnemigoAleatorio(bloqueDeEnemigos);
            if (enemigoDispara != null)
            {
                disparoEnemigo.Lanzar(enemigoDispara.X, enemigoDispara.Y + 1, true, true);
            }
        }
    }

    private void ComprobarColisiones(Nave nave, BloqueDeEnemigos bloqueDeEnemigos, Disparo disparoNave, Disparo disparoEnemigo, Ovni ovni, TorreDefensiva[] torres)
    {
        if (disparoNave.ColisionaCon(ovni))
        {
            disparoNave.Desactivar();
            ovni.Desactivar();
            puntuacion += 50;
        }

        for (int i = 0; i < bloqueDeEnemigos.Enemigos.Length; i++)
        {
            if (disparoNave.ColisionaCon(bloqueDeEnemigos.Enemigos[i]))
            {
                bloqueDeEnemigos.Enemigos[i].Desaparecer();
                puntuacion += 10;
            }
        }

        if (disparoEnemigo.ColisionaCon(nave))
        {
            disparoEnemigo.Desactivar();
            vidas--;
            if (vidas == 0)
            {
                nave.Desactivar();
                continuar = false;
            }
        }

        for (int i = 0; i < bloqueDeEnemigos.Enemigos.Length; i++)
        {
            if (bloqueDeEnemigos.Enemigos[i].Activo && bloqueDeEnemigos.Enemigos[i].ColisionaCon(nave))
            {
                vidas--;
                if (vidas == 0)
                {
                    continuar = false;
                    break;
                }
            }
        }

      
        for (int i = 0; i < torres.Length; i++)
        {
            if (disparoNave.ColisionaCon(torres[i]) || disparoEnemigo.ColisionaCon(torres[i]))
            {
                torres[i].Impactar();
            }
        }

       
        bool todosEliminados = true;
        for (int i = 0; i < bloqueDeEnemigos.Enemigos.Length; i++)
        {
            if (bloqueDeEnemigos.Enemigos[i].Activo)
            {
                todosEliminados = false;
                break;
            }
        }

        if (todosEliminados)
        {
            continuar = false;
        }
    }

    private void DibujarElementos(Nave nave, BloqueDeEnemigos bloqueDeEnemigos, Disparo disparoNave, Disparo disparoEnemigo, Ovni ovni, TorreDefensiva[] torres)
    {
        
        Console.SetCursorPosition(0, 0);
        Console.Write(new string(' ', Console.WindowWidth));
        Console.SetCursorPosition(0, 1);
        Console.Write(new string(' ', Console.WindowWidth));

        bloqueDeEnemigos.Dibujar();
        nave.Dibujar();
        disparoNave.Dibujar();
        disparoEnemigo.Dibujar();
        ovni.Dibujar();
        for (int i = 0; i < torres.Length; i++)
        {
            torres[i].Dibujar();
        }

        
        Console.SetCursorPosition(0, 0);
        Console.WriteLine("Puntuación: {0}", puntuacion);
        Console.WriteLine("Vidas: {0}", vidas);
    }

    private Enemigo EnemigoAleatorio(BloqueDeEnemigos bloqueDeEnemigos)
    {
        Enemigo[] enemigosActivos = new Enemigo[bloqueDeEnemigos.Enemigos.Length];
        int contador = 0;
        for (int i = 0; i < bloqueDeEnemigos.Enemigos.Length; i++)
        {
            if (bloqueDeEnemigos.Enemigos[i].Activo)
            {
                enemigosActivos[contador] = bloqueDeEnemigos.Enemigos[i];
                contador++;
            }
        }

        if (contador > 0)
        {
            int numAleatorio = random.Next(contador);
            return enemigosActivos[numAleatorio];
        }

        return null;
    }
}