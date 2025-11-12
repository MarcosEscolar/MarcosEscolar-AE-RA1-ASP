using System;

// Aqui se aplica herencia, la clase ContenidoAuditivohereda de Contenido
public class ContenidoAuditivo : Contenido
{ 
    public static int Bitrate;
    protected const int Tasa_Compresion = 1.0 - (Bitrate / 500);

    public ContenidoAuditivo(string titulo, int duracionMIN, int bitrate) : base(titulo, duracionMIN)
    {
        Bitrate = bitrate;
    }

    public override string ToString()
    {
        return base.ToString() + $", Bitrate: {Bitrate} €";
    }

    public override string Describir()
    {
        throw new NotImplementedException();
    }
}

