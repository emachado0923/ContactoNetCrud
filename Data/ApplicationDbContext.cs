
using Microsoft.EntityFrameworkCore;
using ProyectoEjemploMVC.Models;

namespace ProyectoEjemploMVC.Data
{
    public class ApplicationDbContext:DbContext
    {    
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {            
        }
        public DbSet<Contacto> Contactos { get; set; }
    
    }
}