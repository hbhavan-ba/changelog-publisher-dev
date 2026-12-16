using ChangelogPublisher.Models;

namespace ChangelogPublisher.Services.Implementations
{
    /// <summary>
    /// Passes through the provided summary from the Action
    /// </summary>
    /// <param name="Summary"></param>
    internal class ProvidedSummaryService(string Summary) : ISummaryService<PRModel, PRSummary>
    {
        /// <summary>
        /// If the summary has already been provided to the action, simply return it.
        /// </summary>
        /// <param name="changes"></param>
        /// <param name="_"></param>
        /// <returns>Summary including current date and PR title</returns>
        public Task<PRSummary> GenerateSummary(PRModel changes, string? _)
        {
            return Task.Run(() =>
                new PRSummary(
                DateTime.Now,
                changes.Title,
                Summary));
        }
    }
}
