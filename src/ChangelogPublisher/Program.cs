using dotenv.net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ChangelogPublisher.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using ChangelogPublisher.Services.Implementations;
using ChangelogPublisher.Models;
using ChangelogPublisher;

var builder = Host.CreateApplicationBuilder(args);

/// Load environment variables from .env file for local development
if (builder.Environment.IsDevelopment())
    DotEnv.Load(); 

builder.Configuration
    .AddEnvironmentVariables();

var publisherOptions = PublisherOptionsImpl.LoadFromEnvironment();
builder.Services.AddSingleton(Options.Create(publisherOptions));

builder.Services.AddLogging(opt => opt.AddConsole());

builder.Services.AddHttpClient<IChangeService<PRModel>, GithubService>(
    client =>
    {
        client.BaseAddress = new Uri("https://api.github.com/"); 

        client.DefaultRequestHeaders.UserAgent.ParseAdd("ChangelogPublisher/1.0");

        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", publisherOptions.GitHubToken);
    }
);

builder.Services.AddHttpClient<IPublishService<PRSummary>, ConfluenceService>(
    client =>
    {
        client.BaseAddress = new Uri("https://api.atlassian.com/ex/confluence/");
    });

builder.Services.AddTransient<ISummaryService<PRModel, PRSummary>>((sp) =>
    publisherOptions.ProvidedSummary is string providedSummary && !string.IsNullOrWhiteSpace(providedSummary) 
        ? new ProvidedSummaryService(providedSummary)
        : new CopilotSummaryService(sp.GetRequiredService<ILogger<CopilotSummaryService>>()));

builder.Services.AddTransient<IChangelogWriterService<PRModel, PRSummary>, ChangelogWriterService>();

using var host = builder.Build();

var changelogWriter = host.Services
    .GetRequiredService<IChangelogWriterService<PRModel, PRSummary>>();

await changelogWriter.PublishAsync();
