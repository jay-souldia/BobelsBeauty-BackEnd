using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using BobelsBeauty.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BobelsBeauty.Infrastructure.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(
        BobelsBeautyDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        ILogger logger)
    {
        await SeedRolesAsync(roleManager);
        await SeedAdminUserAsync(userManager, configuration, logger);
        await SeedServiceCategoriesAsync(context);
        await SeedProductsAsync(context);
        await SeedGiftCardsAsync(context);
        await SeedTrainingsAsync(context);
        await SeedOpeningHoursAsync(context);
        await SeedNotificationSettingsAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = ["Admin", "Client"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedAdminUserAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger)
    {
        var adminEmail = configuration["AdminUser:Email"] ?? "admin@bobelsbeauty.fr";
        if (await userManager.FindByEmailAsync(adminEmail) != null) return;

        // Le mot de passe vient de la configuration (User Secrets / variable d'environnement).
        // Absent → on en génère un fort, affiché une seule fois dans les logs pour le premier accès.
        var adminPassword = configuration["AdminUser:Password"];
        var generated = string.IsNullOrWhiteSpace(adminPassword);
        if (generated)
            adminPassword = GenerateStrongPassword();

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "Bobel's Beauty",
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(admin, adminPassword!);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
            if (generated)
                logger.LogWarning(
                    "Compte admin '{Email}' créé avec un mot de passe généré : {Password} — changez-le après la première connexion.",
                    adminEmail, adminPassword);
        }
        else
        {
            logger.LogError("Échec de création du compte admin : {Errors}",
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }

    private static string GenerateStrongPassword()
    {
        // Garantit au moins une majuscule, une minuscule et un chiffre (politique Identity).
        var random = Guid.NewGuid().ToString("N");
        return $"Bb{random[..10]}{random[10]}9";
    }

    private static async Task SeedServiceCategoriesAsync(BobelsBeautyDbContext context)
    {
        if (await context.ServiceCategories.AnyAsync()) return;

        var rehaussement = new ServiceCategory
        {
            Name = "Rehaussement de cil",
            Description = "Sublimez votre regard avec nos prestations de rehaussement et teinture de cils.",
            DisplayOrder = 1,
            IsActive = true,
            Services = new List<Service>
            {
                new() { Name = "Rehaussement de cils seul", Price = 45m, DurationMinutes = 35, IsActive = true,
                         Description = "Rehaussement naturel de vos cils pour un regard sublimé.",
                         ImageUrl = "https://images.unsplash.com/photo-xFvGVDp3cYE?auto=format&fit=crop&w=800&h=500" },
                new() { Name = "Teinture Cils", Price = 20m, DurationMinutes = 45, IsActive = true,
                         Description = "Teinture professionnelle pour des cils intensément colorés.",
                         ImageUrl = "https://images.unsplash.com/photo-xFvGVDp3cYE?auto=format&fit=crop&w=800&h=500&sat=-20" },
                new() { Name = "Rehaussement + teinture + soin kératine", Price = 55m, DurationMinutes = 15, IsActive = true,
                         Description = "Pack complet : rehaussement, teinture et soin nourrissant à la kératine.",
                         ImageUrl = "https://images.unsplash.com/photo-xFvGVDp3cYE?auto=format&fit=crop&w=800&h=500&sepia=20" }
            }
        };

        var mains = new ServiceCategory
        {
            Name = "Beauté des mains",
            Description = "Manucures soignées pour des mains parfaites.",
            DisplayOrder = 2,
            IsActive = true,
            Services = new List<Service>
            {
                new() { Name = "Manucure Russe", Price = 24m, DurationMinutes = 40, IsActive = true,
                         Description = "Manucure Russe pour des mains parfaites, technique professionnelle.",
                         ImageUrl = "https://images.unsplash.com/photo-mCbn4FpNhZg?auto=format&fit=crop&w=800&h=500" },
                new() { Name = "Manucure Express", Price = 15m, DurationMinutes = 15, IsActive = true,
                         Description = "Manucure rapide pour un résultat soigné en un temps record.",
                         ImageUrl = "https://images.unsplash.com/photo-r-Ej0NQmFlQ?auto=format&fit=crop&w=800&h=500" }
            }
        };

        var chablon = new ServiceCategory
        {
            Name = "Chablon/Capsules",
            Description = "Extensions et rallongements d'ongles avec chablon ou capsules.",
            DisplayOrder = 3,
            IsActive = true,
            Services = new List<Service>
            {
                new() { Name = "Rallongement au chablon ou avec capsule", Price = 70m, DurationMinutes = 115, IsActive = true,
                         Description = "Rallongement professionnel avec chablon ou capsule.",
                         ImageUrl = "https://images.unsplash.com/photo-Xf7o2W7qgP0?auto=format&fit=crop&w=800&h=500" },
                new() { Name = "Dépose autre institut + Pose gel", Price = 70m, DurationMinutes = 120, IsActive = true,
                         Description = "Dépose de la pose d'un autre institut et nouvelle pose gel.",
                         ImageUrl = "https://images.unsplash.com/photo-LUzyfImwDu0?auto=format&fit=crop&w=800&h=500" },
                new() { Name = "Pose Américaine", Price = 50m, DurationMinutes = 75, IsActive = true,
                         Description = "Pose Américaine pour un résultat naturel et élégant.",
                         ImageUrl = "https://images.unsplash.com/photo-LUzyfImwDu0?auto=format&fit=crop&w=800&h=500&sat=10" },
                new() { Name = "Dépose + Pose Américaine", Price = 55m, DurationMinutes = 90, IsActive = true,
                         Description = "Dépose complète suivie d'une nouvelle pose Américaine.",
                         ImageUrl = "https://images.unsplash.com/photo-Xf7o2W7qgP0?auto=format&fit=crop&w=800&h=500&sat=10" }
            }
        };

        var remplissage = new ServiceCategory
        {
            Name = "Remplissage",
            Description = "Remplissage gel pour entretenir vos ongles.",
            DisplayOrder = 4,
            IsActive = true,
            Services = new List<Service>
            {
                new() { Name = "Remplissage gel + couleur", Price = 57m, IsActive = true,
                         Description = "Remplissage avec gel et couleur de votre choix.",
                         ImageUrl = "https://images.unsplash.com/photo-mCbn4FpNhZg?auto=format&fit=crop&w=800&h=500&sat=20" },
                new() { Name = "Remplissage +4 semaines", Price = 62m, IsActive = true,
                         Description = "Remplissage pour les ongles de plus de 4 semaines.",
                         ImageUrl = "https://images.unsplash.com/photo-LUzyfImwDu0?auto=format&fit=crop&w=800&h=500&sat=20" }
            }
        };

        var semiPermanent = new ServiceCategory
        {
            Name = "Semi permanent",
            Description = "Vernis semi-permanent longue durée pour mains et pieds.",
            DisplayOrder = 5,
            IsActive = true,
            Services = new List<Service>
            {
                new() { Name = "Manucure + pose vernis semi permanent", Price = 30m, DurationMinutes = 45, IsActive = true,
                         Description = "Manucure complète avec pose de vernis semi-permanent.",
                         ImageUrl = "https://images.unsplash.com/photo-r-Ej0NQmFlQ?auto=format&fit=crop&w=800&h=500&sat=20" },
                new() { Name = "Pose vernis semi-permanent French / Babyboomer", Price = 35m, DurationMinutes = 60, IsActive = true,
                         Description = "Pose semi-permanent technique French ou Babyboomer.",
                         ImageUrl = "https://images.unsplash.com/photo-mCbn4FpNhZg?auto=format&fit=crop&w=800&h=500&sat=-10" }
            }
        };

        var pieds = new ServiceCategory
        {
            Name = "Pieds",
            Description = "Soins et poses vernis pour des pieds impeccables.",
            DisplayOrder = 6,
            IsActive = true,
            Services = new List<Service>
            {
                new() { Name = "Pose vernis semi-permanent pieds", Price = 30m, DurationMinutes = 45, IsActive = true,
                         Description = "Pose de vernis semi-permanent sur les pieds.",
                         ImageUrl = "https://images.unsplash.com/photo-QD_8xw1ixlc?auto=format&fit=crop&w=800&h=500" },
                new() { Name = "Pose vernis semi-permanent French/Babyboomer pieds", Price = 35m, DurationMinutes = 60, IsActive = true,
                         Description = "Technique French ou Babyboomer pour les pieds.",
                         ImageUrl = "https://images.unsplash.com/photo-QD_8xw1ixlc?auto=format&fit=crop&w=800&h=500&sat=10" }
            }
        };

        context.ServiceCategories.AddRange(rehaussement, mains, chablon, remplissage, semiPermanent, pieds);
        await context.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(BobelsBeautyDbContext context)
    {
        if (await context.ProductCategories.AnyAsync()) return;

        // ── Parfums 100 ml ────────────────────────────────────────────────────
        var parfums100 = new ProductCategory
        {
            Name = "Parfums 100 ml",
            Description = "Eaux de parfum en flacon 100 ml, longue tenue.",
            DisplayOrder = 1,
            IsActive = true,
            Products = new List<Product>
            {
                new()
                {
                    Name = "Rose Soyeuse — Eau de Parfum 100 ml",
                    Description = "Bouquet floral élégant dominé par la rose de Grasse, adouci d'une touche de pivoine et d'un fond musqué chaleureux. Tenue 8-10 h.",
                    Price = 58m, StockQuantity = 25, IsActive = true
                },
                new()
                {
                    Name = "Nuit Dorée — Eau de Parfum 100 ml",
                    Description = "Composition orientale envoûtante alliant l'ambre, la vanille bourbon et un sillage boisé de santal. Parfait pour les soirées.",
                    Price = 64m, StockQuantity = 20, IsActive = true
                },
                new()
                {
                    Name = "Éclat Citrus — Eau de Parfum 100 ml",
                    Description = "Explosion de fraîcheur avec la bergamote de Calabre, la mandarine sicilienne et un fond de vétiver fumé. Idéal au quotidien.",
                    Price = 52m, StockQuantity = 30, IsActive = true
                },
                new()
                {
                    Name = "Blanc Jasmin — Eau de Parfum 100 ml",
                    Description = "Alliance envoûtante du jasmin sambac, de l'ylang-ylang et d'un accord poudré de patchouli. Féminité absolue.",
                    Price = 59m, StockQuantity = 22, IsActive = true
                }
            }
        };

        // ── Parfums 50 ml ─────────────────────────────────────────────────────
        var parfums50 = new ProductCategory
        {
            Name = "Parfums 50 ml",
            Description = "Eaux de parfum en flacon format voyage 50 ml.",
            DisplayOrder = 2,
            IsActive = true,
            Products = new List<Product>
            {
                new()
                {
                    Name = "Cerise & Musc — Eau de Parfum 50 ml",
                    Description = "Fruit gourmand et fleurs blanches délicates se fondent dans un sillage musqué irrésistible. Doux et addictif.",
                    Price = 36m, StockQuantity = 35, IsActive = true
                },
                new()
                {
                    Name = "Boisé Oriental — Eau de Parfum 50 ml",
                    Description = "Accord masculin-féminin entre le cèdre de l'Atlas, le bois de oud premium et une pointe d'épices cardamome.",
                    Price = 42m, StockQuantity = 28, IsActive = true
                },
                new()
                {
                    Name = "Aqua Brume — Eau de Parfum 50 ml",
                    Description = "Fraîcheur aquatique et herbacée pour une sensation de légèreté. Notes de concombre, herbes marines et ambre blanc.",
                    Price = 33m, StockQuantity = 40, IsActive = true
                },
                new()
                {
                    Name = "Fleur de Coton — Eau de Parfum 50 ml",
                    Description = "Légèreté et douceur absolue. Coton chaud, musc doux et iris poudré pour une peau comme second parfum.",
                    Price = 34m, StockQuantity = 38, IsActive = true
                }
            }
        };

        // ── Crèmes pour les mains ─────────────────────────────────────────────
        var cremesMain = new ProductCategory
        {
            Name = "Crèmes pour les Mains",
            Description = "Soins ciblés pour des mains douces, nourries et protégées.",
            DisplayOrder = 3,
            IsActive = true,
            Products = new List<Product>
            {
                new()
                {
                    Name = "Crème Mains Hydratante à la Rose",
                    Description = "Formule légère non grasse enrichie en eau de rose et acide hyaluronique. Pénètre instantanément, hydrate jusqu'à 24 h.",
                    Price = 14m, StockQuantity = 50, IsActive = true
                },
                new()
                {
                    Name = "Crème Mains Nourrissante au Karité",
                    Description = "Beurre de karité éthique associé à l'huile d'argan pour nourrir en profondeur les mains sèches et abîmées. Texture veloutée.",
                    Price = 17m, StockQuantity = 45, IsActive = true
                },
                new()
                {
                    Name = "Crème Mains Réparatrice à la Glycérine",
                    Description = "Soin intensif pour mains très sèches ou gercées. Glycérine végétale et allantoïne pour une réparation visible en 3 jours.",
                    Price = 13m, StockQuantity = 55, IsActive = true
                },
                new()
                {
                    Name = "Crème Mains Anti-Âge Q10",
                    Description = "Coenzyme Q10 et rétinol encapsulé pour atténuer les taches et rides. Texture riche qui restitue fermeté et éclat.",
                    Price = 22m, StockQuantity = 32, IsActive = true
                }
            }
        };

        // ── Crèmes pour le visage ─────────────────────────────────────────────
        var cremesVisage = new ProductCategory
        {
            Name = "Crèmes pour le Visage",
            Description = "Soins visage adaptés à chaque type de peau.",
            DisplayOrder = 4,
            IsActive = true,
            Products = new List<Product>
            {
                new()
                {
                    Name = "Crème Visage Hydratante Légère SPF 20",
                    Description = "Hydratation quotidienne textures gel-crème avec protection solaire SPF 20. Convient aux peaux mixtes à normales. Sans résidu.",
                    Price = 24m, StockQuantity = 40, IsActive = true
                },
                new()
                {
                    Name = "Crème Visage Nuit Régénérante",
                    Description = "Formule nuit riche en bakuchiol naturel et huile de rosier muscat. Régénère la peau durant le sommeil pour un teint reposé.",
                    Price = 32m, StockQuantity = 30, IsActive = true
                },
                new()
                {
                    Name = "Crème Visage Anti-Rides au Rétinol",
                    Description = "Rétinol 0,3 % encapsulé pour une tolérance optimale. Estompe rides et ridules en 4 semaines. Usage soir recommandé.",
                    Price = 42m, StockQuantity = 25, IsActive = true
                },
                new()
                {
                    Name = "Crème Visage Éclat Vitamine C",
                    Description = "Vitamine C stabilisée à 15 % pour illuminer le teint, effacer les taches et stimuler la production de collagène. Résultat visible en 2 semaines.",
                    Price = 38m, StockQuantity = 28, IsActive = true
                }
            }
        };

        // ── Crèmes pour le corps ──────────────────────────────────────────────
        var cremesCorps = new ProductCategory
        {
            Name = "Crèmes pour le Corps",
            Description = "Hydratants et nourrissants corps pour une peau douce et lumineuse.",
            DisplayOrder = 5,
            IsActive = true,
            Products = new List<Product>
            {
                new()
                {
                    Name = "Crème Corps Beurre de Karité Pur",
                    Description = "Beurre de karité non raffiné à 80 % pour une nutrition intense. Peau sèche à très sèche. Fond doucement sur la peau chaude.",
                    Price = 22m, StockQuantity = 45, IsActive = true
                },
                new()
                {
                    Name = "Lait Corps à l'Amande Douce",
                    Description = "Émulsion légère enrichie en huile d'amande douce et vitamine E. Absorption ultra-rapide, peau soyeuse sans film gras.",
                    Price = 18m, StockQuantity = 55, IsActive = true
                },
                new()
                {
                    Name = "Gel Corps Raffermissant Caféine",
                    Description = "Actifs drainants à base de caféine et de centella asiatica pour raffermir et lisser la silhouette. Idéal post-sport ou post-douche.",
                    Price = 26m, StockQuantity = 35, IsActive = true
                },
                new()
                {
                    Name = "Crème Corps Hydratante Intense Acide Hyaluronique",
                    Description = "Acide hyaluronique poids moléculaire triple pour une hydratation multi-couches. 48 h d'hydratation garantie. Fragrance florale légère.",
                    Price = 24m, StockQuantity = 42, IsActive = true
                }
            }
        };

        // ── Gels pour ongles 50 ml ────────────────────────────────────────────
        var gelsOngles = new ProductCategory
        {
            Name = "Gels pour Ongles 50 ml",
            Description = "Gels UV/LED professionnels pour pose et finition d'ongles.",
            DisplayOrder = 6,
            IsActive = true,
            Products = new List<Product>
            {
                new()
                {
                    Name = "Gel UV Construction Transparent 50 ml",
                    Description = "Gel bâtisseur ultra-transparent pour rallongement ou renforcement. Viscosité moyenne, auto-nivellant. Cure sous lampe UV/LED en 60 s.",
                    Price = 24m, StockQuantity = 60, IsActive = true
                },
                new()
                {
                    Name = "Gel UV French Rosé 50 ml",
                    Description = "Teinte rosé naturel pour un effet french classique ou babyboomer. Gel opaque, couvrant, sans bullage. Solidité extrême.",
                    Price = 24m, StockQuantity = 55, IsActive = true
                },
                new()
                {
                    Name = "Top Coat Gel Finition Brillant 50 ml",
                    Description = "Finition effet miroir brillant longue durée. Sans dispersion, anti-jaunissement. Scelle la couleur et protège jusqu'à 4 semaines.",
                    Price = 20m, StockQuantity = 70, IsActive = true
                },
                new()
                {
                    Name = "Gel Bâtisseur Nude 50 ml",
                    Description = "Teinte nude universelle pour un résultat naturel discret. Idéal comme base ou pour la technique chablon. Adhérence maximale.",
                    Price = 24m, StockQuantity = 58, IsActive = true
                }
            }
        };

        context.ProductCategories.AddRange(
            parfums100, parfums50,
            cremesMain, cremesVisage, cremesCorps,
            gelsOngles);

        await context.SaveChangesAsync();
    }

    private static async Task SeedGiftCardsAsync(BobelsBeautyDbContext context)
    {
        if (await context.GiftCards.AnyAsync()) return;

        var amounts = new[] { 20m, 35m, 45m, 50m, 70m, 80m, 100m };

        var giftCards = amounts.Select(amount => new GiftCard
        {
            Name        = $"Carte cadeau {amount:0} €",
            Description = $"Carte cadeau Bobels Beauty d'une valeur de {amount:0} €, à offrir pour toutes nos prestations et produits.",
            ImageUrl    = null,
            Price       = amount,
            IsActive    = true
        }).ToList();

        context.GiftCards.AddRange(giftCards);
        await context.SaveChangesAsync();
    }

    private static async Task SeedTrainingsAsync(BobelsBeautyDbContext context)
    {
        if (await context.Trainings.AnyAsync()) return;

        var trainings = new List<Training>
        {
            new()
            {
                Name          = "Formation Onglerie Débutante",
                Type          = TrainingType.Onglerie,
                Description   = "Formation complète pour les débutantes souhaitant maîtriser les bases de l'onglerie professionnelle. Vous apprendrez la préparation des ongles, la pose de gel, la manucure russe et les finitions.",
                Programme     = "Jour 1 : anatomie de l'ongle, matériel et hygiène, préparation et lime électrique.\nJour 2 : pose gel UV/LED, techniques de couleur et french.\nJour 3 : manucure russe, nail art basique et gestion clientèle.",
                Prerequisites = "Aucun prérequis. Formation ouverte à toutes.",
                DurationHours = 21,
                Price         = 490m,
                IsActive      = true
            },
            new()
            {
                Name          = "Formation Nail Art & Techniques Avancées",
                Type          = TrainingType.Onglerie,
                Description   = "Perfectionnez votre maîtrise de l'onglerie avec des techniques avancées : baby boomer, ombre, marbling, chrome et nail art géométrique. Idéal pour les techniciennes déjà expérimentées.",
                Programme     = "Matin : techniques ombre & baby boomer en gel.\nAprès-midi : nail art chrome, marbling eau et effets géométriques.\nSession pratique sur modèles réels.",
                Prerequisites = "Maîtriser les bases de la pose gel. Une expérience minimum de 6 mois est recommandée.",
                DurationHours = 8,
                Price         = 280m,
                IsActive      = true
            },
            new()
            {
                Name          = "Formation Rehaussement de Cils",
                Type          = TrainingType.RehaussementCils,
                Description   = "Apprenez la technique complète du rehaussement de cils : analyse du regard, choix des tiges, application du produit liftant et teinture. Une formation pratique pour proposer une prestation très demandée.",
                Programme     = "Théorie : structure du cil, types de regards, contre-indications et protocole hygiène.\nPratique : pose des tiges, application bande à bande, teinture et soin kératine.\nMise en situation sur modèle.",
                Prerequisites = "Aucun prérequis. Formation accessible sans expérience préalable en soins des cils.",
                DurationHours = 7,
                Price         = 320m,
                IsActive      = true
            },
            new()
            {
                Name          = "Formation Rehaussement + Teinture & Soin Kératine",
                Type          = TrainingType.RehaussementCils,
                Description   = "Formation de perfectionnement axée sur la combinaison rehaussement, teinture et soin kératine. Maîtrisez le protocole complet en une seule session pour offrir un résultat optimal à votre clientèle.",
                Programme     = "Révision du protocole rehaussement.\nApplication de la teinture sans débordement.\nPose du masque kératine et finitions.\nGestion du temps en cabine.",
                Prerequisites = "Avoir suivi une formation rehaussement de cils ou posséder une expérience équivalente.",
                DurationHours = 4,
                Price         = 195m,
                IsActive      = true
            },
            new()
            {
                Name          = "Formation Extension de Cils — Volume Russe",
                Type          = TrainingType.ExtensionCils,
                Description   = "Maîtrisez la technique du Volume Russe : création de bouquets (fans) de 2D à 10D, isolation parfaite et collage précis. Une formation intensive qui vous permettra de proposer une prestation haut de gamme très prisée.",
                Programme     = "Jour 1 : théorie (types de cils, adhésifs, santé oculaire), exercices de création de fans sur bandes.\nJour 2 : application complète sur modèle, corrections, retouches et aftercare client.\nJour 3 : mise en situation autonome et évaluation.",
                Prerequisites = "Maîtrise de la pose cil à cil classique obligatoire. Minimum 1 an d'expérience en extension de cils.",
                DurationHours = 21,
                Price         = 590m,
                IsActive      = true
            }
        };

        context.Trainings.AddRange(trainings);
        await context.SaveChangesAsync();
    }

    private static async Task SeedOpeningHoursAsync(BobelsBeautyDbContext context)
    {
        if (await context.OpeningHours.AnyAsync()) return;

        var hours = new List<OpeningHour>();
        for (int day = 0; day <= 6; day++)
        {
            hours.Add(new OpeningHour
            {
                DayOfWeek = day,
                OpenTime = day == 6 ? null : new TimeOnly(9, 0),    // Dimanche fermé
                CloseTime = day == 6 ? null : new TimeOnly(18, 0),
                IsClosed = day == 6
            });
        }

        context.OpeningHours.AddRange(hours);
        await context.SaveChangesAsync();
    }

    private static async Task SeedNotificationSettingsAsync(BobelsBeautyDbContext context)
    {
        if (await context.NotificationSettings.AnyAsync()) return;

        context.NotificationSettings.Add(new NotificationSettings
        {
            ReminderDaysBefore = 1,
            ReminderHoursBefore = 2,
            CancellationDeadlineHours = 24,
            MinBookingAdvanceHours = 2
        });

        await context.SaveChangesAsync();
    }
}
