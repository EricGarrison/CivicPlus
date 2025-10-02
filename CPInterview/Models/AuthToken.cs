namespace CPInterview.Models
{
    public class AuthToken
    {
        public string? Token { get; set; }
        private DateTime _expiresAt;
        public bool IsExpired => DateTime.UtcNow >= _expiresAt;
        public void SetExpiration(int expiresInSeconds)
        {
            _expiresAt = DateTime.UtcNow.AddSeconds(expiresInSeconds);
        }
    }
}