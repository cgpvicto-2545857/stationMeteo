namespace StationMeteo.Metier
{
    public class capteurMeteo
    {
        private string _nom;
        private double _temperature;
        private double _humidite;

        /// <summary>
        /// constructeur avec nom
        /// </summary>
        /// <param name="nom"></param>
        public capteurMeteo(string nom)
        {
            Nom = nom;
        }

        /// <summary>
        /// Constructeur avec nom temperature et humidite
        /// </summary>
        /// <param name="nom"></param>
        /// <param name="temperature"></param>
        /// <param name="humidite"></param>
        public capteurMeteo(string nom, double temperature, double humidite)
        {
            Nom = nom;
            Temperature = temperature;
            Humidite = humidite;
        }
        /// <summary>
        /// get et set nom 
        /// lance un argument si nom est null
        /// lance un argument si nom contient des chiffres
        /// </summary>
        public string Nom
        {
            get => _nom;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException("Le nom est null ou vide");
                if (ContientDesChiffres(value)) throw new ArgumentException("Le nom contient un ou plusieurs chiffres");


                _nom = value;
            }
        }
        /// <summary>
        /// get et set Temperature
        /// si la valeur est plus basse que -60 value = -60
        /// si la valeur est plus haute que 60 value = 60
        /// </summary>
        public double Temperature
        {
            get => _temperature;
            set
            {
                if (value < -60) value = -60;
                if (value > 60) value = 60;
                _temperature = value;
            }
        }
        /// <summary>
        /// get et set Humidite
        /// si value est plus basse que 0 lance un ArgumentOutOfRange
        /// si value est plus haute que 100 lance un ArgumentOUtOfRange
        /// </summary>
        public double Humidite
        {
            get => _humidite;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("Ne peut pas depasser 0");
                if (value > 100) throw new ArgumentOutOfRangeException("Ne peut pas depasser 100");
                _humidite = value;
            }
        }

        /// <summary>
        /// retourne true si le string passer en parametre contient un ou plusieurs chiffres
        /// sinon retourne false
        /// </summary>
        /// <param name="texte"></param>
        /// <returns></returns>
        private bool ContientDesChiffres(string texte)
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
