using System;

// Aqui se aplica herencia, la clase Canciones hereda de ContenidoAuditivo
public class Canciones: ContenidoAuditivo
{
    public Boolean Licencias;
    internal int bitrate;

    public Canciones(string titulo, int duracionMIN, int bitrate, Boolean licencias) : base(titulo, duracionMIN, bitrate)
    {
        Licencias = licencias;
    }
    public override string Describir()
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        return base.ToString() + $", Licencias: {Licencias} €";
    }
}
