using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public AuthService(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public login_argel? ValidateUser(string username, string password)
        {
            string cacheKey = $"user_{username}";

            if (!_cache.TryGetValue(cacheKey, out login_argel user))
            {
                user = _context.login_argels.FirstOrDefault(u => u.login == username);
                if (user != null)
                {
                    _cache.Set(cacheKey, user, TimeSpan.FromMinutes(30));
                }
            }

            if (user == null) return null;

            // Replace with secure hash check in real scenario
            return user.password == password ? user : null;
        }
    }
}
