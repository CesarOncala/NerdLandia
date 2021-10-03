using System.Collections.Generic;

namespace Models
{
    public class IGDBModel_API_Result
    {
          public int id { get; set; }
        public List<int> artworks { get; set; }

        public string storyline { get; set; }
        public Cover cover { get; set; }
        public List<IGDBModel_API_Result.Genres> genres { get; set; }
        public List<int> involved_companies { get; set; }
        public string name { get; set; }
        public List<int> platforms { get; set; }
        public List<IGDBModel_API_Result.ScreenShots> screenshots { get; set; }
        public string summary { get; set; }
        public List<IGDBModel_API_Result.Videos> videos { get; set; }
        public List<int> websites { get; set; }

        public class Cover {
            public int id { get; set; }
            public string url { get; set; }
        }

        public class WebSites
        {
            public Enums.IGDB_WebSiteCategory category { get; set; }
            public string url { get; set; }
        }

        public class ArtWorks
        {
            public string url { get; set; }
            public string image_id { get; set; }

        }

        public class Genres
        {
            public int id { get; set; }
            public string name { get; set; }
        }

        public class Videos
        {
            public string name { get; set; }
            public string video_id { get; set; }
        }

        public class ScreenShots
        {
            public string image_id { get; set; }
            public string url { get; set; }

        }

        public class PlatForms
        {
            public string name { get; set; }
            public string url { get; set; }

            public Enums.IGDB_Categorys category { get; set; }
        }

    }
}