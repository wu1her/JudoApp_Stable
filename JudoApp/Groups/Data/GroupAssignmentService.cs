using System;
using System.Data.SqlClient;
using JudoApp.Participants;

namespace JudoApp.Groups
{
    public static class GroupAssignmentService
    {
        private static readonly DateTime CompetitionDate = new DateTime(2017, 12, 22);

        public static void AssignParticipantToGroup(ParticipantItem participant)
        {
            if (participant == null)
                throw new ArgumentNullException(nameof(participant));

            if (string.IsNullOrWhiteSpace(participant.Gender))
                return;

            if (!participant.Weight_kg.HasValue)
                return;

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    int age = CalculateAgeOnCompetitionDate(participant.BirthDate, CompetitionDate);

                    int? ageCategoryId = GetAgeCategoryId(connection, transaction, age);
                    if (!ageCategoryId.HasValue)
                    {
                        transaction.Commit();
                        return;
                    }

                    int weightId = GetOrCreateWeightCategoryId(
                        connection,
                        transaction,
                        participant.Gender,
                        participant.Weight_kg.Value);

                    int? existingGroupId = FindExistingGroup(
                        connection,
                        transaction,
                        ageCategoryId.Value,
                        weightId,
                        participant.Gender);

                    int groupId;
                    if (existingGroupId.HasValue)
                    {
                        groupId = existingGroupId.Value;
                    }
                    else
                    {
                        groupId = CreateNewGroup(
                            connection,
                            transaction,
                            ageCategoryId.Value,
                            weightId,
                            participant.Gender);
                    }

                    if (!IsParticipantAlreadyInGroup(connection, transaction, participant.ParticipantID, groupId))
                    {
                        AddParticipantToGroup(connection, transaction, participant.ParticipantID, groupId);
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

        public static void ReassignParticipantToGroup(ParticipantItem participant)
        {
            if (participant == null)
                throw new ArgumentNullException(nameof(participant));

            using (SqlConnection connection = DatabaseHelper.CreateConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (SqlCommand deleteGp = new SqlCommand(
                               "DELETE FROM GroupParticipants WHERE ParticipantID = @ParticipantID;",
                               connection, transaction))
                    {
                        deleteGp.Parameters.AddWithValue("@ParticipantID", participant.ParticipantID);
                        deleteGp.ExecuteNonQuery();
                    }

                    using (SqlCommand deleteMatches = new SqlCommand(
                               "DELETE FROM Matches WHERE WhiteParticipantID = @ParticipantID OR RedParticipantID = @ParticipantID OR WinnerParticipantID = @ParticipantID;",
                               connection, transaction))
                    {
                        deleteMatches.Parameters.AddWithValue("@ParticipantID", participant.ParticipantID);
                        deleteMatches.ExecuteNonQuery();
                    }

                    using (SqlCommand deleteResults = new SqlCommand(
                               "DELETE FROM GroupResults WHERE ParticipantID = @ParticipantID;",
                               connection, transaction))
                    {
                        deleteResults.Parameters.AddWithValue("@ParticipantID", participant.ParticipantID);
                        deleteResults.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            AssignParticipantToGroup(participant);
        }

        private static int CalculateAgeOnCompetitionDate(DateTime birthDate, DateTime competitionDate)
        {
            int age = competitionDate.Year - birthDate.Year;

            if (birthDate.Date > competitionDate.AddYears(-age))
                age--;

            return age;
        }

        private static int? GetAgeCategoryId(SqlConnection connection, SqlTransaction transaction, int age)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT TOP 1 AgeCategoryID
FROM AgeCategories
WHERE @Age BETWEEN MinAge AND MaxAge
ORDER BY AgeCategoryID;", connection, transaction))
            {
                command.Parameters.AddWithValue("@Age", age);

                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;

                return Convert.ToInt32(result);
            }
        }

        private static int GetOrCreateWeightCategoryId(SqlConnection connection, SqlTransaction transaction, string gender, int weightKg)
        {
            int? existingId = GetWeightCategoryId(connection, transaction, gender, weightKg);
            if (existingId.HasValue)
                return existingId.Value;

            // Интервал 3 кг
            int minWeight = (weightKg / 3) * 3;
            if (weightKg % 3 == 0)
                minWeight -= 3;

            if (minWeight < 0)
                minWeight = 0;

            int maxWeight = minWeight + 3;

            string name = minWeight + "-" + maxWeight + " kg";

            int nextWeightId;
            using (SqlCommand idCommand = new SqlCommand(@"
SELECT ISNULL(MAX(WeightID), 0) + 1
FROM WeightCategories;", connection, transaction))
            {
                nextWeightId = Convert.ToInt32(idCommand.ExecuteScalar());
            }

            using (SqlCommand insertCommand = new SqlCommand(@"
INSERT INTO WeightCategories (WeightID, Gender, MinWeight, MaxWeight, Name)
VALUES (@WeightID, @Gender, @MinWeight, @MaxWeight, @Name);", connection, transaction))
            {
                insertCommand.Parameters.AddWithValue("@WeightID", nextWeightId);
                insertCommand.Parameters.AddWithValue("@Gender", gender);
                insertCommand.Parameters.AddWithValue("@MinWeight", minWeight);
                insertCommand.Parameters.AddWithValue("@MaxWeight", maxWeight);
                insertCommand.Parameters.AddWithValue("@Name", name);

                insertCommand.ExecuteNonQuery();
            }

            return nextWeightId;
        }

        private static int? GetWeightCategoryId(SqlConnection connection, SqlTransaction transaction, string gender, int weightKg)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT TOP 1 WeightID
FROM WeightCategories
WHERE Gender = @Gender
  AND @Weight > MinWeight
  AND @Weight <= MaxWeight
ORDER BY WeightID;", connection, transaction))
            {
                command.Parameters.AddWithValue("@Gender", gender);
                command.Parameters.AddWithValue("@Weight", weightKg);

                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;

                return Convert.ToInt32(result);
            }
        }

        private static int? FindExistingGroup(SqlConnection connection, SqlTransaction transaction, int ageCategoryId, int weightId, string gender)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT TOP 1 pg.ParticipantGroupsID
FROM ParticipantGroups pg
LEFT JOIN GroupParticipants gp ON gp.ParticipantGroupsID = pg.ParticipantGroupsID
WHERE pg.AgeCategoryID = @AgeCategoryID
  AND pg.WeightID = @WeightID
  AND pg.Gender = @Gender
  AND ISNULL(pg.IsFinished, 0) = 0
GROUP BY pg.ParticipantGroupsID
HAVING COUNT(gp.ParticipantID) < 8
ORDER BY pg.ParticipantGroupsID;", connection, transaction))
            {
                command.Parameters.AddWithValue("@AgeCategoryID", ageCategoryId);
                command.Parameters.AddWithValue("@WeightID", weightId);
                command.Parameters.AddWithValue("@Gender", gender);

                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;

                return Convert.ToInt32(result);
            }
        }

        private static int CreateNewGroup(SqlConnection connection, SqlTransaction transaction, int ageCategoryId, int weightId, string gender)
        {
            string groupName = BuildGroupName(connection, transaction, ageCategoryId, weightId, gender);

            using (SqlCommand command = new SqlCommand(@"
INSERT INTO ParticipantGroups (AgeCategoryID, WeightID, TatamiID, Gender, GroupName, IsFinished)
OUTPUT INSERTED.ParticipantGroupsID
VALUES (@AgeCategoryID, @WeightID, NULL, @Gender, @GroupName, 0);", connection, transaction))
            {
                command.Parameters.AddWithValue("@AgeCategoryID", ageCategoryId);
                command.Parameters.AddWithValue("@WeightID", weightId);
                command.Parameters.AddWithValue("@Gender", gender);
                command.Parameters.AddWithValue("@GroupName", groupName);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static string BuildGroupName(SqlConnection connection, SqlTransaction transaction, int ageCategoryId, int weightId, string gender)
        {
            string ageCode = "";
            string weightName = "";

            using (SqlCommand ageCmd = new SqlCommand(
                       "SELECT CategoryCode FROM AgeCategories WHERE AgeCategoryID = @AgeCategoryID;",
                       connection, transaction))
            {
                ageCmd.Parameters.AddWithValue("@AgeCategoryID", ageCategoryId);
                object result = ageCmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    ageCode = result.ToString();
            }

            using (SqlCommand weightCmd = new SqlCommand(
                       "SELECT Name FROM WeightCategories WHERE WeightID = @WeightID;",
                       connection, transaction))
            {
                weightCmd.Parameters.AddWithValue("@WeightID", weightId);
                object result = weightCmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    weightName = result.ToString();
            }

            return string.Format("{0} - {1} - {2}", ageCode, gender, weightName);
        }

        private static bool IsParticipantAlreadyInGroup(SqlConnection connection, SqlTransaction transaction, int participantId, int groupId)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT COUNT(*)
FROM GroupParticipants
WHERE ParticipantID = @ParticipantID
  AND ParticipantGroupsID = @ParticipantGroupsID;", connection, transaction))
            {
                command.Parameters.AddWithValue("@ParticipantID", participantId);
                command.Parameters.AddWithValue("@ParticipantGroupsID", groupId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static void AddParticipantToGroup(SqlConnection connection, SqlTransaction transaction, int participantId, int groupId)
        {
            using (SqlCommand command = new SqlCommand(@"
INSERT INTO GroupParticipants (ParticipantGroupsID, ParticipantID)
VALUES (@ParticipantGroupsID, @ParticipantID);", connection, transaction))
            {
                command.Parameters.AddWithValue("@ParticipantGroupsID", groupId);
                command.Parameters.AddWithValue("@ParticipantID", participantId);
                command.ExecuteNonQuery();
            }
        }
    }
}