using DemoFinca.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;


namespace DemoFinca.Datos.Contexto;


//La puertas hacia PostgresSQL: dice qué tablas existen.
public class AppDbContext : DbContext
{

    //Recibe la configuracion (a que base conectarse) desde Program.cs.
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones) 
    { 

    }

    // La tabla de categorías.
    public DbSet<Categoria> Categorias { get; set; }
}