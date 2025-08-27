namespace Jahesh.SmartWallet.Application.Helpers
{
    /// <summary>
    /// Helper class for validating and extracting information from tracking IDs.
    /// </summary>
    public class TrackingIdHelper
    {
        /// <summary>
        /// Validates the tracking ID format and extracts the timestamp.
        /// </summary>
        /// <param name="trackingId"></param>
        /// <param name="extractedTime"></param>
        /// <returns></returns>
        public static bool IsValid(string trackingId)
        {
            DateTimeOffset? extractedTime = null;

            if (string.IsNullOrWhiteSpace(trackingId))
                return false;

            var parts = trackingId.Split('-');
            if (parts.Length != 3 || parts[0] != "TRK")
                return false;

            if (!long.TryParse(parts[1], out var unixTime))
                return false;

            try
            {
                extractedTime = DateTimeOffset.FromUnixTimeMilliseconds(unixTime);
            }
            catch
            {
                return false;
            }

            var now = DateTimeOffset.UtcNow;
            if (now - extractedTime.Value > TimeSpan.FromMinutes(1))
            {
                return false;
            }

            return true;
        }

        public static string GenerateTrackingId()
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            var randomPart = Guid.NewGuid().ToString("N");

            var trackingId = $"TRK-{timestamp}-{randomPart}";

            return trackingId;
        }
    }
}