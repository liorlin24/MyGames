namespace MyGames
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Db.EnsureCreated();
            bool login = true;
            while (login)
            {
                Console.WriteLine("Welcome to the system");
                Thread.Sleep(500);
                Console.WriteLine("Choose an action from menu");
                Console.WriteLine("1)Add new game\n2)Watch games in library\n3)Delete game from library\n4)Log out");
                Thread.Sleep(500);
                string userChoise = Console.ReadLine();
                while (!int.TryParse(userChoise,out _))
                {
                    Console.WriteLine("Invalid answer please try again");
                    Thread.Sleep(1000);
                    Console.Clear();
                    Console.WriteLine("Choose an action from menu");
                    Console.WriteLine("1)Add new game\n2)Watch games in library\n3)Delete game from library\n4)Log out");
                    userChoise = Console.ReadLine();
                }
                while(userChoise != "1" && userChoise != "2" && userChoise != "3" && userChoise != "4")
                {
                    Console.WriteLine("Invalid answer please try again");
                    Thread.Sleep(1000);
                    Console.Clear();
                    Console.WriteLine("Choose an action from menu");
                    Console.WriteLine("1)Add new game\n2)Watch games in library\n3)Delete game from library\n4)Log out");
                    userChoise = Console.ReadLine();
                }
                switch (userChoise)
                {
                    case "1":
                        Console.Clear();
                        GameManagment.AddNewGame();
                        continue;
                    case "2":
                        Console.WriteLine("1)Watch all games" +
                            "\n2)Search game by name" +
                            "\n3)Watch games by genre" +
                            "\n4)Go back to main menu");
                        Console.WriteLine("Choose action from menu: ");
                        string printingOption = Console.ReadLine();
                        while (!int.TryParse(printingOption,out _))
                        {
                            Console.Clear();
                            Console.WriteLine("Invalid answer try again");
                            Console.WriteLine("1)Watch all games" +
                            "\n2)Search game by name" +
                            "\n3)Watch games by genre" +
                            "\n4)Go back to main menu");
                            Console.WriteLine("Choose action from menu: ");
                             printingOption = Console.ReadLine();
                        }
                        while (printingOption != "1" && printingOption != "2" && printingOption != "3" && printingOption != "4")
                        {
                            Console.Clear();
                            Console.WriteLine("Invalid answer try again");
                            Console.WriteLine("1)Watch all games" +
                            "\n2)Search game by name" +
                            "\n3)Watch games by genre" +
                            "\n4)Go back to main menu");
                            Console.WriteLine("Choose action from menu: ");
                            printingOption = Console.ReadLine();
                        }
                        switch (printingOption)
                        {
                            case "1":
                                GameManagment.PrintMyLibrary();
                                continue;
                            case "2":
                                GameManagment.PrintByName();
                                continue;
                            case "3":
                                GameManagment.PrintByGenre();
                                continue;
                            case "4":
                                Console.Clear();
                                continue;
                        }
                        continue;
                    case "3":
                        Console.WriteLine("1)Delete all games" +
                            "\n2)Delete by name" +
                            "\n3)Go back");
                        Console.WriteLine("select option: ");
                        string deleteMenu = Console.ReadLine();
                        while (!int.TryParse(deleteMenu,out _))
                        {
                            Console.Clear();
                            Console.WriteLine("1)Delete all games" +
                            "\n2)Delete by name" +
                            "\n3)Delete by genre" +
                            "\n4)Go back");
                            Console.WriteLine("select option: ");
                            deleteMenu = Console.ReadLine();
                        }
                        while (deleteMenu != "1" && deleteMenu != "2" && deleteMenu != "3"&& deleteMenu != "4")
                        {
                            Console.Clear();
                            Console.WriteLine("1)Delete all games" +
                            "\n2)Delete by name" +
                            "\n3)Delete by genre" +
                            "\n4)Go back");
                            Console.WriteLine("select option: ");
                            deleteMenu = Console.ReadLine();
                        }
                        switch (deleteMenu)
                        {
                            case "1":
                                GameManagment.DeleteMyLibrary();
                                continue;
                            case "2":
                                GameManagment.DeleteByName();
                                continue;
                            case "3":
                                Console.Clear();
                                continue;
                        }
                       
                        continue;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("Logging out....");
                        Thread.Sleep(500);
                        login = false;
                        break;
                }
                    
            }
        }
    }
}
