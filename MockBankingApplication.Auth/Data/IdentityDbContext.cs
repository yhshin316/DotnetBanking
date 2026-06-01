using Microsoft.EntityFrameworkCore;
using MockBankingApplication.Auth.Models;

namespace MockBankingApplication.Auth.Data
{
    public class IdentityDbContext : DbContext
    {
        // 🌟 CRITICAL: Make sure <IdentityDbContext> is explicitly written right here!
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}