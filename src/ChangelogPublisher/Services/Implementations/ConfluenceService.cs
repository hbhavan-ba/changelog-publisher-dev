using ChangelogPublisher.Data;
using ChangelogPublisher.Data.Configuration;
using ChangelogPublisher.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ChangelogPublisher.Services.Implementations;

internal class ConfluenceService : IPublishService<PRSummary>
{
    HttpClient HttpClient { get; init; }
    PublisherOptions PublisherOptions { get; init; }
    ILogger<ConfluenceService> Logger { get; init; }

    public ConfluenceService(
        HttpClient httpClient,
        IOptions<PublisherOptions> publisherOptions,
        ILogger<ConfluenceService> logger) =>
        (HttpClient, PublisherOptions, Logger) = 
            (httpClient, publisherOptions.Value, logger);

    public async Task WriteChange(PRSummary summary)
    {
        Logger.LogInformation(
            "Writing change to Confluence for space {SpaceId} and parent page {ParentPageId}",
            PublisherOptions.ConfluenceSpaceId,
            PublisherOptions.ConfluenceParentPageId);

        await MakeConfluenceRequest($"{PublisherOptions.ConfluenceCloudId}/wiki/api/v2/pages", summary);
    }

    async Task MakeConfluenceRequest(
        string path,
        PRSummary summary)
    {
        var payload = new
        {
            spaceId = PublisherOptions.ConfluenceSpaceId,
            parentId = PublisherOptions.ConfluenceParentPageId,
            status = "current",
            title = summary.Title,
            body = new
            {
                representation = "storage",
                value = summary.FormatContent()
            }
        };

        var creds = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{PublisherOptions.ConfluenceEmail}:{PublisherOptions.ConfluenceApiToken}"));

        var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(payload)
        };

        request.Headers.Add("Accept", "application/json");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", creds);

        var response = await HttpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        Logger.LogInformation("Successfully wrote changes to Confluence");
    }
}
