using System;
using System.Collections.Generic;
using System.Text;

namespace ChangelogPublisher.Services;

internal interface ISummaryService<TChange, TSummary>
{
    internal Task<TSummary> GenerateSummary(TChange change);
}
