using System.Collections.Generic;

namespace Models
{


    public class IGDBModel_API_Result
    {
        public int id { get; set; }
        public int cover { get; set; }
        public string name { get; set; }
        public string summary { get; set; }
        public string storyline { get; set; }
        public List<int> websites { get; set; }
        public List<int> artworks { get; set; }
        public List<int> genres { get; set; }
        public List<int> screenshots { get; set; }
        public List<int> videos { get; set; }
        public List<int> platforms { get; set; }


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