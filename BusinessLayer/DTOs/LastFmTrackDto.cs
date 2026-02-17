namespace BusinessLayer.DTOs
{
    public class LastFmTrackDto
    {
        public string Name { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ImageUrl { get; set; }
        public int PlayCount { get; set; }
        public int Listeners { get; set; }
        public string Url { get; set; }

    }
}