using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ATIVIDADEP2.Models;

namespace ATIVIDADEP2.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

public DbSet<ATIVIDADEP2.Models.Produto> Produto { get; set; } = default!;
}
