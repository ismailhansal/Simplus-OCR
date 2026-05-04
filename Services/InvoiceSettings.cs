namespace BlazorApp1.Services
{
    public class AzureDocumentIntelligenceSettings
    {
        public string Endpoint { get; set; } = "";
        public string ApiKey { get; set; } = "";
    }

    public class GrokSettings
    {
        public string ApiKey { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public string Model { get; set; } = "grok-3";
    }
}
