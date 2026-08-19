using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiPrueba.Data;
using WebApiPrueba.Dtos;
using WebApiPrueba.Entities;

namespace WebApiPrueba.Services
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection CrearConexion()
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            return new SqlConnection(connectionString);
        }

        public async Task<Usuarios?> BuscarPorEmail(string email)
        {
            using var connection = CrearConexion();

            await connection.OpenAsync();

            var sql = @"
            SELECT Id,
                   Nombre,
                   Email,
                   PasswordHash,
                   Rol
            FROM Usuarios
            WHERE Email = @Email
        ";

            using var command =
                new SqlCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@Email",
                email
            );

            using var reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Usuarios
            {
                Id = reader.GetInt32(
                    reader.GetOrdinal("Id")),

                Nombre = reader.GetString(
                    reader.GetOrdinal("Nombre")),

                Email = reader.GetString(
                    reader.GetOrdinal("Email")),

                PasswordHash = reader.GetString(
                    reader.GetOrdinal("PasswordHash")),

                Rol = reader.GetString(
                    reader.GetOrdinal("Rol"))
            };
        }

        public async Task Registrar(RegisterDto dto)
        {
            var usuarioExistente =
                await BuscarPorEmail(dto.Email);

            if (usuarioExistente != null)
            {
                throw new Exception(
                    "El correo ya está registrado"
                );
            }

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password
                );

            using var connection =
                CrearConexion();

            await connection.OpenAsync();

            var sql = @"
            INSERT INTO Usuarios
            (
                Nombre,
                Email,
                PasswordHash,
                Rol
            )
            VALUES
            (
                @Nombre,
                @Email,
                @PasswordHash,
                @Rol
            )
        ";

            using var command =
                new SqlCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@Nombre",
                dto.Nombre
            );

            command.Parameters.AddWithValue(
                "@Email",
                dto.Email
            );

            command.Parameters.AddWithValue(
                "@PasswordHash",
                passwordHash
            );

            command.Parameters.AddWithValue(
                "@Rol",
                "Usuario"
            );

            await command.ExecuteNonQueryAsync();
        }

        public async Task<string> Login(LoginDto dto)
        {
            var usuario =
                await BuscarPorEmail(dto.Email);

            if (usuario == null)
            {
                throw new Exception(
                    "Usuario o contraseña incorrectos"
                );
            }

            bool passwordCorrecto =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    usuario.PasswordHash
                );

            if (!passwordCorrecto)
            {
                throw new Exception(
                    "Usuario o contraseña incorrectos"
                );
            }

            return CrearToken(usuario);
        }

        private string CrearToken(Usuarios usuario)
        {
            var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Id.ToString()
            ),

            new Claim(
                ClaimTypes.Name,
                usuario.Nombre
            ),

            new Claim(
                ClaimTypes.Email,
                usuario.Email
            ),

            new Claim(
                ClaimTypes.Role,
                usuario.Rol
            )
        };

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]!
                    )
                );

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

            var token = new JwtSecurityToken(
                    issuer:
                        _configuration["Jwt:Issuer"],

                    audience:
                        _configuration["Jwt:Audience"],

                    claims: claims,

                    expires:
                        DateTime.UtcNow.AddHours(2),

                    signingCredentials:
                        credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
