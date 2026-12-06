using Microsoft.EntityFrameworkCore;
using VentasSiul.Models.Entities;
using VentasSiul.Models.Enums;

namespace VentasSiul.API.Data;

public static class AdminBootstrapper
{
    private const int MinimumPasswordLength = 12;

    public static async Task CreateAdminAsync(SqliteApplicationDbContext dbContext)
    {
        await dbContext.Database.MigrateAsync();

        if (await dbContext.Usuarios.AnyAsync())
        {
            Console.Error.WriteLine("No se creó el administrador: ya existe al menos un usuario.");
            Environment.ExitCode = 1;
            return;
        }

        Console.Write("Nombre de usuario: ");
        var username = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(username))
        {
            Console.Error.WriteLine("El nombre de usuario es obligatorio.");
            Environment.ExitCode = 1;
            return;
        }

        Console.Write("Nombre completo: ");
        var nombreCompleto = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            Console.Error.WriteLine("El nombre completo es obligatorio.");
            Environment.ExitCode = 1;
            return;
        }

        Console.Write("Correo (opcional): ");
        var email = Console.ReadLine()?.Trim();

        var password = ReadPassword("Contraseña (mínimo 12 caracteres): ");
        if (password.Length < MinimumPasswordLength)
        {
            Console.Error.WriteLine("La contraseña debe tener al menos 12 caracteres.");
            Environment.ExitCode = 1;
            return;
        }

        var confirmation = ReadPassword("Confirma la contraseña: ");
        if (!string.Equals(password, confirmation, StringComparison.Ordinal))
        {
            Console.Error.WriteLine("Las contraseñas no coinciden.");
            Environment.ExitCode = 1;
            return;
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        if (await dbContext.Usuarios.AnyAsync())
        {
            Console.Error.WriteLine("No se creó el administrador: ya existe al menos un usuario.");
            Environment.ExitCode = 1;
            return;
        }

        var admin = new Usuario
        {
            Username = username,
            NombreCompleto = nombreCompleto,
            Email = string.IsNullOrWhiteSpace(email) ? null : email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Rol = RolUsuario.Administrador,
            Activo = true,
            FechaCreacion = DateTime.Now
        };

        dbContext.Usuarios.Add(admin);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        Console.WriteLine("Administrador creado correctamente.");
    }

    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        var password = new System.Text.StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                    password.Length--;
                continue;
            }

            if (!char.IsControl(key.KeyChar))
                password.Append(key.KeyChar);
        }
    }
}
