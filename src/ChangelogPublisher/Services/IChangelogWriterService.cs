namespace ChangelogPublisher.Services;

/// <summary>
/// Coordinates the publishing of a <typeparamref name="TSummary"/> describing a <typeparamref name="TChange"/>
/// </summary>
/// <typeparam name="TChange"></typeparam>
/// <typeparam name="TSummary"></typeparam>
internal interface IChangelogWriterService<TChange, TSummary>
{
    /// <summary>
    /// Publishes the <typeparamref name="TSummary"/> the describes a <typeparamref name="TChange"/>
    /// </summary>
    /// <returns></returns>
    Task PublishAsync();
}
