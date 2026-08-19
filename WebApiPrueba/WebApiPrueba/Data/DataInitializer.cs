using Microsoft.Data.SqlClient;

namespace WebApiPrueba.Data
{
    public class DataInitializer
    {
        public static async Task SeedDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var configuration = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            var connectionString =
                configuration.GetConnectionString("DefaultConnection");

            using var connection =
                new SqlConnection(connectionString);

            await connection.OpenAsync();

            var sql = @"
        IF NOT EXISTS (
            SELECT 1 FROM Usuarios WHERE Email = @Email
        )
        BEGIN
            INSERT INTO Usuarios (Nombre, Email, PasswordHash, Rol)
            VALUES (@Nombre, @Email, @PasswordHash, @Rol)
        END";

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Nombre", "Admin");
            command.Parameters.AddWithValue("@Email", "admin@gmail.com");

            command.Parameters.AddWithValue(
                "@PasswordHash",
                BCrypt.Net.BCrypt.HashPassword("Admin123.")
            );

            command.Parameters.AddWithValue("@Rol", "Admin");

            await command.ExecuteNonQueryAsync();
        }
    }
}
