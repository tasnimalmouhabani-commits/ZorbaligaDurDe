using System;
using System.Data.SQLite;
using System.IO;

namespace ZorbaligaDurDe.Data
{
    public static class DatabaseHelper
    {
        private static readonly string DatabasePath =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ZorbaligaDurDe",
                "ZorbaligaDurDe.db");

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(
                "Data Source=" + DatabasePath +
                ";Version=3;Foreign Keys=True;");
        }

        public static void InitializeDatabase()
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(DatabasePath));

            if (!File.Exists(DatabasePath))
            {
                SQLiteConnection.CreateFile(DatabasePath);
            }

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS GameResults (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Level INTEGER NOT NULL,
                        Score INTEGER NOT NULL,
                        CorrectAnswers INTEGER NOT NULL,
                        TotalTasks INTEGER NOT NULL,
                        Duration INTEGER NOT NULL,
                        PlayedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );

                    CREATE TABLE IF NOT EXISTS TaskResults (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        GameResultId INTEGER NOT NULL,
                        TaskId INTEGER NOT NULL,
                        SelectedAnswer TEXT NOT NULL,
                        Points INTEGER NOT NULL,
                        FOREIGN KEY (GameResultId)
                            REFERENCES GameResults(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Achievements (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        BadgeName TEXT NOT NULL,
                        EarnedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                        UNIQUE (UserId, BadgeName),
                        FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}