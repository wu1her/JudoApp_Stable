using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace JudoApp
{
    public static class DatabaseHelper
    {
        private static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["JudoDb"].ConnectionString; }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static void EnsureAuthSchema()
        {
            string sql = @"
IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppUsers
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(200) NOT NULL,
        PasswordSalt NVARCHAR(200) NOT NULL,
        Role NVARCHAR(20) NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1),

        CONSTRAINT CHK_AppUsers_Role CHECK (Role IN ('Guest', 'Judge', 'Admin'))
    );
END
";

            using (SqlConnection connection = CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }

            EnsureDefaultUser("guest", "guest123", UserRole.Guest);
            EnsureDefaultUser("judge", "judge123", UserRole.Judge);
            EnsureDefaultUser("admin", "admin123", UserRole.Admin);
        }

        private static void EnsureDefaultUser(string username, string password, UserRole role)
        {
            using (SqlConnection connection = CreateConnection())
            {
                connection.Open();

                string checkSql = "SELECT COUNT(*) FROM dbo.AppUsers WHERE Username = @Username";
                using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@Username", username);
                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                        return;
                }

                string hash;
                string salt;
                PasswordHelper.CreatePasswordHash(password, out hash, out salt);

                string insertSql = @"
INSERT INTO dbo.AppUsers (Username, PasswordHash, PasswordSalt, Role, IsActive)
VALUES (@Username, @PasswordHash, @PasswordSalt, @Role, 1)";

                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Username", username);
                    insertCommand.Parameters.AddWithValue("@PasswordHash", hash);
                    insertCommand.Parameters.AddWithValue("@PasswordSalt", salt);
                    insertCommand.Parameters.AddWithValue("@Role", role.ToString());
                    insertCommand.ExecuteNonQuery();
                }
            }
        }

        public static bool UserExists(string username)
        {
            using (SqlConnection connection = CreateConnection())
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.AppUsers WHERE Username = @Username", connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();

                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        public static void RegisterUser(string username, string password, UserRole role)
        {
            string hash;
            string salt;
            PasswordHelper.CreatePasswordHash(password, out hash, out salt);

            using (SqlConnection connection = CreateConnection())
            using (SqlCommand command = new SqlCommand(@"
INSERT INTO dbo.AppUsers (Username, PasswordHash, PasswordSalt, Role, IsActive)
VALUES (@Username, @PasswordHash, @PasswordSalt, @Role, 1)", connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@PasswordHash", hash);
                command.Parameters.AddWithValue("@PasswordSalt", salt);
                command.Parameters.AddWithValue("@Role", role.ToString());

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static CurrentUser Authenticate(string username, string password)
        {
            using (SqlConnection connection = CreateConnection())
            using (SqlCommand command = new SqlCommand(@"
SELECT UserId, Username, PasswordHash, PasswordSalt, Role
FROM dbo.AppUsers
WHERE Username = @Username AND IsActive = 1", connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    string storedHash = reader["PasswordHash"].ToString();
                    string storedSalt = reader["PasswordSalt"].ToString();

                    bool isValid = PasswordHelper.VerifyPassword(password, storedHash, storedSalt);
                    if (!isValid)
                        return null;

                    return new CurrentUser
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        Username = reader["Username"].ToString(),
                        Role = (UserRole)Enum.Parse(typeof(UserRole), reader["Role"].ToString())
                    };
                }
            }
        }

        public static void ChangePassword(int userId, string newPassword)
        {
            string hash;
            string salt;
            PasswordHelper.CreatePasswordHash(newPassword, out hash, out salt);

            using (SqlConnection connection = CreateConnection())
            using (SqlCommand command = new SqlCommand(@"
UPDATE dbo.AppUsers
SET PasswordHash = @PasswordHash,
    PasswordSalt = @PasswordSalt
WHERE UserId = @UserId", connection))
            {
                command.Parameters.AddWithValue("@PasswordHash", hash);
                command.Parameters.AddWithValue("@PasswordSalt", salt);
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}