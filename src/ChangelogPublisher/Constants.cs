namespace ChangelogPublisher;

internal class Constants
{
    internal const string PROVIDED_SUMMARY = "PROVIDED_SUMMARY";
    internal const string SUMMARY_PROMPT = "SUMMARY_PROMPT";

    internal class GitHub
    {
        internal const string GH_TOKEN = "GH_TOKEN";
        internal const string PULL_REQUEST_NUMBER = "PULL_REQUEST_NUMBER";
        internal const string PULL_REQUEST_TITLE = "PULL_REQUEST_TITLE";
        internal const string TARGET_BRANCH = "TARGET_BRANCH";
        internal const string REPOSITORY = "GITHUB_REPOSITORY";
    }
    internal class  Confluence
    {
        internal const string CONFLUENCE_CLOUD_ID = "CONFLUENCE_CLOUD_ID";
        internal const string CONFLUENCE_SPACE_ID = "CONFLUENCE_SPACE_ID";
        internal const string CONFLUENCE_PARENT_PAGE_ID = "CONFLUENCE_PARENT_PAGE_ID";
        internal const string CONFLUENCE_EMAIL = "CONFLUENCE_EMAIL";
        internal const string CONFLUENCE_API_TOKEN = "CONFLUENCE_API_TOKEN";
    }
}
