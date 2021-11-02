using static Models.IGDBModel_API_Result;

namespace Models
{
    public class IGDBVisualization{

        public int id { get; set; }
        public string summary { get; set; }
        public string name { get; set; }
        public Cover cover { get; set; }
    }
}