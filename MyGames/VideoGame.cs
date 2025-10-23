using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace MyGames
{
    enum Genre {Sport = 1 , Puzzle , Simulator , Shooting , RPG , Action , Fighting , Racing , Other }
    enum ConsoleType { Pc = 1 , PlayStation , Xbox , Switch, Other}
    internal class VideoGame
    {
       public int totalGames;
        string title;
        int releaseyear;
        string multiplayer;
        ConsoleType gameConsole;
        Genre gameGenre;


        public VideoGame(string title,int releaseyear,string multiplayer, ConsoleType gameConsole,Genre gameGenre)
        {
            
            Title = title;
            ReleaseYear = releaseyear;
            MultiPlayer = multiplayer;
            GameConsole = gameConsole;
            GameGenre = gameGenre;
           

        }
        public string Title
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Title cannot be empty");
                }
                title = value;
            }
            get { return title; }
        }
        public int ReleaseYear
        {
            set
            {
                if ( value < 1970 )
                {
                    releaseyear = 1970;
                }
                releaseyear = value;
            }
            get { return releaseyear; }

        }
        public string MultiPlayer
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    multiplayer = "no";
                }
                multiplayer = value;
            }
            get { return multiplayer; }
        }
        public ConsoleType GameConsole
        {
            set
            {
                if(value == ConsoleType.Pc || value == ConsoleType.PlayStation || value == ConsoleType.Xbox
                    || value == ConsoleType.Switch|| value == ConsoleType.Other)
                {
                    gameConsole = value;
                }
                else { value = ConsoleType.Other;  }
                
            }
            get { return gameConsole; }
        }
        public Genre GameGenre
        {
            set
            {
                if (value == Genre.RPG || value == Genre.Puzzle || value == Genre.Simulator || value == Genre.Fighting
                    || value == Genre.Other || value == Genre.Racing || value == Genre.Shooting || value == Genre.Sport
                    || value == Genre.Action)
                {
                    gameGenre = value;
                }
                else { gameGenre = Genre.Other; }

            }
            get { return gameGenre; }
        }
        
       
    }
} 
