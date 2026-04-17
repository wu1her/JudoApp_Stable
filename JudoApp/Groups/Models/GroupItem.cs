namespace JudoApp.Groups
{
    public class GroupItem
    {
        public int ParticipantGroupsID { get; set; }

        public int? AgeCategoryID { get; set; }
        public string AgeCategoryName { get; set; }

        public int? WeightID { get; set; }
        public string WeightCategoryName { get; set; }

        public int? TatamiID { get; set; }
        public string TatamiName { get; set; }

        public string Gender { get; set; }
        public string GroupName { get; set; }
        public bool IsFinished { get; set; }

        public string DisplayName
        {
            get
            {
                string left = string.IsNullOrWhiteSpace(GroupName) ? "Группа" : GroupName;
                string age = string.IsNullOrWhiteSpace(AgeCategoryName) ? "-" : AgeCategoryName;
                string gender = string.IsNullOrWhiteSpace(Gender) ? "-" : Gender;
                string weight = string.IsNullOrWhiteSpace(WeightCategoryName) ? "-" : WeightCategoryName;

                return left + " | " + age + " | " + gender + " | " + weight;
            }
        }
    }
}