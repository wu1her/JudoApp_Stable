namespace JudoApp.Tatami
{
    public class TatamiTableItem
    {
        public int TatamiID { get; set; }
        public int TatamiNum { get; set; }

        public string DisplayName
        {
            get { return "Татами " + TatamiNum; }
        }
    }
}