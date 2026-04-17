namespace JudoApp.Groups
{
    public class GroupParticipantItem
    {
        public int ParticipantID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SportsClub { get; set; }

        public string FullName
        {
            get { return (LastName + " " + FirstName).Trim(); }
        }
    }
}