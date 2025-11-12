using System;

// Aqui se aplica herencia, la clase ContenidoVsiual hereda de Contenido
public class ContenidoVisual : Contenido
{
    private char Resolucion;

    public char ResolucionPublico
    {
        get { return Resolucion; }
        set
        {
           
        }
    }


    public ContenidoVisual(string Titulo, int DuracionMIN, char resolucion, double compresion ) : base(Titulo, DuracionMIN)
    {
        Resolucion = resolucion;
        Compresion = compresion;
    }

    private double Compresion;
    public double CompresionPublico
    {
        get { return CompresionPublico; }
        set {
            if (Resolucion = "4K")
            {
                Compresion = 0.6;
            }else { Compresion = 0.9; }
        }
    }
    public override string ToString()
    {
        return base.ToString() + $", Resolucion: {Resolucion}, Compresion {Compresion}";
    }

    public override string Describir()
    {
        throw new NotImplementedException();
    }
}
