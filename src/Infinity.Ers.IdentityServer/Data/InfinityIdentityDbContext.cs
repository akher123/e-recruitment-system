using System.Data.Entity;

using Microsoft.AspNet.Identity.EntityFramework;
using Infinity.Ers.IdentityServer.Models;

namespace Infinity.Ers.IdentityServer.Data
{
    public class InfinityIdentityDbContext : IdentityDbContext<User, Role, string, IdentityUserLogin, IdentityUserRole, IdentityUserClaim>
    {
        private readonly string schemaName;

        public InfinityIdentityDbContext()
          : base("InfinityIdentityEntities")
        {
        }
        public InfinityIdentityDbContext(string schemaName)
            : base("InfinityIdentityEntities")
        {
            this.schemaName = schemaName;
        }

        public virtual DbSet<Language> Languages { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // You can globally assign schema here
            if (!string.IsNullOrWhiteSpace("Administration"))
            {
                modelBuilder.HasDefaultSchema("Administration");
            }
        }
    }
}