using System.Collections.Generic;
using static Models.IGDBModel_API_Result;

namespace Models
{

    public class IGDBModelReady
    {
            public int Id { get; set; }
            public string Name { get; set; }    
            public string Cover { get; set; }
            public string Story { get; set; }
            public string Summary { get; set; }

        public List<IGDBModel_API_Result.Genres> Generos { get; set; }
        public List<IGDBModel_API_Result.Videos> Videos { get; set; }
        public List<IGDBModel_API_Result.ScreenShots> ScreenShots { get; set; }
        public List<IGDBModel_API_Result.PlatForms> PlatForms { get; set; }
        public List<IGDBModel_API_Result.ArtWorks> ArtWork { get; set; }
        public List<IGDBModel_API_Result.ArtWorks> WebSites { get; set; }
    }
}