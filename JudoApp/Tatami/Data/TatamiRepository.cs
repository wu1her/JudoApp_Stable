using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace JudoApp.Tatami
{
    public static class TatamiRepository
    {
        public static List<TatamiTableItem> GetTatamiTables()
        {
            List<TatamiTableItem> items = new List<TatamiTableItem>();

            string sql = @"
SELECT DISTINCT
    t.TatamiID,
    t.TatamiNum
FROM Tatami t
LEFT JOIN Matches m ON m.TatamiID = t.TatamiID
ORDER BY t.TatamiNum;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new TatamiTableItem
                        {
                            TatamiID = Convert.ToInt32(reader["TatamiID"]),
                            TatamiNum = Convert.ToInt32(reader["TatamiNum"])
                        });
                    }
                }
            }

            return items;
        }

        public static int AddTatami(int tatamiNum)
        {
            const string checkSql = @"
SELECT COUNT(*)
FROM Tatami
WHERE TatamiNum = @TatamiNum;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();

                using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@TatamiNum", tatamiNum);
                    int exists = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (exists > 0)
                        throw new InvalidOperationException("Татами с таким номером уже существует.");
                }

                int newTatamiId;
                using (SqlCommand idCommand = new SqlCommand(
                           "SELECT ISNULL(MAX(TatamiID), 0) + 1 FROM Tatami;",
                           connection))
                {
                    newTatamiId = Convert.ToInt32(idCommand.ExecuteScalar());
                }

                using (SqlCommand insertCommand = new SqlCommand(@"
INSERT INTO Tatami (TatamiID, TatamiNum)
VALUES (@TatamiID, @TatamiNum);", connection))
                {
                    insertCommand.Parameters.AddWithValue("@TatamiID", newTatamiId);
                    insertCommand.Parameters.AddWithValue("@TatamiNum", tatamiNum);
                    insertCommand.ExecuteNonQuery();
                }

                return newTatamiId;
            }
        }

        public static List<TatamiMatchItem> GetMatchesByTatami(int tatamiId)
        {
            List<TatamiMatchItem> items = new List<TatamiMatchItem>();

            string sql = @"
SELECT
    m.MatchesID,
    m.TatamiID,
    t.TatamiNum,

    ac.CategoryCode AS AgeCategory,
    pg.Gender,
    wc.Name AS WeightCategory,

    pr.FirstName AS RedFirstName,
    pr.LastName AS RedLastName,
    cr.Sportsclub AS RedClub,

    pw.FirstName AS WhiteFirstName,
    pw.LastName AS WhiteLastName,
    cw.Sportsclub AS WhiteClub

FROM Matches m
LEFT JOIN Tatami t ON t.TatamiID = m.TatamiID
LEFT JOIN ParticipantGroups pg ON pg.ParticipantGroupsID = m.ParticipantGroupsID
LEFT JOIN AgeCategories ac ON ac.AgeCategoryID = pg.AgeCategoryID
LEFT JOIN WeightCategories wc ON wc.WeightID = pg.WeightID

LEFT JOIN Participants pr ON pr.ParticipantID = m.RedParticipantID
LEFT JOIN Participant_Club pcr ON pcr.ParticipantID = pr.ParticipantID
LEFT JOIN Clubs cr ON cr.ClubID = pcr.ClubID

LEFT JOIN Participants pw ON pw.ParticipantID = m.WhiteParticipantID
LEFT JOIN Participant_Club pcw ON pcw.ParticipantID = pw.ParticipantID
LEFT JOIN Clubs cw ON cw.ClubID = pcw.ClubID

WHERE m.TatamiID = @TatamiID
ORDER BY ISNULL(m.MatchNumber, 999999), m.MatchesID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@TatamiID", tatamiId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new TatamiMatchItem
                        {
                            MatchesID = Convert.ToInt32(reader["MatchesID"]),
                            TatamiID = Convert.ToInt32(reader["TatamiID"]),
                            TatamiNum = Convert.ToInt32(reader["TatamiNum"]),

                            AgeCategory = reader["AgeCategory"] == DBNull.Value ? null : reader["AgeCategory"].ToString(),
                            Gender = reader["Gender"] == DBNull.Value ? null : reader["Gender"].ToString(),
                            WeightCategory = reader["WeightCategory"] == DBNull.Value ? null : reader["WeightCategory"].ToString(),

                            RedFirstName = reader["RedFirstName"] == DBNull.Value ? null : reader["RedFirstName"].ToString(),
                            RedLastName = reader["RedLastName"] == DBNull.Value ? null : reader["RedLastName"].ToString(),
                            RedClub = reader["RedClub"] == DBNull.Value ? null : reader["RedClub"].ToString(),

                            WhiteFirstName = reader["WhiteFirstName"] == DBNull.Value ? null : reader["WhiteFirstName"].ToString(),
                            WhiteLastName = reader["WhiteLastName"] == DBNull.Value ? null : reader["WhiteLastName"].ToString(),
                            WhiteClub = reader["WhiteClub"] == DBNull.Value ? null : reader["WhiteClub"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public static List<TatamiMatchItem> FilterMatches(
            List<TatamiMatchItem> matches,
            string searchText,
            string ageCategory,
            string gender,
            string weightCategory)
        {
            IEnumerable<TatamiMatchItem> query = matches;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string s = searchText.Trim().ToLower();

                query = query.Where(m =>
                    (!string.IsNullOrWhiteSpace(m.RedFirstName) && m.RedFirstName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.RedLastName) && m.RedLastName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.RedClub) && m.RedClub.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.WhiteFirstName) && m.WhiteFirstName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.WhiteLastName) && m.WhiteLastName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.WhiteClub) && m.WhiteClub.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.AgeCategory) && m.AgeCategory.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.WeightCategory) && m.WeightCategory.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(m.Gender) && m.Gender.ToLower().Contains(s)));
            }

            if (!string.IsNullOrWhiteSpace(ageCategory) && ageCategory != "Все")
                query = query.Where(m => m.AgeCategory == ageCategory);

            if (!string.IsNullOrWhiteSpace(gender) && gender != "Все")
                query = query.Where(m => m.Gender == gender);

            if (!string.IsNullOrWhiteSpace(weightCategory) && weightCategory != "Все")
                query = query.Where(m => m.WeightCategory == weightCategory);

            return query.ToList();
        }
    }
}