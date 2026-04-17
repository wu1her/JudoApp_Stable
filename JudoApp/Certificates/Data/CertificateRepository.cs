using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace JudoApp.Certificates
{
    public static class CertificateRepository
    {
        public static void EnsureTable()
        {
            const string createSql = @"
IF OBJECT_ID(N'dbo.Certificates', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Certificates
    (
        CertificateID INT IDENTITY(1,1) PRIMARY KEY,
        ParticipantID INT NULL,
        CompetitionName NVARCHAR(200) NOT NULL,
        OrganizerName NVARCHAR(200) NULL,
        AgeClass NVARCHAR(50) NULL,
        WeightClass NVARCHAR(50) NULL,
        PlaceText NVARCHAR(50) NOT NULL,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        SportsClub NVARCHAR(200) NULL,
        CompetitionLocation NVARCHAR(200) NULL,
        CompetitionDateText NVARCHAR(100) NULL
    );
END";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(createSql, connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }

            const string alterSql = @"
IF COL_LENGTH('dbo.Certificates', 'ParticipantID') IS NULL
BEGIN
    ALTER TABLE dbo.Certificates ADD ParticipantID INT NULL;
END";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(alterSql, connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static List<CertificateItem> GetAll()
        {
            List<CertificateItem> items = new List<CertificateItem>();

            const string sql = @"
SELECT
    CertificateID,
    ParticipantID,
    CompetitionName,
    OrganizerName,
    AgeClass,
    WeightClass,
    PlaceText,
    FirstName,
    LastName,
    SportsClub,
    CompetitionLocation,
    CompetitionDateText
FROM dbo.Certificates
ORDER BY CertificateID DESC;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new CertificateItem
                        {
                            CertificateID = Convert.ToInt32(reader["CertificateID"]),
                            ParticipantID = reader["ParticipantID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ParticipantID"]),
                            CompetitionName = reader["CompetitionName"].ToString(),
                            OrganizerName = reader["OrganizerName"] == DBNull.Value ? null : reader["OrganizerName"].ToString(),
                            AgeClass = reader["AgeClass"] == DBNull.Value ? null : reader["AgeClass"].ToString(),
                            WeightClass = reader["WeightClass"] == DBNull.Value ? null : reader["WeightClass"].ToString(),
                            PlaceText = reader["PlaceText"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            SportsClub = reader["SportsClub"] == DBNull.Value ? null : reader["SportsClub"].ToString(),
                            CompetitionLocation = reader["CompetitionLocation"] == DBNull.Value ? null : reader["CompetitionLocation"].ToString(),
                            CompetitionDateText = reader["CompetitionDateText"] == DBNull.Value ? null : reader["CompetitionDateText"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public static List<KeyValuePair<int, string>> GetParticipants()
        {
            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

            const string sql = @"
SELECT
    p.ParticipantID,
    p.LastName + N' ' + p.FirstName +
    CASE WHEN c.Sportsclub IS NOT NULL THEN N' (' + c.Sportsclub + N')' ELSE N'' END AS FullName
FROM Participants p
LEFT JOIN Participant_Club pc ON pc.ParticipantID = p.ParticipantID
LEFT JOIN Clubs c ON c.ClubID = pc.ClubID
ORDER BY p.LastName, p.FirstName;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(reader["ParticipantID"]),
                            reader["FullName"].ToString()));
                    }
                }
            }

            return items;
        }

        public static CertificateItem GetParticipantData(int participantId)
        {
            const string sql = @"
SELECT TOP 1
    p.ParticipantID,
    p.FirstName,
    p.LastName,
    c.Sportsclub
FROM Participants p
LEFT JOIN Participant_Club pc ON pc.ParticipantID = p.ParticipantID
LEFT JOIN Clubs c ON c.ClubID = pc.ClubID
WHERE p.ParticipantID = @ParticipantID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ParticipantID", participantId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new CertificateItem
                    {
                        ParticipantID = Convert.ToInt32(reader["ParticipantID"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        SportsClub = reader["Sportsclub"] == DBNull.Value ? null : reader["Sportsclub"].ToString()
                    };
                }
            }
        }

        public static void Add(CertificateItem item)
        {
            const string sql = @"
INSERT INTO dbo.Certificates
(
    ParticipantID,
    CompetitionName,
    OrganizerName,
    AgeClass,
    WeightClass,
    PlaceText,
    FirstName,
    LastName,
    SportsClub,
    CompetitionLocation,
    CompetitionDateText
)
VALUES
(
    @ParticipantID,
    @CompetitionName,
    @OrganizerName,
    @AgeClass,
    @WeightClass,
    @PlaceText,
    @FirstName,
    @LastName,
    @SportsClub,
    @CompetitionLocation,
    @CompetitionDateText
);";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ParticipantID", (object)item.ParticipantID ?? DBNull.Value);
                command.Parameters.AddWithValue("@CompetitionName", item.CompetitionName);
                command.Parameters.AddWithValue("@OrganizerName", (object)item.OrganizerName ?? DBNull.Value);
                command.Parameters.AddWithValue("@AgeClass", (object)item.AgeClass ?? DBNull.Value);
                command.Parameters.AddWithValue("@WeightClass", (object)item.WeightClass ?? DBNull.Value);
                command.Parameters.AddWithValue("@PlaceText", item.PlaceText);
                command.Parameters.AddWithValue("@FirstName", item.FirstName);
                command.Parameters.AddWithValue("@LastName", item.LastName);
                command.Parameters.AddWithValue("@SportsClub", (object)item.SportsClub ?? DBNull.Value);
                command.Parameters.AddWithValue("@CompetitionLocation", (object)item.CompetitionLocation ?? DBNull.Value);
                command.Parameters.AddWithValue("@CompetitionDateText", (object)item.CompetitionDateText ?? DBNull.Value);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void Update(CertificateItem item)
        {
            const string sql = @"
UPDATE dbo.Certificates
SET ParticipantID = @ParticipantID,
    CompetitionName = @CompetitionName,
    OrganizerName = @OrganizerName,
    AgeClass = @AgeClass,
    WeightClass = @WeightClass,
    PlaceText = @PlaceText,
    FirstName = @FirstName,
    LastName = @LastName,
    SportsClub = @SportsClub,
    CompetitionLocation = @CompetitionLocation,
    CompetitionDateText = @CompetitionDateText
WHERE CertificateID = @CertificateID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CertificateID", item.CertificateID);
                command.Parameters.AddWithValue("@ParticipantID", (object)item.ParticipantID ?? DBNull.Value);
                command.Parameters.AddWithValue("@CompetitionName", item.CompetitionName);
                command.Parameters.AddWithValue("@OrganizerName", (object)item.OrganizerName ?? DBNull.Value);
                command.Parameters.AddWithValue("@AgeClass", (object)item.AgeClass ?? DBNull.Value);
                command.Parameters.AddWithValue("@WeightClass", (object)item.WeightClass ?? DBNull.Value);
                command.Parameters.AddWithValue("@PlaceText", item.PlaceText);
                command.Parameters.AddWithValue("@FirstName", item.FirstName);
                command.Parameters.AddWithValue("@LastName", item.LastName);
                command.Parameters.AddWithValue("@SportsClub", (object)item.SportsClub ?? DBNull.Value);
                command.Parameters.AddWithValue("@CompetitionLocation", (object)item.CompetitionLocation ?? DBNull.Value);
                command.Parameters.AddWithValue("@CompetitionDateText", (object)item.CompetitionDateText ?? DBNull.Value);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void Delete(int certificateId)
        {
            const string sql = "DELETE FROM dbo.Certificates WHERE CertificateID = @CertificateID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CertificateID", certificateId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}