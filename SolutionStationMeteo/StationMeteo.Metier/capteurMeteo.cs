namespace StationMeteo.Metier
{
    public class capteurMeteo
    {
        //private string _nom;
        //private double _temperature;
        //private double _humidite;

        public bool ContientDesChiffres(string texte)
        {
            bool allo = false;

            foreach (char charact in texte)
            {
                if (char.IsDigit(charact) == true)
                {
                    allo = true;
                }
            }

            return allo;
        }
    }
}
