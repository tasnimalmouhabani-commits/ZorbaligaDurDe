using System;
using System.Data.SQLite;
using System.Security.Cryptography;
using ZorbaligaDurDe.Data;

namespace ZorbaligaDurDe.Services
{
    public static class AuthService
    {
        private const int Iterations = 600000;

        // Güvenli şifre özeti oluşturma
        private static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }

        // Şifre doğrulama
        private static bool VerifyPassword(
            string password, string storedHash)
        {
            string[] parts = storedHash.Split(':');

            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] actual = pbkdf2.GetBytes(32);

                if (actual.Length != expected.Length)
                    return false;

                int difference = 0;

                for (int i = 0; i < actual.Length; i++)
                {
                    difference |= actual[i] ^ expected[i];
                }

                return difference == 0;
            }
        }

        // Kullanıcı adı kontrolü
        public static bool UserExists(string username)
        {
            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"SELECT COUNT(*) FROM Users
                               WHERE Username = @username";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@username", username.Trim());

                    return Convert.ToInt32(
                        command.ExecuteScalar()) > 0;
                }
            }
        }

        // Yeni kullanıcı kaydı
        public static bool Register(
            string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            username = username.Trim();

            if (username.Length < 3 || password.Length < 8)
                return false;

            if (UserExists(username))
                return false;

            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"INSERT OR IGNORE INTO Users
                               (Username, PasswordHash)
                               VALUES (@username, @password)";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@username", username);

                    command.Parameters.AddWithValue(
                        "@password", HashPassword(password));

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Kullanıcı giriş işlemi
        public static int Login(
            string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
                return -1;

            using (var connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string sql = @"SELECT Id, PasswordHash
                               FROM Users
                               WHERE Username = @username";

                using (var command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@username", username.Trim());

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash =
                                reader["PasswordHash"].ToString();

                            if (VerifyPassword(password, storedHash))
                            {
                                return Convert.ToInt32(reader["Id"]);
                            }
                        }
                    }
                }
            }

            return -1;
        }
    }
}