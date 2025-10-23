using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyGames
{
    public class Db
    {
       public static string connStr = "Data Source=app.db";

        public static void EnsureCreated()
        {
            using var conn = new SqliteConnection(connStr);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
           "CREATE TABLE IF NOT EXISTS Games (" +
           "Title TEXT PRIMARY KEY, " +
           "releaseYear INTEGER NOT NULL, " +
           "MultiPlayer TEXT NOT NULL, " +
           "Console TEXT NOT NULL," +
           "Genre TEXT NOT NULL)";
            cmd.ExecuteNonQuery();
        }

    }
}
