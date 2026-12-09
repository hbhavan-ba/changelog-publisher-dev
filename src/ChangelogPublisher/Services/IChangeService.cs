namespace ChangelogPublisher.Services;

/// <summary>
/// Defines a service that provides some change
/// </summary>
/// <typeparam name="TChange">Data concerning the change</typeparam>
internal interface IChangeService<TChange>
{
    /// <summary>
    /// Returns <typeparamref name="TChange"/> asyncronously for use in generating the summary by an <see cref="ISummaryService{TChange, TSummary}"/>
    /// </summary>
    /// <returns><typeparamref name="TChange"/></returns>
    Task<TChange> GetChange();
}
