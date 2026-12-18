namespace PersonalHub.Models
{
    public class Track
    {
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
        public string TrackUrl {  get; set; } = string.Empty;
        public TimeSpan Duration { get; set; }

       public Track(string title, string artist, TimeSpan duration)
        {
            Title = title;
            Artist = artist;
            Duration = duration;
        }
    }
}
