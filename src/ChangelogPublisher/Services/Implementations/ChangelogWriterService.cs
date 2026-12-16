using ChangelogPublisher.Models;

namespace ChangelogPublisher.Services.Implementations;

/// <inheritdoc/>
internal class ChangelogWriterService : IChangelogWriterService<PRModel, PRSummary>
{
    PublisherOptions PublisherOptions { get; init; }
    IChangeService<PRModel> ChangeService { get; init; }
    ISummaryService<PRModel, PRSummary> SummaryService { get; init; }
    IPublishService<PRSummary> PublishService { get; init; }


    public ChangelogWriterService(
        PublisherOptions publisherOptions,
        IChangeService<PRModel> changeService,
        ISummaryService<PRModel, PRSummary> summaryService,
        IPublishService<PRSummary> publishService) =>
        (PublisherOptions, ChangeService, SummaryService, PublishService) =
            (publisherOptions, changeService, summaryService, publishService);

    /// <inheritdoc/>
    public async Task PublishAsync()
    {
        var change = await ChangeService.GetChange();

        var summary = await SummaryService.GenerateSummary(change: change, summaryPrompt: PublisherOptions.SummaryPrompt);

        await PublishService.WriteChange(summary);
    }
}
