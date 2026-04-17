using System;

namespace JudoApp.Participants
{
    public class ParticipantItem
    {
        public int ParticipantID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Birthtown { get; set; }
        public string Hometown_num { get; set; }
        public string Hometown_name { get; set; }
        public int? Weight_kg { get; set; }

        public int? ClubID { get; set; }
        public string Sportsclub { get; set; }
    }
}