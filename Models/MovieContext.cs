namespace Mission06_Pinkney.Models;
using Microsoft.EntityFrameworkCore;

public class MovieContext : DbContext
{
    public MovieContext(DbContextOptions<MovieContext> options) : base(options)
    {
        
    }
    
    public DbSet<Movie> Movies { get; set; }
    
    public DbSet<Category> Categories { get; set; }
}