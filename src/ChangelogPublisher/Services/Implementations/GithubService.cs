using ChangelogPublisher.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ChangelogPublisher.Services.Implementations;

internal class GithubService : IChangeService<PRModel>
{
    JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    HttpClient HttpClient { get; init; }
    PublisherOptions PublisherOptions { get; init; }
    ILogger<GithubService> Logger { get; init; }

    public GithubService(
        HttpClient httpClient,
        IOptions<PublisherOptions> publisherOptions,
        ILogger<GithubService> logger) =>
        (HttpClient, PublisherOptions, Logger) = 
            (httpClient, publisherOptions.Value, logger);

    /// <inheritdoc/>
    public async Task<PRModel> GetChange()
    {
        Logger.LogInformation(
            "Getting change from GitHub for repository {Repository} and pull request {PullRequestNumber}",
            PublisherOptions.Repository,
            PublisherOptions.PullRequestNumber);

        var prChanges = await GetPullRequestFiles();

        return new PRModel(
            PublisherOptions.PullRequestTitle,
            prChanges.ToList());
    }

    /// <summary>
    /// Retrieves all files changed in a pull request by pull request number
    /// </summary>
    /// <returns>A list of all files changed and what changed in them</returns>
    internal async Task<IEnumerable<PRChanges>> GetPullRequestFiles()
    {
        var repository = PublisherOptions.Repository;
        var prNumber = PublisherOptions.PullRequestNumber;

        return await MakeGithubRequest<List<PRChanges>>($"/repos/{repository}/pulls/{prNumber}/files");
    }

    async Task<T> MakeGithubRequest<T>(string path)
    {
        var response = await HttpClient.GetAsync(path);

        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Request to {path} failed with status code {response.StatusCode}: {content}");

        return JsonSerializer.Deserialize<T>(content, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize response from {path}");
    }
}
