using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace JudoApp.Groups
{
    public static class GroupRepository
    {
        public static List<GroupItem> GetAll()
        {
            List<GroupItem> items = new List<GroupItem>();

            string sql = @"
SELECT
    pg.ParticipantGroupsID,
    pg.AgeCategoryID,
    ac.CategoryCode,
    pg.WeightID,
    wc.Name AS WeightName,
    pg.TatamiID,
    CAST(t.TatamiNum AS NVARCHAR(10)) AS TatamiNum,
    pg.Gender,
    pg.GroupName,
    ISNULL(pg.IsFinished, 0) AS IsFinished
FROM ParticipantGroups pg
LEFT JOIN AgeCategories ac ON ac.AgeCategoryID = pg.AgeCategoryID
LEFT JOIN WeightCategories wc ON wc.WeightID = pg.WeightID
LEFT JOIN Tatami t ON t.TatamiID = pg.TatamiID
ORDER BY ac.CategoryCode, pg.Gender, wc.Name, pg.ParticipantGroupsID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new GroupItem
                        {
                            ParticipantGroupsID = Convert.ToInt32(reader["ParticipantGroupsID"]),
                            AgeCategoryID = reader["AgeCategoryID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["AgeCategoryID"]),
                            AgeCategoryName = reader["CategoryCode"] == DBNull.Value ? null : reader["CategoryCode"].ToString(),
                            WeightID = reader["WeightID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["WeightID"]),
                            WeightCategoryName = reader["WeightName"] == DBNull.Value ? null : reader["WeightName"].ToString(),
                            TatamiID = reader["TatamiID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["TatamiID"]),
                            TatamiName = reader["TatamiNum"] == DBNull.Value ? null : "Татами " + reader["TatamiNum"].ToString(),
                            Gender = reader["Gender"] == DBNull.Value ? null : reader["Gender"].ToString(),
                            GroupName = reader["GroupName"] == DBNull.Value ? null : reader["GroupName"].ToString(),
                            IsFinished = Convert.ToBoolean(reader["IsFinished"])
                        });
                    }
                }
            }

            return items;
        }

        public static List<GroupParticipantItem> GetParticipantsByGroup(int participantGroupsId)
        {
            List<GroupParticipantItem> items = new List<GroupParticipantItem>();

            string sql = @"
SELECT
    p.ParticipantID,
    p.FirstName,
    p.LastName,
    c.Sportsclub
FROM GroupParticipants gp
INNER JOIN Participants p ON p.ParticipantID = gp.ParticipantID
LEFT JOIN Participant_Club pc ON pc.ParticipantID = p.ParticipantID
LEFT JOIN Clubs c ON c.ClubID = pc.ClubID
WHERE gp.ParticipantGroupsID = @ParticipantGroupsID
ORDER BY p.LastName, p.FirstName;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new GroupParticipantItem
                        {
                            ParticipantID = Convert.ToInt32(reader["ParticipantID"]),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            SportsClub = reader["Sportsclub"] == DBNull.Value ? null : reader["Sportsclub"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public static List<GroupParticipantItem> GetParticipantsNotInGroup(int participantGroupsId)
        {
            List<GroupParticipantItem> items = new List<GroupParticipantItem>();

            string sql = @"
SELECT
    p.ParticipantID,
    p.FirstName,
    p.LastName,
    c.Sportsclub
FROM Participants p
LEFT JOIN Participant_Club pc ON pc.ParticipantID = p.ParticipantID
LEFT JOIN Clubs c ON c.ClubID = pc.ClubID
WHERE p.ParticipantID NOT IN
(
    SELECT ParticipantID
    FROM GroupParticipants
    WHERE ParticipantGroupsID = @ParticipantGroupsID
)
ORDER BY p.LastName, p.FirstName;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new GroupParticipantItem
                        {
                            ParticipantID = Convert.ToInt32(reader["ParticipantID"]),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            SportsClub = reader["Sportsclub"] == DBNull.Value ? null : reader["Sportsclub"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public static void AddParticipantToGroup(int participantGroupsId, int participantId)
        {
            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(@"
INSERT INTO GroupParticipants (ParticipantGroupsID, ParticipantID)
VALUES (@ParticipantGroupsID, @ParticipantID);", connection))
            {
                command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                command.Parameters.AddWithValue("@ParticipantID", participantId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void RemoveParticipantFromGroup(int participantGroupsId, int participantId)
        {
            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (SqlCommand command = new SqlCommand(@"
DELETE FROM GroupParticipants
WHERE ParticipantGroupsID = @ParticipantGroupsID
  AND ParticipantID = @ParticipantID;", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                        command.Parameters.AddWithValue("@ParticipantID", participantId);
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(@"
DELETE FROM Matches
WHERE ParticipantGroupsID = @ParticipantGroupsID
  AND (WhiteParticipantID = @ParticipantID OR RedParticipantID = @ParticipantID OR WinnerParticipantID = @ParticipantID);", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                        command.Parameters.AddWithValue("@ParticipantID", participantId);
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(@"
DELETE FROM GroupResults
WHERE ParticipantGroupsID = @ParticipantGroupsID
  AND ParticipantID = @ParticipantID;", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                        command.Parameters.AddWithValue("@ParticipantID", participantId);
                        command.ExecuteNonQuery();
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

        public static List<GroupMatchMatrixRow> GetMatchMatrix(int participantGroupsId)
        {
            List<GroupParticipantItem> participants = GetParticipantsByGroup(participantGroupsId);

            var matches = new Dictionary<string, string>();

            string sql = @"
SELECT
    WhiteParticipantID,
    RedParticipantID,
    WinnerParticipantID,
    ISNULL(MatchStatus, 'Scheduled') AS MatchStatus
FROM Matches
WHERE ParticipantGroupsID = @ParticipantGroupsID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ParticipantGroupsID", participantGroupsId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int whiteId = Convert.ToInt32(reader["WhiteParticipantID"]);
                        int redId = Convert.ToInt32(reader["RedParticipantID"]);
                        string status = reader["MatchStatus"].ToString();

                        int? winnerId = reader["WinnerParticipantID"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["WinnerParticipantID"]);

                        string cellText = "-";

                        if (status == "Completed")
                        {
                            if (winnerId == whiteId)
                                cellText = "W";
                            else if (winnerId == redId)
                                cellText = "L";
                            else
                                cellText = "=";
                        }
                        else
                        {
                            cellText = "...";
                        }

                        matches[whiteId + "_" + redId] = cellText;

                        string reverse = cellText == "W" ? "L"
                                       : cellText == "L" ? "W"
                                       : cellText;

                        matches[redId + "_" + whiteId] = reverse;
                    }
                }
            }

            List<GroupMatchMatrixRow> rows = new List<GroupMatchMatrixRow>();

            foreach (var rowParticipant in participants)
            {
                GroupMatchMatrixRow row = new GroupMatchMatrixRow
                {
                    ParticipantName = rowParticipant.FullName
                };

                foreach (var colParticipant in participants)
                {
                    if (rowParticipant.ParticipantID == colParticipant.ParticipantID)
                    {
                        row.Cells.Add("X");
                    }
                    else
                    {
                        string key = rowParticipant.ParticipantID + "_" + colParticipant.ParticipantID;
                        row.Cells.Add(matches.ContainsKey(key) ? matches[key] : "");
                    }
                }

                rows.Add(row);
            }

            return rows;
        }

        public static List<GroupItem> FilterGroups(
            List<GroupItem> groups,
            string searchText,
            string ageCategory,
            string gender,
            string weightCategory)
        {
            IEnumerable<GroupItem> query = groups;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string s = searchText.Trim().ToLower();
                query = query.Where(g =>
                    (!string.IsNullOrWhiteSpace(g.GroupName) && g.GroupName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(g.AgeCategoryName) && g.AgeCategoryName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(g.WeightCategoryName) && g.WeightCategoryName.ToLower().Contains(s)) ||
                    (!string.IsNullOrWhiteSpace(g.Gender) && g.Gender.ToLower().Contains(s)));
            }

            if (!string.IsNullOrWhiteSpace(ageCategory) && ageCategory != "Все")
                query = query.Where(g => g.AgeCategoryName == ageCategory);

            if (!string.IsNullOrWhiteSpace(gender) && gender != "Все")
                query = query.Where(g => g.Gender == gender);

            if (!string.IsNullOrWhiteSpace(weightCategory) && weightCategory != "Все")
                query = query.Where(g => g.WeightCategoryName == weightCategory);

            return query.ToList();
        }

        public static List<KeyValuePair<int, string>> GetAgeCategories()
        {
            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

            string sql = @"
SELECT AgeCategoryID, CategoryCode
FROM AgeCategories
ORDER BY MinAge, MaxAge;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(reader["AgeCategoryID"]),
                            reader["CategoryCode"].ToString()));
                    }
                }
            }

            return items;
        }

        public static List<KeyValuePair<int, string>> GetWeightCategories()
        {
            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

            string sql = @"
SELECT WeightID, Name
FROM WeightCategories
ORDER BY Gender, MinWeight, MaxWeight;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(reader["WeightID"]),
                            reader["Name"].ToString()));
                    }
                }
            }

            return items;
        }

        public static List<KeyValuePair<int, string>> GetTatami()
        {
            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

            string sql = @"
SELECT TatamiID, TatamiNum
FROM Tatami
ORDER BY TatamiNum;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new KeyValuePair<int, string>(
                            Convert.ToInt32(reader["TatamiID"]),
                            "Татами " + reader["TatamiNum"].ToString()));
                    }
                }
            }

            return items;
        }

        public static int Add(GroupItem item)
        {
            string sql = @"
INSERT INTO ParticipantGroups
(
    AgeCategoryID,
    WeightID,
    TatamiID,
    Gender,
    GroupName,
    IsFinished
)
OUTPUT INSERTED.ParticipantGroupsID
VALUES
(
    @AgeCategoryID,
    @WeightID,
    @TatamiID,
    @Gender,
    @GroupName,
    @IsFinished
);";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@AgeCategoryID", (object)item.AgeCategoryID ?? DBNull.Value);
                command.Parameters.AddWithValue("@WeightID", (object)item.WeightID ?? DBNull.Value);
                command.Parameters.AddWithValue("@TatamiID", (object)item.TatamiID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Gender", item.Gender);
                command.Parameters.AddWithValue("@GroupName", item.GroupName);
                command.Parameters.AddWithValue("@IsFinished", item.IsFinished);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static void Update(GroupItem item)
        {
            string sql = @"
UPDATE ParticipantGroups
SET AgeCategoryID = @AgeCategoryID,
    WeightID = @WeightID,
    TatamiID = @TatamiID,
    Gender = @Gender,
    GroupName = @GroupName,
    IsFinished = @IsFinished
WHERE ParticipantGroupsID = @ParticipantGroupsID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ParticipantGroupsID", item.ParticipantGroupsID);
                command.Parameters.AddWithValue("@AgeCategoryID", (object)item.AgeCategoryID ?? DBNull.Value);
                command.Parameters.AddWithValue("@WeightID", (object)item.WeightID ?? DBNull.Value);
                command.Parameters.AddWithValue("@TatamiID", (object)item.TatamiID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Gender", item.Gender);
                command.Parameters.AddWithValue("@GroupName", item.GroupName);
                command.Parameters.AddWithValue("@IsFinished", item.IsFinished);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}