using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;
using CRUDMaui.Models;

// Esta es mi clase conntext
namespace CRUDMaui.Data
{
    public class appContext : DbContext
    {
        // Constructor con opciones (necesario para DI)
        public appContext(DbContextOptions<appContext> options)
            : base(options) { }

        // Tablas de la Base de Datos
        public DbSet<Producto> productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
    }
}