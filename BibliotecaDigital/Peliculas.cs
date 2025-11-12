using System;

// Aqui se aplica herencia, la clase Peliculas hereda de ContenidoVisual
public class Peliculas: ContenidoVisual
{
    public String Director;

    public Peliculas(string Titulo, int DuracionMIN, char resolucion, double compresion, string director) : base(Titulo, DuracionMIN, resolucion, compresion)
    {
        Director= director;
    }

    public string Director1
    {
        set
        {
            if (value.Length < 5)
            {
                Director = "Desconocido";

            }
        }
    }

    //Aqui hay Polimorfismo, ya que es un metodo abstracto de la clase padre
    public override string Describir()
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        return base.ToString() + $", Director: {Director} €";
    }
}
