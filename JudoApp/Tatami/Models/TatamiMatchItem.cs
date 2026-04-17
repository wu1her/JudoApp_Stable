namespace JudoApp.Tatami
{
    public class TatamiMatchItem
    {
        public int MatchesID { get; set; }
        public int TatamiID { get; set; }
        public int TatamiNum { get; set; }

        public string AgeCategory { get; set; }
        public string Gender { get; set; }
        public string WeightCategory { get; set; }

        public string RedFirstName { get; set; }
        public string RedLastName { get; set; }
        public string RedClub { get; set; }

        public string WhiteFirstName { get; set; }
        public string WhiteLastName { get; set; }
        public string WhiteClub { get; set; }

        public string RedFullName
        {
            get { return (RedLastName + " " + RedFirstName).Trim(); }
        }

        public string WhiteFullName
        {
            get { return (WhiteLastName + " " + WhiteFirstName).Trim(); }
        }
    }
}