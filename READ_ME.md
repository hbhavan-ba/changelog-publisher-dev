# Changelog Publisher
## Overview
The changelog publisher is a GitHub Action step runs upon merging a pull request to the target branch. 
It collects the descriptions of the commits in the pull request to generate a changelog entry.
Changelog entries are published as a child page under the configured parent page in Confluence.

## Setup
### Environment
Create an environment in your GitHub repository and add the following secrets/variables:
#### Secrets
- `CONFLUENCE_EMAIL`: Atlassian account email. This can be any email address associated with your Atlassian account.
- `CONFLUENCE_API_TOKEN`: Atlassian API token. Generate this token from your Atlassian account settings. 
	- It requires the following scopes: `write:attachment:confluence`, `write:page:confluence`, `read:page:confluence`, `read:space:confluence` 
#### Variables
- `CONFLUENCE_CLOUD_ID`: Confluence Cloud ID of your organization (For Brown Advisory, the ID is `8b118a3b-be0f-4978-b19b-d4cbbf040cd2`) 
- `CONFLUENCE_SPACE_ID`: Confluence Space ID (this can be retrieved using the Confluence API `https://brownadvisoryllc.atlassian.net/wiki/rest/api/space/{SPACE-KEY}`)
- `CONFLUENCE_PARENT_PAGE_ID`: Parent change tracking page ID (this will be in the URL of the page in Confluence, e.g. `https://brownadvisoryllc.atlassian.net/wiki/spaces/{SPACE-KEY}/pages/{PAGE-ID}}`. All changelog entries will be created under this page.

### Action
To add the Action to your workflow, simply copy the template and add it as`.github/workflows/{workflow-file}.yml` in your repository. It will automatically run on every pull request merge to the target branch.

Optionally, if your target branch is not `main`, you can change it by setting the `target-branch` input in the workflow file.
- `target-branch`: {target-branch-name}

If the Action step fails for any reason (e.g. missing configurations or token expiration), it can be reran to retry publishing.
