using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace JudoApp
{
    public static class CompetitionRepository
    {
        public static int? GetTatamiIdByNumber(int tatamiNumber)
        {
            const string sql = @"
SELECT TatamiID
FROM Tatami
WHERE TatamiNum = @TatamiNum;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@TatamiNum", tatamiNumber);
                connection.Open();

                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;

                return Convert.ToInt32(result);
            }
        }

        public static List<MatchDisplayItem> GetMatchesByTatami(int tatamiId)
        {
            List<MatchDisplayItem> items = new List<MatchDisplayItem>();

            const string sql = @"
SELECT
    m.MatchesID,
    m.ParticipantGroupsID,
    m.TatamiID,
    m.WhiteParticipantID,
    m.RedParticipantID,
    m.WinnerParticipantID,
    ISNULL(m.IpponWhite, 0) AS IpponWhite,
    ISNULL(m.WazaariWhite, 0) AS WazaariWhite,
    ISNULL(m.PenaltyWhite, 0) AS PenaltyWhite,
    ISNULL(m.IpponRed, 0) AS IpponRed,
    ISNULL(m.WazaariRed, 0) AS WazaariRed,
    ISNULL(m.PenaltyRed, 0) AS PenaltyRed,
    ISNULL(m.MatchStatus, 'Scheduled') AS MatchStatus,

    pg.GroupName,
    ac.CategoryCode,
    wc.Name AS WeightName,
    pg.Gender,

    pw.FirstName AS WhiteFirstName,
    pw.LastName AS WhiteLastName,
    cw.Sportsclub AS WhiteClub,

    pr.FirstName AS RedFirstName,
    pr.LastName AS RedLastName,
    cr.Sportsclub AS RedClub

FROM Matches m
LEFT JOIN ParticipantGroups pg ON pg.ParticipantGroupsID = m.ParticipantGroupsID
LEFT JOIN AgeCategories ac ON ac.AgeCategoryID = pg.AgeCategoryID
LEFT JOIN WeightCategories wc ON wc.WeightID = pg.WeightID

LEFT JOIN Participants pw ON pw.ParticipantID = m.WhiteParticipantID
LEFT JOIN Participant_Club pcw ON pcw.ParticipantID = pw.ParticipantID
LEFT JOIN Clubs cw ON cw.ClubID = pcw.ClubID

LEFT JOIN Participants pr ON pr.ParticipantID = m.RedParticipantID
LEFT JOIN Participant_Club pcr ON pcr.ParticipantID = pr.ParticipantID
LEFT JOIN Clubs cr ON cr.ClubID = pcr.ClubID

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
                        string age = reader["CategoryCode"] == DBNull.Value ? "" : reader["CategoryCode"].ToString();
                        string gender = reader["Gender"] == DBNull.Value ? "" : reader["Gender"].ToString();
                        string weight = reader["WeightName"] == DBNull.Value ? "" : reader["WeightName"].ToString();

                        string groupDisplay = string.Format("{0} - {1} - {2}", age, gender, weight).Trim(' ', '-');

                        string whiteName = string.Format("{0} {1}",
                            reader["WhiteLastName"] == DBNull.Value ? "" : reader["WhiteLastName"].ToString(),
                            reader["WhiteFirstName"] == DBNull.Value ? "" : reader["WhiteFirstName"].ToString()).Trim();

                        string redName = string.Format("{0} {1}",
                            reader["RedLastName"] == DBNull.Value ? "" : reader["RedLastName"].ToString(),
                            reader["RedFirstName"] == DBNull.Value ? "" : reader["RedFirstName"].ToString()).Trim();

                        string whiteClub = reader["WhiteClub"] == DBNull.Value ? "" : reader["WhiteClub"].ToString();
                        string redClub = reader["RedClub"] == DBNull.Value ? "" : reader["RedClub"].ToString();

                        items.Add(new MatchDisplayItem
                        {
                            MatchesID = Convert.ToInt32(reader["MatchesID"]),
                            ParticipantGroupsID = Convert.ToInt32(reader["ParticipantGroupsID"]),
                            TatamiID = Convert.ToInt32(reader["TatamiID"]),
                            GroupDisplay = groupDisplay,
                            WhiteParticipantID = Convert.ToInt32(reader["WhiteParticipantID"]),
                            RedParticipantID = Convert.ToInt32(reader["RedParticipantID"]),
                            WinnerParticipantID = reader["WinnerParticipantID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["WinnerParticipantID"]),
                            WhiteDisplay = string.IsNullOrWhiteSpace(whiteClub) ? whiteName : whiteName + "\n(" + whiteClub + ")",
                            RedDisplay = string.IsNullOrWhiteSpace(redClub) ? redName : redName + "\n(" + redClub + ")",
                            IpponWhite = Convert.ToInt32(reader["IpponWhite"]),
                            WazaariWhite = Convert.ToInt32(reader["WazaariWhite"]),
                            PenaltyWhite = Convert.ToInt32(reader["PenaltyWhite"]),
                            IpponRed = Convert.ToInt32(reader["IpponRed"]),
                            WazaariRed = Convert.ToInt32(reader["WazaariRed"]),
                            PenaltyRed = Convert.ToInt32(reader["PenaltyRed"]),
                            MatchStatus = reader["MatchStatus"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public static void SaveMatchResult(MatchDisplayItem match)
        {
            const string sql = @"
UPDATE Matches
SET WinnerParticipantID = @WinnerParticipantID,
    IpponWhite = @IpponWhite,
    WazaariWhite = @WazaariWhite,
    PenaltyWhite = @PenaltyWhite,
    IpponRed = @IpponRed,
    WazaariRed = @WazaariRed,
    PenaltyRed = @PenaltyRed,
    MatchStatus = @MatchStatus
WHERE MatchesID = @MatchesID;";

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@MatchesID", match.MatchesID);
                command.Parameters.AddWithValue("@WinnerParticipantID", (object)match.WinnerParticipantID ?? DBNull.Value);
                command.Parameters.AddWithValue("@IpponWhite", match.IpponWhite);
                command.Parameters.AddWithValue("@WazaariWhite", match.WazaariWhite);
                command.Parameters.AddWithValue("@PenaltyWhite", match.PenaltyWhite);
                command.Parameters.AddWithValue("@IpponRed", match.IpponRed);
                command.Parameters.AddWithValue("@WazaariRed", match.WazaariRed);
                command.Parameters.AddWithValue("@PenaltyRed", match.PenaltyRed);
                command.Parameters.AddWithValue("@MatchStatus", match.MatchStatus ?? "Completed");

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static int? DetermineWinner(MatchDisplayItem match)
        {
            if (match.IpponWhite > 0 && match.IpponRed == 0)
                return match.WhiteParticipantID;

            if (match.IpponRed > 0 && match.IpponWhite == 0)
                return match.RedParticipantID;

            if (match.WazaariWhite > match.WazaariRed)
                return match.WhiteParticipantID;

            if (match.WazaariRed > match.WazaariWhite)
                return match.RedParticipantID;

            if (match.PenaltyWhite < match.PenaltyRed)
                return match.WhiteParticipantID;

            if (match.PenaltyRed < match.PenaltyWhite)
                return match.RedParticipantID;

            return null;
        }
    }
}