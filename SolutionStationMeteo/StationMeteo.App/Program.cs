using StationMeteo.Metier;

namespace StationMeteo.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string test = "Bonjour";
            capteurMeteo allo = new capteurMeteo();
            Console.WriteLine(allo.ContientDesChiffres(test));

        }
    }
}
