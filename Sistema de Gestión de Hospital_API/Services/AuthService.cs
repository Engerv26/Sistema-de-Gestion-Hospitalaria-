using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JWT;
using JWT.Algorithms;
using JWT.Serializers;
using Microsoft.Extensions.Configuration;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;
using Sistema_de_Gestión_de_Hospital_API.Models;
using Sistema_de_Gestión_de_Hospital_API.Sistema_de_Gestión_de_Hospital_API;

namespace Sistema_de_Gestión_de_Hospital_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationdbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationdbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
            if (user == null)
                return null;

            // Create JWT - simple payload containing user id
            var jwtSecret = _configuration["Jwt:Secret"] ?? "default_secret_change_in_production";
            var payload = new Dictionary<string, object>
            {
                { "sub", user.Id },
                { "email", user.Email },
                { "iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds() }
            };

            // Use JWT (Jose) library to encode
            IJwtEncoder encoder = new JwtEncoder(new HMACSHA256Algorithm(), new JsonNetSerializer(), new JwtBase64UrlEncoder());
            var token = encoder.Encode(payload, jwtSecret);
            return token;
        }
    }
}
