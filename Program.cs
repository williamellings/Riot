namespace Riot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett nytt objekt av klassen Riotaccount
            Riotaccount acc = new Riotaccount(1337, "William");
            Console.WriteLine($"Gibbaren heter {acc.Riotname}, Han har tillgång till {acc.Riotpoints}");

            //attributer
            acc.Riotname = "Wille";
            acc.Riotpoints = 100000;
            
            //metod 
            Console.WriteLine($"{acc.Riotname},  {acc.Riotpoints}");

           
        }
    }
}