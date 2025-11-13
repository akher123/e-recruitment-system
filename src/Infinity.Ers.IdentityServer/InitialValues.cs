using System;
using System.Collections.Generic;
using System.Linq;
using IdentityServer3.EntityFramework;

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Infinity.Ers.IdentityServer.Data;
using Infinity.Ers.IdentityServer.Models;

namespace Infinity.Ers.IdentityServer.IdentityServer
{
    public class InitialValues
    {
        public static void ConfigureInitValues(EntityFrameworkServiceOptions options)
        {
            ConfigureLanguage(options);
            ConfigureRoles(options);
            ConfigureUsers(options);
        }

        private static void ConfigureLanguage(EntityFrameworkServiceOptions options)
        {
            using (InfinityIdentityDbContext db = new InfinityIdentityDbContext("Administration"))
            {
                if (!db.Languages.Any())
                {
                    List<Language> languages = new List<Language>
                    {
                        new Language {CultureCode = "en-US", DisplayName = "English" },
                        new Language {CultureCode="sv-SE", DisplayName = "Swedish" }
                    };

                    foreach (Language language in languages)
                    {
                        db.Languages.Add(language);
                    }
                    db.SaveChanges();
                }
            }
        }

        private static void ConfigureRoles(EntityFrameworkServiceOptions options)
        {
            using (InfinityIdentityDbContext context = new InfinityIdentityDbContext("Administration"))
            {
                IdentityUserRole identityUserRole = new IdentityUserRole();

                if (!context.Roles.Any())
                {
                    context.Roles.Add(new Role { Id = Guid.NewGuid().ToString(), Name =Roles.SuperAdmin });
                    context.Roles.Add(new Role { Id = Guid.NewGuid().ToString(), Name = Roles.Admin });
                    context.Roles.Add(new Role { Id = Guid.NewGuid().ToString(), Name = Roles.User });
                    context.SaveChanges();
                }
            }
        }

        private static async void ConfigureUsers(EntityFrameworkServiceOptions options)
        {
            using (InfinityIdentityDbContext context = new InfinityIdentityDbContext("Administration"))
            {
                if (!context.Users.Any())
                {
                    Role role = context.Roles.FirstOrDefault();

                    User sa = new User
                    {
                        UserName = "sa",
                        FirstName = "Itolk",
                        LastName = "SuperAdmin",
                        CultureCode = "en-US",
                        Email = "superadmin@itolk.net",
                        IsActive = true
                    };

                    using (var store = new UserStore(context))
                    {
                        using (var userManager = new UserManager(store))
                        {
                            IdentityResult result = await userManager.CreateAsync(sa, "Admin123");

                            if (result.Succeeded)
                            {
                                var currentUser = userManager.FindByName(sa.UserName);

                                var roleresult = userManager.AddToRole(sa.Id, "SuperAdmin");
                            }
                        }
                    }
                }
            }
        }
    }
}