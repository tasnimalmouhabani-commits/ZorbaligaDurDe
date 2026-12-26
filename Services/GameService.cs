using System;
using System.Data;
using System.Data.SQLite;
using ZorbaligaDurDe.Data;

namespace ZorbaligaDurDe.Services
{
    public static class GameService
    {
        // Oyun sonucunu veritabanına kaydetme
        public static int SaveGameResult(
            int userId,
            int level,
            int score,
            int correctAnswers,
            int totalTasks,
            int duration)
        {
            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT INTO GameResults
                    (UserId, Level, Score,
                     CorrectAnswers, TotalTasks, Duration)
                    VALUES
                    (@userId, @level, @score,
                     @correctAnswers, @totalTasks, @duration);";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    command.Parameters.AddWithValue(
                        "@level", level);

                    command.Parameters.AddWithValue(
                        "@score", score);

                    command.Parameters.AddWithValue(
                        "@correctAnswers", correctAnswers);

                    command.Parameters.AddWithValue(
                        "@totalTasks", totalTasks);

                    command.Parameters.AddWithValue(
                        "@duration", duration);

                    command.ExecuteNonQuery();

                    return Convert.ToInt32(
                        connection.LastInsertRowId);
                }
            }
        }

        // Görev sonucunu kaydetme
        public static void SaveTaskResult(
            int gameResultId,
            int taskId,
            string selectedAnswer,
            int points)
        {
            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT INTO TaskResults
                    (GameResultId, TaskId,
                     SelectedAnswer, Points)
                    VALUES
                    (@gameResultId, @taskId,
                     @selectedAnswer, @points);";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@gameResultId", gameResultId);

                    command.Parameters.AddWithValue(
                        "@taskId", taskId);

                    command.Parameters.AddWithValue(
                        "@selectedAnswer", selectedAnswer);

                    command.Parameters.AddWithValue(
                        "@points", points);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Kullanıcının oyun geçmişini getirme
        public static DataTable GetGameResults(int userId)
        {
            DataTable table = new DataTable();

            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT Level, Score, CorrectAnswers,
                           TotalTasks, Duration, PlayedAt
                    FROM GameResults
                    WHERE UserId = @userId
                    ORDER BY Id DESC;";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    using (var adapter =
                        new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }

        // Kullanıcının en yüksek seviye puanı
        public static int GetBestScore(
            int userId, int level)
        {
            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COALESCE(MAX(Score), 0)
                    FROM GameResults
                    WHERE UserId = @userId
                    AND Level = @level;";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    command.Parameters.AddWithValue(
                        "@level", level);

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }

        // İkinci seviyenin kilit kontrolü
        public static bool IsLevelTwoUnlocked(int userId)
        {
            return GetBestScore(userId, 1) >= 40;
        }

        // Başarı rozeti kazandırma
        public static void AddAchievement(
            int userId, string badgeName)
        {
            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT OR IGNORE INTO Achievements
                    (UserId, BadgeName)
                    VALUES (@userId, @badgeName);";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    command.Parameters.AddWithValue(
                        "@badgeName", badgeName);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Kullanıcının rozetlerini getirme
        public static DataTable GetAchievements(int userId)
        {
            DataTable table = new DataTable();

            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT BadgeName, EarnedAt
                    FROM Achievements
                    WHERE UserId = @userId
                    ORDER BY Id DESC;";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    using (var adapter =
                        new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }
    }
}