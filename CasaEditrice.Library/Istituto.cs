namespace CasaEditrice.Library;

public class Istituto
{
    public string Nome { get; set; }
    public string Contatto { get; set; }
    public string Luogo { get; set; }
    public List<PuntoVendita> PuntiVendita { get; set; } = new List<PuntoVendita>();
    public List<Ordine> Ordini { get; set; } = new List<Ordine>();
}