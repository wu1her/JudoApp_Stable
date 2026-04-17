using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace JudoApp.Users
{
    public static class UserRepository
    {
        public static List<UserItem> GetAll()
        {
            List<UserItem> items = new List<UserItem>();

            const string sql = @"
SELECT UserId, Username, Role, IsActive
FROM dbo.AppUsers
ORDER BY UserId;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new UserItem
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            Username = reader["Username"].ToString(),
                            Role = (UserRole)Enum.Parse(typeof(UserRole), reader["Role"].ToString()),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }

            return items;
        }

        public static bool UsernameExists(string username, int? exceptUserId = null)
        {
            const string sql = @"
SELECT COUNT(*)
FROM dbo.AppUsers
WHERE Username = @Username
  AND (@ExceptUserId IS NULL OR UserId <> @ExceptUserId);";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@ExceptUserId", (object)exceptUserId ?? DBNull.Value);

                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        public static void Add(string username, string password, UserRole role, bool isActive)
        {
            string hash;
            string salt;
            PasswordHelper.CreatePasswordHash(password, out hash, out salt);

            const string sql = @"
INSERT INTO dbo.AppUsers
(
    Username,
    PasswordHash,
    PasswordSalt,
    Role,
    IsActive
)
VALUES
(
    @Username,
    @PasswordHash,
    @PasswordSalt,
    @Role,
    @IsActive
);";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@PasswordHash", hash);
                command.Parameters.AddWithValue("@PasswordSalt", salt);
                command.Parameters.AddWithValue("@Role", role.ToString());
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void Update(UserItem item)
        {
            const string sql = @"
UPDATE dbo.AppUsers
SET Username = @Username,
    Role = @Role,
    IsActive = @IsActive
WHERE UserId = @UserId;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@UserId", item.UserId);
                command.Parameters.AddWithValue("@Username", item.Username);
                command.Parameters.AddWithValue("@Role", item.Role.ToString());
                command.Parameters.AddWithValue("@IsActive", item.IsActive);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void UpdatePassword(int userId, string newPassword)
        {
            string hash;
            string salt;
            PasswordHelper.CreatePasswordHash(newPassword, out hash, out salt);

            const string sql = @"
UPDATE dbo.AppUsers
SET PasswordHash = @PasswordHash,
    PasswordSalt = @PasswordSalt
WHERE UserId = @UserId;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@PasswordHash", hash);
                command.Parameters.AddWithValue("@PasswordSalt", salt);
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void Delete(int userId)
        {
            const string sql = "DELETE FROM dbo.AppUsers WHERE UserId = @UserId;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}