using System;
using System.Collections.Generic;
using System.Text;

namespace ChangelogPublisher.Models;

internal record PRSummary(
    DateTime Timestamp,
    string Title,
    string Content);

internal static class PRSummaryImpl
{
    extension(PRSummary summary)
    {
        internal string FormatContent()
        {
            var dateString = summary.Timestamp.ToString("MMMM-dd-yyyy");

            return $"""
                <b>Date:</b> {dateString}<br/>
                <b>Details:</b>
                {summary.Content}
                """;
        }
    }
}
