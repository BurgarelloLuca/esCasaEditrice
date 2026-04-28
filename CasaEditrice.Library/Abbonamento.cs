namespace CasaEditrice.Library;

public class Abbonamento
{
    public DateTime Inizio { get; set; }
    public DateTime Scadenza { get; set; }
    public int DurataNAnni { get; set; }
    public Abbonato Abbonato { get; set; } = new Abbonato();
}