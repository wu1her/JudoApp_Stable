using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace JudoApp.Participants
{
    public static class ParticipantRepository
    {
        public static List<ParticipantItem> GetAll()
        {
            List<ParticipantItem> items = new List<ParticipantItem>();

            string sql = @"
SELECT 
    p.ParticipantID,
    p.FirstName,
    p.LastName,
    p.Gender,
    p.BirthDate,
    p.Birthtown,
    p.Hometown_num,
    p.Hometown_name,
    p.Weight_kg,
    c.ClubID,
    c.Sportsclub
FROM Participants p
LEFT JOIN Participant_Club pc ON pc.ParticipantID = p.ParticipantID
LEFT JOIN Clubs c ON c.ClubID = pc.ClubID
ORDER BY p.ParticipantID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new ParticipantItem
                        {
                            ParticipantID = Convert.ToInt32(reader["ParticipantID"]),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Gender = reader["Gender"].ToString(),
                            BirthDate = Convert.ToDateTime(reader["BirthDate"]),
                            Birthtown = reader["Birthtown"] == DBNull.Value ? null : reader["Birthtown"].ToString(),
                            Hometown_num = reader["Hometown_num"] == DBNull.Value ? null : reader["Hometown_num"].ToString(),
                            Hometown_name = reader["Hometown_name"] == DBNull.Value ? null : reader["Hometown_name"].ToString(),
                            Weight_kg = reader["Weight_kg"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Weight_kg"]),
                            ClubID = reader["ClubID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ClubID"]),
                            Sportsclub = reader["Sportsclub"] == DBNull.Value ? null : reader["Sportsclub"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public static List<KeyValuePair<int, string>> GetClubs()
        {
            List<KeyValuePair<int, string>> clubs = new List<KeyValuePair<int, string>>();

            string sql = @"
SELECT ClubID, Sportsclub
FROM Clubs
ORDER BY Sportsclub;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clubs.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(reader["ClubID"]),
                            reader["Sportsclub"].ToString()));
                    }
                }
            }

            return clubs;
        }

        public static int GetNextParticipantId()
        {
            string sql = "SELECT ISNULL(MAX(ParticipantID), 0) + 1 FROM Participants;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static void Add(ParticipantItem item)
        {
            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string insertParticipantSql = @"
INSERT INTO Participants
(
    ParticipantID,
    FirstName,
    LastName,
    Gender,
    BirthDate,
    Birthtown,
    Hometown_num,
    Hometown_name,
    Weight_kg
)
VALUES
(
    @ParticipantID,
    @FirstName,
    @LastName,
    @Gender,
    @BirthDate,
    @Birthtown,
    @Hometown_num,
    @Hometown_name,
    @Weight_kg
);";

                    using (SqlCommand command = new SqlCommand(insertParticipantSql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ParticipantID", item.ParticipantID);
                        command.Parameters.AddWithValue("@FirstName", item.FirstName);
                        command.Parameters.AddWithValue("@LastName", item.LastName);
                        command.Parameters.AddWithValue("@Gender", item.Gender);
                        command.Parameters.AddWithValue("@BirthDate", item.BirthDate);
                        command.Parameters.AddWithValue("@Birthtown", (object)item.Birthtown ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Hometown_num", (object)item.Hometown_num ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Hometown_name", (object)item.Hometown_name ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Weight_kg", (object)item.Weight_kg ?? DBNull.Value);
                        command.ExecuteNonQuery();
                    }

                    if (item.ClubID.HasValue)
                    {
                        string insertClubSql = @"
INSERT INTO Participant_Club (ParticipantID, ClubID)
VALUES (@ParticipantID, @ClubID);";

                        using (SqlCommand command = new SqlCommand(insertClubSql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ParticipantID", item.ParticipantID);
                            command.Parameters.AddWithValue("@ClubID", item.ClubID.Value);
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public static void Update(ParticipantItem item)
        {
            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string updateParticipantSql = @"
UPDATE Participants
SET FirstName = @FirstName,
    LastName = @LastName,
    Gender = @Gender,
    BirthDate = @BirthDate,
    Birthtown = @Birthtown,
    Hometown_num = @Hometown_num,
    Hometown_name = @Hometown_name,
    Weight_kg = @Weight_kg
WHERE ParticipantID = @ParticipantID;";

                    using (SqlCommand command = new SqlCommand(updateParticipantSql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ParticipantID", item.ParticipantID);
                        command.Parameters.AddWithValue("@FirstName", item.FirstName);
                        command.Parameters.AddWithValue("@LastName", item.LastName);
                        command.Parameters.AddWithValue("@Gender", item.Gender);
                        command.Parameters.AddWithValue("@BirthDate", item.BirthDate);
                        command.Parameters.AddWithValue("@Birthtown", (object)item.Birthtown ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Hometown_num", (object)item.Hometown_num ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Hometown_name", (object)item.Hometown_name ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Weight_kg", (object)item.Weight_kg ?? DBNull.Value);
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM Participant_Club WHERE ParticipantID = @ParticipantID;",
                        connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ParticipantID", item.ParticipantID);
                        command.ExecuteNonQuery();
                    }

                    if (item.ClubID.HasValue)
                    {
                        using (SqlCommand command = new SqlCommand(@"
INSERT INTO Participant_Club (ParticipantID, ClubID)
VALUES (@ParticipantID, @ClubID);", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ParticipantID", item.ParticipantID);
                            command.Parameters.AddWithValue("@ClubID", item.ClubID.Value);
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public static void Delete(int participantId)
        {
            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string[] sqlCommands =
                    {
                        "DELETE FROM GroupResults WHERE ParticipantID = @ParticipantID;",
                        "DELETE FROM GroupParticipants WHERE ParticipantID = @ParticipantID;",
                        "DELETE FROM Matches WHERE WhiteParticipantID = @ParticipantID OR RedParticipantID = @ParticipantID OR WinnerParticipantID = @ParticipantID;",
                        "DELETE FROM Participant_Club WHERE ParticipantID = @ParticipantID;",
                        "DELETE FROM Participants WHERE ParticipantID = @ParticipantID;"
                    };

                    foreach (string sql in sqlCommands)
                    {
                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ParticipantID", participantId);
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}