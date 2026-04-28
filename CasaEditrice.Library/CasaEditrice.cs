using System.Runtime.CompilerServices;

namespace CasaEditrice.Library
{
    public class CasaEditrice
    {
        public List<Rivista> Riviste { get; set; } = new List<Rivista>();
        public List<Abbonato> Abbonati { get; set; } = new List<Abbonato>();
        public List<Istituto> Istituti { get; set; } = new List<Istituto>();

        public List<Abbonamento> AbbonamentiScaduti(int mese, int anno)
        {
            List<Abbonamento> abbonamentiScaduti = new List<Abbonamento>();
            foreach (var abbonato in Abbonati)
            {
                foreach (var abbonamento in abbonato.Abbonamenti)
                {
                    if (abbonamento.Scadenza.Month == mese && abbonamento.Scadenza.Year == anno)
                    {
                        abbonamentiScaduti.Add(abbonamento);
                    }
                }
            }

            return abbonamentiScaduti;
        }

        public List<Abbonamento> AbbonamentiScadutiNonRinnovati(int mese, int anno)
        {
            List<Abbonamento> abbonamentiScaduti = new List<Abbonamento>();
            abbonamentiScaduti = AbbonamentiScaduti(mese, anno);
            List<Abbonamento> abbonamentiScadutiNonRinnovati = new List<Abbonamento>();
            foreach (var abbonamento in abbonamentiScaduti)
            {
                if (!abbonamento.Abbonato.VerificaRinnovo(abbonamento))
                {
                    abbonamentiScadutiNonRinnovati.Add(abbonamento);
                }
            }

            return abbonamentiScadutiNonRinnovati;
        }

        public float TotaleImportoIstitutoInAnno(Istituto istituto, int anno)
        {
            float totale = 0;
            foreach (var ordine in istituto.Ordini)
            {
                if (ordine.Data.Year == anno)
                {
                    foreach (var rivista in ordine.RivisteAcquistate)
                    {
                        totale += rivista.Prezzo;
                    }
                }
            }

            return totale;
        }

        public Rivista RivistaPiuCostosa()
        {
            Rivista rivistaPiuCostosa = Riviste[0];
            foreach (var rivista in Riviste)
            {
                if (rivista.Prezzo > rivistaPiuCostosa.Prezzo)
                {
                    rivistaPiuCostosa = rivista;
                }
            }

            return rivistaPiuCostosa;
        }

        public List<Rivista> RivistePerAmbito(string ambito, int anno)
        {
            List<Rivista> rivistePerAmbito = new List<Rivista>();
            foreach (var rivista in Riviste)
            {
                if(rivista.Ambito == ambito && rivista.Pubblicazione.Year == anno)
                {
                    rivistePerAmbito.Add(rivista);
                }
            }
            return rivistePerAmbito;
        }
    }
}
