namespace CasaEditrice.Library;

public class Ordine
{
    public DateTime Data { get; set; }
    public List<Rivista> RivisteAcquistate { get; set; } = new List<Rivista>();
}