namespace Infinity.Ers.IdentityServer.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Infinity.Ers.IdentityServer.Data.InfinityIdentityDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Infinity.Ers.IdentityServer.Data.InfinityIdentityDbContext";
        }

        protected override void Seed(Infinity.Ers.IdentityServer.Data.InfinityIdentityDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
            //  to avoid creating duplicate seed data.
        }
    }
}
