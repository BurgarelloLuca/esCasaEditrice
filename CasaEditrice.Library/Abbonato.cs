namespace CasaEditrice.Library;

public class Abbonato
{
    public string Email { get; set; }
    public string Nome { get; set; }    
    public string Cognome { get; set; }
    public string NTelefono { get; set; }
    public char Genere { get; set; }
    public string Residenza { get; set; }
    public List<Abbonamento> Abbonamenti { get; set; } = new List<Abbonamento>();
    public bool VerificaRinnovo(Abbonamento abbonamento)
    {
        DateTime scadenza = abbonamento.Scadenza;
        foreach (var a in this.Abbonamenti)
        {
            if (a.Scadenza > scadenza)
            {
                return true; 
            }
        }
        return false;
    }
}