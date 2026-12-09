namespace ChangelogPublisher.Services;

/// <summary>
/// Defines an interface for publishing changes described by <typeparamref name="TSummary"/>
/// </summary>
/// <typeparam name="TSummary">A summary of the changes to be published</typeparam>
internal interface IPublishService<TSummary>
{
    /// <summary>
    /// Writes <typeparamref name="TSummary"/> retrieved from a <see cref="ISummaryService{TChange, TSummary}"/>
    /// </summary>
    /// <param name="summary"></param>
    /// <returns></returns>
    Task WriteChange(TSummary summary);
}
