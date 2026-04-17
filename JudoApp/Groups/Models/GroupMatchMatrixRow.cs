using System.Collections.Generic;

namespace JudoApp.Groups
{
    public class GroupMatchMatrixRow
    {
        public string ParticipantName { get; set; }

        public List<string> Cells { get; set; } = new List<string>();
    }
}