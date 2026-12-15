using PersonalHub.Models;

namespace PersonalHub.Services
{
    public class MusicService
    {
        public async Task<Track> GetCurrentTrackAsync()
        {
            await Task.Delay(2000);

            Track currentTrack = new Track("10 дней", "AMIRCLUB", "Heart", TimeSpan.FromSeconds(200));

            return currentTrack;
        }
    }
}
