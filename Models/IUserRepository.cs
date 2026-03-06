namespace InternifyWebAPI.Models
{
    public interface IUserRepository
    {
        Task<User> AuthenticateUser(string username, string password);
    }
}
