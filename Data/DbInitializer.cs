using System.Security.Cryptography;
using System.Text;
using EmpleadosApp.Models;

namespace EmpleadosApp.Data
{
    public static class DbInitializer
    {
        public const string AdminUser = "Yemary";
        public const string AdminPassword = "Y123456";

        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // Crear/actualizar usuario administrador
            var admin = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == AdminUser);
            var hash = HashPassword(AdminPassword);

            if (admin == null)
            {
                context.Usuarios.Add(new Usuario { NombreUsuario = AdminUser, PasswordHash = hash });
            }
            else
            {
                admin.PasswordHash = hash;
            }

            // Agregar empleados de ejemplo si está vacío
            if (!context.Empleados.Any())
            {
                context.Empleados.AddRange(new List<Empleado>
                {
                    new Empleado
                    {
                        Nombre = "Juan", Apellido = "Pérez", Cedula = "001-0000000-1",
                        Cargo = "Analista", Salario = 45000.50m,
                        FechaContratacion = new DateTime(2023, 2, 15), Activo = true
                    },
                    new Empleado
                    {
                        Nombre = "María", Apellido = "Gómez", Cedula = "002-0000000-2",
                        Cargo = "Desarrolladora", Salario = 58000.00m,
                        FechaContratacion = new DateTime(2022, 11, 3), Activo = true
                    },
                    new Empleado
                    {
                        Nombre = "Carlos", Apellido = "Ruiz", Cedula = "003-0000000-3",
                        Cargo = "Contador", Salario = 42000.75m,
                        FechaContratacion = new DateTime(2024, 1, 10), Activo = true
                    }
                });
            }

            context.SaveChanges();
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}