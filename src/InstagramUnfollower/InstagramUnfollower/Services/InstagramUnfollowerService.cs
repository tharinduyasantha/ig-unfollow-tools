using System.Text.Json;
using InstagramUnfollower.Configuration;
using InstagramUnfollower.Models;
using Microsoft.Extensions.Options;

namespace InstagramUnfollower.Services
{
    public class InstagramUnfollowerService : IUnfollowService
    {
        private readonly HttpClient _httpClient;
        private readonly AppSettings _settings;

        private readonly List<UnfollowRecord> _successfulUnfollows = new List<UnfollowRecord>();
        private readonly List<UserInfo> _remainingUsers = new List<UserInfo>();

        public InstagramUnfollowerService(HttpClient httpClient, IOptions<AppSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task ProcessUnfollowList(string inputJsonPath)
        {
            var users = LoadUserIdsFromJson(inputJsonPath);
            Console.WriteLine($"Loaded {users.Count} users from file");

            Directory.CreateDirectory(_settings.OutputDir);

            foreach (var user in users)
            {
                Console.WriteLine($"Attempting to unfollow {user.username} (ID: {user.id})...");
                var success = await UnfollowUserAsync(user);

                if (success)
                {
                    Console.WriteLine($"Successfully unfollowed {user.username}!");
                    _successfulUnfollows.Add(new UnfollowRecord
                    {
                        timestamp = DateTime.Now,
                        id = user.id,
                        username = user.username,
                        full_name = user.full_name
                    });
                    SaveProgress();
                }
                else
                {
                    Console.WriteLine($"Failed to unfollow {user.username}.");
                    _remainingUsers.Clear();
                    _remainingUsers.AddRange(users.Skip(users.IndexOf(user)));
                    SaveProgress();

                    if (_settings.StopOnFailure)
                    {
                        Console.WriteLine("Stopping process (StopOnFailure=true).");
                        break;
                    }
                }

                await Task.Delay(_settings.DelayMsBetweenCalls);
            }
        }

        private List<UserInfo> LoadUserIdsFromJson(string filePath)
        {
            string jsonContent = File.ReadAllText(filePath);
            using JsonDocument document = JsonDocument.Parse(jsonContent);
            var root = document.RootElement;

            JsonElement userListContainer;
            if (root.TryGetProperty("DONT_FOLLOW_BACK", out var dfb))
            {
                userListContainer = dfb;
            }
            else if (root.TryGetProperty("DONT_FOLLOW_ME_BACK", out var dfmb))
            {
                userListContainer = dfmb;
            }
            else
            {
                throw new InvalidOperationException("Input JSON must contain DONT_FOLLOW_BACK or DONT_FOLLOW_ME_BACK.");
            }

            var userList = userListContainer.ValueKind == JsonValueKind.Object &&
                            userListContainer.TryGetProperty("list", out var innerList)
                            ? innerList
                            : userListContainer;

            var users = new List<UserInfo>();
            foreach (JsonElement user in userList.EnumerateArray())
            {
                users.Add(new UserInfo
                {
                    username = user.GetProperty("username").GetString(),
                    full_name = user.TryGetProperty("full_name", out var fn) ? fn.GetString() : "",
                    id = user.GetProperty("id").GetString()
                });
            }

            return users;
        }

        private async Task<bool> UnfollowUserAsync(UserInfo user)
        {
            try
            {
                var url = _settings.BaseUrl.TrimEnd('/') +
                          _settings.DestroyPathTemplate.Replace("{id}", user.id);

                var payload = new Dictionary<string, string>
                {
                    { "container_module", "profile" },
                    { "nav_chain", "PolarisProfilePostsTabRoot:profilePage:1:via_cold_start" },
                    { "user_id", user.id }
                };

                var content = new FormUrlEncodedContent(payload);
                var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = content
                };

                request.Headers.Add("Cookie",
                    $"csrftoken={_settings.CsrfToken}; sessionid={_settings.SessionId}; ds_user_id={_settings.DsUserId}");

                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseBody);
                    return jsonResponse.GetProperty("status").GetString() == "ok";
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error unfollowing user {user.username} ({user.id}): {ex.Message}");
                return false;
            }
        }

        private void SaveProgress()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            if (_successfulUnfollows.Any())
            {
                var successJson = System.Text.Json.JsonSerializer.Serialize(_successfulUnfollows, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(Path.Combine(_settings.OutputDir, $"successful_unfollows_{timestamp}.json"), successJson);
            }

            if (_remainingUsers.Any())
            {
                var remainingJson = System.Text.Json.JsonSerializer.Serialize(_remainingUsers, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(Path.Combine(_settings.OutputDir, $"remaining_to_unfollow_{timestamp}.json"), remainingJson);
            }
        }
    }
}



