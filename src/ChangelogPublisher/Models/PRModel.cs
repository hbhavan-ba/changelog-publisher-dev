using System;
using System.Collections.Generic;
using System.Text;

namespace ChangelogPublisher.Models;

internal record PRModel(
    string Title,
    List<PRChanges> Changes);

internal record PRChanges(
    string FileName,
    string Status,
    int Additions,
    int Deletions,
    int Changes,
    string? Patch);

internal static class PRModelImpl
{
    extension(PRModel prModel)
    {
        internal string AnalysisInput()
        {
            var content = prModel.Changes
                .Select(x => $"""
                FILE: {x.FileName}
                STATUS: {x.Status}
                CHANGES: +{x.Additions} - {x.Deletions}
                DIFF: {(string.IsNullOrWhiteSpace(x.Patch) ? "DIFF UNAVAILABLE" : x.Patch)}
                """);

            return string.Join('\n', content);
        }
    }
}
