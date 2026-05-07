using WebArgel_v9.Models;

namespace WebArgel_v9.Interfaces
{
    public interface IAuthService
    {
        login_argel ValidateUser(string username, string password);
    }
}
