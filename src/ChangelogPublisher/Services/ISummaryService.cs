namespace ChangelogPublisher.Services;

/// <summary>
/// Generates a <typeparamref name="TSummary"/> using the proivded <typeparamref name="TChange"/>
/// </summary>
/// <typeparam name="TChange">The changes</typeparam>
/// <typeparam name="TSummary">A summary generated from those changes</typeparam>
internal interface ISummaryService<TChange, TSummary>
{
    /// <summary>
    /// Asynchronously generate a <typeparamref name="TSummary"/> of the <typeparamref name="TChange"/> to be published by an <see cref="IPublishService{TSummary}"/>
    /// </summary>
    /// <param name="change"><typeparamref name="TChange"/> retrieved from an <see cref="IChangeService{TChange}"/></param>
    /// <returns></returns>
    internal Task<TSummary> GenerateSummary(TChange change, string? summaryPrompt = null);
}
