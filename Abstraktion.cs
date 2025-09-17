namespace Riot
{ //abstraktion
   //huvudklass
    abstract public class Riotaccounts
    {
        //alla underliggande klasser måste ha 
        public abstract void Message();
    }


    //subklass behövs för en abstraktion för att den ska kunna använda en metod en
    //class admin ärver riotaccount
    public class Admin : Riotaccounts
    {
        public override void Message()
        {
            Console.WriteLine("Admin säger hej till RiotGamer");
        }
    }
}
