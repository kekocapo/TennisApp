namespace TennisApp.UI.Interfaces
{
    public interface IAccessTokenProvider
    {
        Task<string?> GetAccessToken();
    }

}
