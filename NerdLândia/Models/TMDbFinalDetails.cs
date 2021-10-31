namespace Models
{
    public struct TMDbFinalDetails{
        public Videos videos { get; set; }
        public Wallpapers Wallpapers { get; set; }

        public TMDbDetails Infos { get; set; }
        
        public int Id { get; set; }
    }
    
}