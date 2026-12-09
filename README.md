# Changelog Publisher
## Overview
The changelog publisher is a GitHub Action step that runs upon merging a pull request to the main branch. 
It collects the changes of the files in the pull request to generate a summary using the Copilot CLI.
Changelog entries are published as a child page under the configured parent page in Confluence.

## Setup
The only setup required is to copy the `publish-confuence.yml` file from `templates/` and paste it in your repository's `.github.workflows` folder.
The following environment secrets and variables MUST be set in the corresponding enviornment (defaults to `DEV`).

If the Action step fails for any reason (e.g. missing configurations or token expiration), it can be reran to retry publishing.
### Environment
Create an environment in your GitHub repository and add the following secrets/variables:
#### Secrets
- `CONFLUENCE_EMAIL`: Atlassian account email. This can be any email address associated with your Atlassian account.
- `CONFLUENCE_API_TOKEN`: Atlassian API token. 
	- Generate this token from your Atlassian account settings => `https://id.atlassian.com/manage-profile/security/api-tokens`
	- The following scopes are REQUIRED: `write:attachment:confluence`, `write:page:confluence`, `read:page:confluence`, `read:space:confluence` 
#### Variables
The value of these variables can be found using the Atlassian REST API. The API uses Basic Auth with the following credentials:
```JSON
{
	"Username"=`CONFLUENCE_EMAIL`
	"Password"=`CONFLUENCE_API_TOKEN`
}
```
Also make sure to take note of the name of your Confluence Space to use in these request as the`space-key`. (Ex. if your Confluence Space is https://<tenant-name>.atlassian.net/wiki/space/<some-name>, then your `space-key` is <some-name>).
- `CONFLUENCE_CLOUD_ID`: Confluence Cloud ID of your organization (For Brown Advisory, the ID is `8b118a3b-be0f-4978-b19b-d4cbbf040cd2`) 
	- `GET https://{{tenant-name}}.atlassian.net/_edge/tenant_info`
- `CONFLUENCE_SPACE_ID`: Confluence Space ID 
	- `GET https://api.atlassian.com/ex/confluence/{{CONFLUENCE_CLOUD_ID}}/wiki/rest/api/space/{{space-key}}` => Take the "id" field
- `CONFLUENCE_PARENT_PAGE_ID`: Parent change tracking page ID. (Ex. if the Confluence page you want to have changelog entries appear under is https://<tenant-name>.atlassian.net/wiki/spaces/`space-key`/pages/<some-id>/<some-name>, then your `CONFLUENCE_PARENT_PAGE_ID` is <some-id>)

