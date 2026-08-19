using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using WebApiPrueba.Entities;

namespace WebApiPrueba.Data
{
    public class DataContext : DbContext
    {
        public DataContext(
        DbContextOptions<DataContext> options)
        : base(options)
        {
        }

        public DbSet<Tareas> Tareas => Set<Tareas>();
        public DbSet<Categorias> Categorias => Set<Categorias>();
        public DbSet<Usuarios> Usuarios => Set<Usuarios>();

        internal SqlConnection CreateConnection()
        {
            throw new NotImplementedException();
        }
    }
}
