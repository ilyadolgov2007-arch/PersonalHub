using PersonalHub.Models;
using YandexMusic;

namespace PersonalHub.Services
{
    public class MusicService
    {
        public async Task<Track> GetCurrentTrackAsync()
        {
            await using var client = new YandexMusicClient();

            var song = await client.Tracks.GetAsync("150398673");

            if (song != null)
            {
                var names = song.Artists.Select(artist => artist.Name);
                string artists = string.Join(", ", names);
                string trackUrl = $"https://music.yandex.ru/track/{song.Id}";

                Track currentTrack = new Track(
                    song.Title,
                    artists,
                    TimeSpan.FromMilliseconds(song.DurationMs)
                );

                if (!string.IsNullOrWhiteSpace(song.CoverUri))
                {
                    currentTrack.CoverUrl = $"https://{song.CoverUri.Replace("%%", "200x200")}";
                }
                
                currentTrack.TrackUrl = trackUrl;

                return currentTrack;
            }

            Track fallbackTrack = new Track("10 дней", "AMIRCLUB", TimeSpan.FromSeconds(200));

            return fallbackTrack;
        }
    }
}
