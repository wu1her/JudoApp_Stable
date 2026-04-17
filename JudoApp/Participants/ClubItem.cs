namespace JudoApp.Participants
{
    public class ClubItem
    {
        public int ClubID { get; set; }
        public string Sportsclub { get; set; }

        public override string ToString()
        {
            return Sportsclub;
        }
    }
}