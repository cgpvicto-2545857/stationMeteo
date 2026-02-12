using StationMeteo.Metier;
using System.Linq.Expressions;

namespace StationMeteo.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///
            //try
            //{
            //    capteurMeteo Capteur = new capteurMeteo("Capteur_Nord", 12.5, 45.2);
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}

            //try
            //{
            //    capteurMeteo Capteur1 = new capteurMeteo("Capteur123");
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}

            //try
            //{
            //    capteurMeteo Capteur2 = new capteurMeteo("Capteur", 54, -10);
            //}
            //catch (Exception eX)
            //{
            //    throw;
            //}
            capteurMeteo capteurTest = new capteurMeteo("capteurTest", 100, 99);
            Console.WriteLine($"{capteurTest.Nom} >>> temperature: {capteurTest.Temperature} | humidite: {capteurTest.Humidite}");





        }
    }
}
