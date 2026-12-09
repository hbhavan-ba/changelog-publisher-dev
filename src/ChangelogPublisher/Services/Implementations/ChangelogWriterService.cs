using ChangelogPublisher.Models;

namespace ChangelogPublisher.Services.Implementations;

/// <inheritdoc/>
internal class ChangelogWriterService : IChangelogWriterService<PRModel, PRSummary>
{
    IChangeService<PRModel> ChangeService { get; init; }
    ISummaryService<PRModel, PRSummary> SummaryService { get; init; }
    IPublishService<PRSummary> PublishService { get; init; }

    public ChangelogWriterService(
        IChangeService<PRModel> changeService,
        ISummaryService<PRModel, PRSummary> summaryService,
        IPublishService<PRSummary> publishService) =>
        (ChangeService, SummaryService, PublishService) =
            (changeService, summaryService, publishService);

    /// <inheritdoc/>
    public async Task PublishAsync()
    {
        var change = await ChangeService.GetChange();

        var summary = await SummaryService.GenerateSummary(change);

        await PublishService.WriteChange(summary);
    }
}
