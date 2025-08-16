using InstagramUnfollower.Models;

namespace InstagramUnfollower.Services
{
    public interface IUnfollowService
    {
        Task ProcessUnfollowList(string inputJsonPath);
    }
}


