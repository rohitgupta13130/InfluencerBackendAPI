using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using System.Data;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> AuthenticateUser(string username, string password)
        {
            User user = null;

            var connection = _context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = "internify.AuthenticateUser";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@UserName", username));
                command.Parameters.Add(new SqlParameter("@Password", password));

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            UserName = reader["UserName"].ToString(),
                            Email = reader["Email"].ToString(),
                            UserTypeName = reader["UserTypeName"].ToString()
                        };
                    }
                }
            }

            await connection.CloseAsync();

            return user;
        }


        public async Task<int> RegisterUser(RegisterRequest request)
        {
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.RegisterUser";
                    command.CommandType = CommandType.StoredProcedure;

                    // 🔐 Hash password (Recommended)
                    // var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

                    command.Parameters.Add(new SqlParameter("@FullName", request.FullName));
                    command.Parameters.Add(new SqlParameter("@Email", request.Email ?? (object)DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@PhoneNumber", request.PhoneNumber ?? (object)DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@Password", request.Password));

                    var result = await command.ExecuteScalarAsync();

                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                // 🔴 Log error (very important)
                Console.WriteLine("Error in RegisterUser: " + ex.Message);

                // Optional: use Serilog if configured
                // Log.Error(ex, "Error in RegisterUser");

                return -99; // custom error code
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
}