using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyGames
{
    internal class GameManagment
    {
        public static VideoGame AddNewGame()
        {
            Console.WriteLine("Insert game title :");
            string Titleinput = Console.ReadLine().ToUpper();
            using var checkconn = new SqliteConnection(Db.connStr);
            checkconn.Open();
            using var checkeCmd = checkconn.CreateCommand();
            checkeCmd.CommandText = "SELECT COUNT(*) FROM GAMES WHERE TITLE = $T";
            checkeCmd.Parameters.AddWithValue("$T", Titleinput);
            long count = (long)checkeCmd.ExecuteScalar();
            if (count > 0)
            {
               
                Console.Clear();
                Console.WriteLine("Game already in system");
                Console.WriteLine("Going back to main menu");
                Thread.Sleep(1000);
                Console.Clear();
                return null;
                
            }
            
            
            while (string.IsNullOrEmpty(Titleinput))
            {
                Console.WriteLine("Title cannot be empty try again: ");
                Titleinput = Console.ReadLine().ToUpper();
            }
            Console.WriteLine("Insert game release year: ");
            string YearTextInput = Console.ReadLine().ToUpper();
            while (!int.TryParse(YearTextInput, out _))
            {
                Console.WriteLine("Invalid year try again: ");
                YearTextInput = Console.ReadLine().ToUpper();
            }
            int newYear = int.Parse(YearTextInput);
            Console.WriteLine("Is there multiplayer option (yes/no): ");
            string multiInput = Console.ReadLine().ToUpper();
            while (multiInput != "NO" && multiInput != "YES")
            {
                Console.WriteLine("yes/no answer only try again: ");
                multiInput = Console.ReadLine().ToUpper();
            }
            Console.WriteLine("1)Sport\n2)Puzzle\n3)Simulator\n4)Shooting" +
                "\n5)RPG\n6)Action\n7)Fighting\n8)Racing\n9)Other");
            string genreInput = Console.ReadLine();
            Genre genreType = default;
            while (!int.TryParse(genreInput, out _))
            {
                Console.WriteLine("Invalid genre try again: ");
                genreInput = Console.ReadLine();
            }
            genreType = (Genre)int.Parse(genreInput);
            Console.WriteLine("1)Pc\n2)PlayStation\n3)Xbox\n4)Switch\n5)Other");
            string consoleInput = Console.ReadLine();
            ConsoleType consoleTYPE = default;
            while (!int.TryParse(consoleInput, out _))
            {
                Console.WriteLine("Invalid console try again: ");
                consoleInput = Console.ReadLine();
            }
            consoleTYPE = (ConsoleType)int.Parse(consoleInput);
            Console.Clear();
            Console.WriteLine($"Title: {Titleinput},\nRelease year:{newYear}\nMultiPlayer option: {multiInput}" +
                $"\nConsole: {consoleTYPE.ToString()}\nGenre:{genreType}");
            Console.WriteLine("Is all information correct? ");
            Console.WriteLine("1)Accept\n2)Go back");
            string infoAccept = Console.ReadLine();
            while (!int.TryParse(infoAccept, out _))
            {
                Console.WriteLine("Please choose valid answer: ");
                infoAccept = Console.ReadLine();
            }
            while (infoAccept != "1" && infoAccept != "2")
            {
                Console.WriteLine("Please choose valid answer: ");
                infoAccept = Console.ReadLine();
            }
            if (infoAccept == "1")
            {
                Console.WriteLine("Adding game to library.");
                Thread.Sleep(500);
                Console.Clear();
                Console.WriteLine("Adding game to library..");
                Thread.Sleep(500);
                Console.Clear();
                Console.WriteLine("Adding game to library...");
                Thread.Sleep(500);
                Console.Clear(); 
                Console.WriteLine("Game added to library");
                Thread.Sleep(500);
                Console.Clear();
                var newGame = new VideoGame(Titleinput, newYear, multiInput, consoleTYPE, genreType);
                using var conn = new SqliteConnection(Db.connStr);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Games (Title, releaseYear, MultiPlayer, Console,Genre) " +
                      "VALUES ($t, $y, $m, $c, $g)";
                cmd.Parameters.AddWithValue("$t", Titleinput.ToUpper());
                cmd.Parameters.AddWithValue("$y", newYear);
                cmd.Parameters.AddWithValue("$m", multiInput);
                cmd.Parameters.AddWithValue("$c", consoleTYPE.ToString());
                cmd.Parameters.AddWithValue("$g", genreType.ToString());
                cmd.ExecuteNonQuery();
                return newGame;
                Console.Clear();
            }
            else if (infoAccept == "2")
            {
                Console.Clear();
                Console.WriteLine("Inserting canceled");
                Console.WriteLine("Going back to main menu");
                Thread.Sleep(1000);
                Console.Clear();
                return null;

            }
            else { return null; }
        }
        public static void PrintMyLibrary()
        {
            using var conn = new SqliteConnection(Db.connStr);
            conn.Open();
            using var checkPrint = conn.CreateCommand();
            checkPrint.CommandText = "SELECT COUNT (*) FROM GAMES ";
            long count = (long)checkPrint.ExecuteScalar();
            if (count <= 0)
            {
                Console.Clear();
                Console.WriteLine("Library is empty" +
                    "\nPress any key to go bakc to main menu");
                Console.ReadKey();
                Console.Clear();
                return;

            }

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT TITLE, ReleaseYear,MultiPlayer,Console,Genre From Games ";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string title = reader.GetString(0);
                int year = reader.GetInt32(1);
                string multi = reader.GetString(2);
                string console = reader.GetString(3);
                string genre = reader.GetString(4);
                Console.WriteLine(
                    "--------------------------"+
                 $"\n{"Title:".PadRight(20)}{title}" +
                 $"\n{"Release year:".PadRight(20)}{year}" +
                 $"\n{"MultiPlayer option:".PadRight(20)}{multi}" +
                 $"\n{"Console:".PadRight(20)}{console}" +
                 $"\n{"Genre:".PadRight(20)}{genre}");
            }
            Console.WriteLine("Press any key to go back to main menu");
            Console.ReadKey();
            Console.Clear();

        }
        public static void PrintByName()
        {
            Console.WriteLine("Insert wanted game title: ");
            string wantedGame = Console.ReadLine().ToUpper();
            using var conn = new SqliteConnection(Db.connStr);
            conn.Open();

            using var Check = conn.CreateCommand();
            Check.CommandText = "SELECT COUNT(*) FROM Games Where Title = $ct";
            Check.Parameters.AddWithValue("$ct", wantedGame);
            long count = (long)Check.ExecuteScalar();
                if(count <= 0)
                 {
                Console.Clear();
                Console.WriteLine("GAME NOT FOUND");
                Console.WriteLine("PRESS ANY KEY TO GO BACK TO MAIN MENU");
                Console.ReadKey();
                Console.Clear();
                 return;
                 }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "Select TITLE, ReleaseYear,MultiPlayer,Console,Genre From Games Where Title = $T";
            cmd.Parameters.AddWithValue("$T", wantedGame);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string title = reader.GetString(0);
                int year = reader.GetInt32(1);
                string multi = reader.GetString(2);
                string console = reader.GetString(3);
                string genre = reader.GetString(4);
                Console.WriteLine(
                    "--------------------------" +
                 $"\n{"Title:".PadRight(20)}{title}" +
                 $"\n{"Release year:".PadRight(20)}{year}" +
                 $"\n{"MultiPlayer option:".PadRight(20)}{multi}" +
                 $"\n{"Console:".PadRight(20)}{console}" +
                 $"\n{"Genre:".PadRight(20)}{genre}");


            }
            Console.WriteLine("Press any key to go back to main menu");
            Console.ReadKey();

        }
        public static void PrintByGenre()
        {
            Console.WriteLine("1)Sport\n2)Puzzle\n3)Simulator\n4)Shooting" +
                "\n5)RPG\n6)Action\n7)Fighting\n8)Racing\n9)Other");
            Console.WriteLine("Select wanted Genre: ");
            string wantedGenre = Console.ReadLine();
            Genre genreInput = default;
            while (!int.TryParse(wantedGenre,out _))
            {
                Console.Clear();
                Console.WriteLine("INVALID GENRE TRY AGAIN");
                Console.WriteLine("1)Sport\n2)Puzzle\n3)Simulator\n4)Shooting" +
                "\n5)RPG\n6)Action\n7)Fighting\n8)Racing\n9)Other");
                Console.WriteLine("Select wanted Genre: ");
                wantedGenre = Console.ReadLine();

            }
            genreInput = (Genre)int.Parse(wantedGenre);
            
            using var conn = new SqliteConnection(Db.connStr);
            conn.Open();
            using var check = conn.CreateCommand();
            check.CommandText = "Select Count (*) From Games WHERE Genre = $cg";
            check.Parameters.AddWithValue("$cg", genreInput.ToString());
            long count = (long)check.ExecuteScalar();
            if (count <= 0)
            {
                Console.Clear();
                Console.WriteLine("NO GAME IN GENRE");
                Console.WriteLine("PRESS ANY KEY TO GO BACK TO MAIN MENU");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT TITLE,RELEASEYEAR,MULTIPLAYER,CONSOLE,GENRE FROM Games " +
                "Where Genre = $G";
            cmd.Parameters.AddWithValue("$G", genreInput.ToString());
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string title = reader.GetString(0);
                int year = reader.GetInt32(1);
                string multi = reader.GetString(2);
                string console = reader.GetString(3);
                string genre = reader.GetString(4);

                Console.WriteLine(
                    "--------------------------" +
                 $"\n{"Title:".PadRight(20)}{title}" +
                 $"\n{"Release year:".PadRight(20)}{year}" +
                 $"\n{"MultiPlayer option:".PadRight(20)}{multi}" +
                 $"\n{"Console:".PadRight(20)}{console}" +
                 $"\n{"Genre:".PadRight(20)}{genre}");


            }
            Console.WriteLine("Press any key to go back to main menu");
            Console.ReadKey();
            Console.Clear();
          

        }
        public static void DeleteMyLibrary()
        {
            using var conn = new SqliteConnection(Db.connStr);
            conn.Open();
            using var checkDelete = conn.CreateCommand();
            checkDelete.CommandText = "SELECT COUNT (*) FROM GAMES ";
            long count = (long)checkDelete.ExecuteScalar();
            if (count <= 0)
            {
                Console.Clear();
                Console.WriteLine("Library is empty" +
                    "\nPress any key to go bakc to main menu");
                Console.ReadKey();
                Console.Clear();
                return;

            }

            Console.WriteLine("ARE YOU SURE YOU WANT TO DELETE ALL LIBRARY?" +
                "\nONCE YOU DELETE YOU CANNOT UNDO");
            Console.WriteLine("1)YES\n2)NO");
            string deleteApprove = Console.ReadLine();
            while (!int.TryParse(deleteApprove,out _))
            {
                Console.Clear();
                Console.WriteLine("INVALID ANSWER TRY AGAIN");
                Console.WriteLine("ARE YOU SURE YOU WANT TO DELETE ALL LIBRARY?" +
                "\nONCE YOU DELETE YOU CANNOT UNDO");
                Console.WriteLine("1)YES\n2)NO");
                deleteApprove = Console.ReadLine();
            }
            while (deleteApprove != "1" && deleteApprove != "2")
            {
                Console.Clear();
                Console.WriteLine("INVALID ANSWER TRY AGAIN");
                Console.WriteLine("ARE YOU SURE YOU WANT TO DELETE ALL LIBRARY?" +
                "\nONCE YOU DELETE YOU CANNOT UNDO");
                Console.WriteLine("1)YES\n2)NO");
                deleteApprove = Console.ReadLine();
            }
            if (deleteApprove == "1")
            {
                
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM GAMES";
                cmd.ExecuteNonQuery();
                Console.WriteLine("ALL GAMES DELETED");
                Console.WriteLine("PRESS ANY KEY TO EXIT");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            if (deleteApprove == "2")
            {
                Console.Clear();
                Console.WriteLine("ACTION CANCELED" +
                    "Going back to main menu");
                Thread.Sleep(1000);
                return;
            }
            
        }
        public static void DeleteByName()
        {
            using var conn = new SqliteConnection(Db.connStr);
            conn.Open();
            using var checkDelete = conn.CreateCommand();
            checkDelete.CommandText = "SELECT COUNT (*) FROM GAMES ";
            long count = (long)checkDelete.ExecuteScalar();
            if (count <= 0)
            {
                Console.Clear();
                Console.WriteLine("Library is empty" +
                    "\nPress any key to go bakc to main menu");
                Console.ReadKey();
                Console.Clear();
                return;

            }
            Console.WriteLine("Insert title: ");
            string deletTitle = Console.ReadLine().ToUpper();
            using var Check = conn.CreateCommand();
            Check.CommandText = "SELECT COUNT(*) FROM Games Where Title = $ct";
            Check.Parameters.AddWithValue("$ct",deletTitle);
            long countTitle = (long)Check.ExecuteScalar();
            if (countTitle <= 0)
            {
                Console.Clear();
                Console.WriteLine("GAME NOT FOUND");
                Console.WriteLine("PRESS ANY KEY TO GO BACK TO MAIN MENU");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Games Where Title = $dt";
            cmd.Parameters.AddWithValue("$dt", deletTitle);
            cmd.ExecuteNonQuery();
            Console.Clear();
            Console.WriteLine($"{deletTitle} WAS REMOVED FROM LIBRARY" +
                $"\nPRESS ANY KEY TO GO BACK TO MAIN MENU");
            Console.ReadKey();
            Console.Clear();



        }
        
    }
}
    
   

