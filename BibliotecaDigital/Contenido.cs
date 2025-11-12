using System;


public abstract class Contenido
{
    public String Titulo;
    public int DuracionMIN;

    public double ObtenerTasaCompresion{
        get { return ObtenerTasaCompresion; }

    }

    //metodo abstracto que se desarrolla mas adelante
    public abstract String Describir();

    public String Reproducir
    {
        get => Reproducir;
    }

    // Constructor 
    public Contenido(String titulo, int duracionMIN)
    {
        Titulo = titulo;
        DuracionMIN = duracionMIN;
    }

    public override string ToString()
    {
        return $"Titulo: {Titulo}, Duracion en minutos: {DuracionMIN}"; 
}
}

