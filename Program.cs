namespace Riot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett nytt objekt av klassen Riotaccount,Admin pch moderator
            //alla har metoder "YouareBanned" 
            Riotaccount acc = new Riotaccount();
            acc.YouareBanned();


            Admin vip = new Admin();
            vip.YouareBanned();
            

            Moderator mod = new Moderator();  
            mod.YouareBanned();
        }
    }
}