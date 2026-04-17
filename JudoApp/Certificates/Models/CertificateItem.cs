namespace JudoApp.Certificates
{
    public class CertificateItem
    {
        public int CertificateID { get; set; }

        public int? ParticipantID { get; set; }

        public string CompetitionName { get; set; }
        public string OrganizerName { get; set; }

        public string AgeClass { get; set; }
        public string WeightClass { get; set; }

        public string PlaceText { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string SportsClub { get; set; }

        public string CompetitionLocation { get; set; }
        public string CompetitionDateText { get; set; }
    }
}