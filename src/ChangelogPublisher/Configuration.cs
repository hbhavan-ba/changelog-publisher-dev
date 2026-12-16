namespace ChangelogPublisher;

public sealed class PublisherOptions
{
    public required string GitHubToken { get; init; }
    public required string PullRequestNumber { get; init; }
    public required string PullRequestTitle { get; init; }
    public required string Repository { get; init; }

    public string? ProvidedSummary { get; init; }
    public string? SummaryPrompt { get; init; }

    public required string ConfluenceCloudId { get; init; }
    public required string ConfluenceSpaceId { get; init; }
    public required string ConfluenceParentPageId { get; init; }
    public required string ConfluenceEmail { get; init; }
    public required string ConfluenceApiToken { get; init; }
}

internal static class PublisherOptionsImpl
{
    internal static PublisherOptions LoadFromEnvironment()
    {
        static string env(string path) => Environment.GetEnvironmentVariable(path) is string str && !string.IsNullOrWhiteSpace(str)
            ? str : throw new InvalidOperationException($"Environment variable {path} is missing");

        return new PublisherOptions
        {
            GitHubToken = env(Constants.GitHub.GH_TOKEN),
            PullRequestNumber = env(Constants.GitHub.PULL_REQUEST_NUMBER),
            PullRequestTitle = env(Constants.GitHub.PULL_REQUEST_TITLE),

            Repository = env(Constants.GitHub.REPOSITORY),

            ProvidedSummary = Environment.GetEnvironmentVariable(Constants.PROVIDED_SUMMARY),
            SummaryPrompt = Environment.GetEnvironmentVariable(Constants.SUMMARY_PROMPT),

            ConfluenceCloudId = env(Constants.Confluence.CONFLUENCE_CLOUD_ID),
            ConfluenceSpaceId = env(Constants.Confluence.CONFLUENCE_SPACE_ID),
            ConfluenceParentPageId = env(Constants.Confluence.CONFLUENCE_PARENT_PAGE_ID),
            ConfluenceEmail = env(Constants.Confluence.CONFLUENCE_EMAIL),
            ConfluenceApiToken = env(Constants.Confluence.CONFLUENCE_API_TOKEN)
        };
    }

    extension(PublisherOptions options)
    {
        internal string GetConfluenceAuthHeader()
        {
            var authString = $"{options.ConfluenceEmail}:{options.ConfluenceApiToken}";
            var authBytes = System.Text.Encoding.UTF8.GetBytes(authString);
            var authBase64 = Convert.ToBase64String(authBytes);
            return $"Basic {authBase64}";
        }
    }
}
