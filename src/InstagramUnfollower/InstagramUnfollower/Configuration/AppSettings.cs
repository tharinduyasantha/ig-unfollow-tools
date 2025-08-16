namespace InstagramUnfollower.Configuration
{
    public sealed class AppSettings
    {
        public string CsrfToken { get; set; }
        public string SessionId { get; set; }
        public string DsUserId { get; set; }

        public string InputJsonPath { get; set; }
        public string OutputDir { get; set; }
        public int DelayMsBetweenCalls { get; set; }
        public bool StopOnFailure { get; set; }

        public string BaseUrl { get; set; }
        public string DestroyPathTemplate { get; set; }

        public string UserAgent { get; set; }
        public string IgAppId { get; set; }
        public string XInstagramAjax { get; set; }
        public string Origin { get; set; }
        public string Referer { get; set; }
    }
}

