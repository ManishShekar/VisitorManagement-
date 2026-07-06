using BCrypt.Net;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;
using VisitorRequestWebAPI.Data.Interfaces;
using VisitorWebApi.Core.Models;
using VisitorWebApi.Data;

namespace VisitorRequestWebAPI.Data.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly DbConnectionFactory _factory;

        private readonly ILogger<LoginRepository> _logger;

        public LoginRepository(
            DbConnectionFactory factory,
            ILogger<LoginRepository> logger)
        {
            _factory = factory;

            _logger = logger;
        }

        public async Task<LoginModel?> CheckLogin(
            string username,
            string password
        )
        {
            try
            {
            
                using var connection =
                    _factory.CreateConnection();

                var user =
                    await connection
                        .QueryFirstOrDefaultAsync<LoginModel>(

                            "CheckLogin_SP",

                            new
                            {
                                Username = username
                            },

                            commandType:
                                CommandType.StoredProcedure
                        );

                if (user == null)
                {
                    _logger.LogWarning(
                        "User not found {Username}",
                        username
                    );

                    return null;
                }

                bool isValid =
                    BCrypt.Net.BCrypt.Verify(

                        password,

                        user.Password
                    );

                if (!isValid)
                {
                    _logger.LogWarning(
                        "Invalid password for user {Username}",
                        username
                    );

                    return null;
                }

                _logger.LogInformation(
                    "User {Username} authenticated successfully",
                    username
                );

                return user;
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred while checking login"
                );

                throw;
            }
        }
    }
}