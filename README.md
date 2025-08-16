# IG Unfollow Tools

Tools to compute Instagram followers/following differences and automate follow management.

> **Terms & Ethics**: Use only with accounts you’re authorized to manage and in compliance with Instagram’s Terms. Endpoints may change without notice.

## How to use (step-by-step)

1) Export the list from Instagram (browser)
- Log in to `https://www.instagram.com`
- Open DevTools → Console
- Open `scripts/console/ig-follow-diff.js`, copy its contents, and paste into the console
- When prompted, enter the username (no `@`)
- Copy the resulting JSON

2) Save the JSON into the project
- Create a file at:
  `data/samples/in/dont_follow_me_back.json`
- Paste the JSON into that file
  - Input format expected by the app:

```
{
  "DONT_FOLLOW_BACK": {
    "total": 2,
    "list": [
      { "username": "sample_user_1", "full_name": "Sample User One", "id": "1234567890" },
      { "username": "sample_user_2", "full_name": "Sample User Two", "id": "9876543210" }
    ]
  }
}
```

You can copy-paste the object logged by the console script under the "CLICKABLE OBJECTS" section, and save only the `DONT_FOLLOW_BACK` object as shown above.

3) Add your auth values (secrets)
- Create `src/InstagramUnfollower/InstagramUnfollower/config/appsettings.local.json`:

```
{
  "csrfToken": "REPLACE_ME",
  "sessionId": "REPLACE_ME",
  "dsUserId": "REPLACE_ME"
}
```

4) Build and run the unfollower

```
dotnet build "src/InstagramUnfollower/InstagramUnfollower.sln" -c Release
dotnet run --project "src/InstagramUnfollower/InstagramUnfollower/InstagramUnfollower.csproj" -c Release
```

5) Check the results
- Outputs are written to: `data/samples/out/`
- Successful and remaining lists are saved as timestamped JSON files

Notes:
- Single config file: `src/InstagramUnfollower/InstagramUnfollower/appsettings.json`
- Put your secrets in that file by replacing the placeholders for `csrfToken`, `sessionId`, `dsUserId`
