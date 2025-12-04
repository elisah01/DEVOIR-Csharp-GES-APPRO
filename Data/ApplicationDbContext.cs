using Microsoft.EntityFrameworkCore;
using GES_APPRO.Models;

namespace GES_APPRO.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Approvisionnement> Approvisionnements { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<ApprovisionnementArticle> ApprovisionnementArticles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApprovisionnementArticle>()
                .HasOne(aa => aa.Approvisionnement)
                .WithMany(a => a.ApprovisionnementArticles)
                .HasForeignKey(aa => aa.ApprovisionnementId);

            builder.Entity<ApprovisionnementArticle>()
                .HasOne(aa => aa.Article)
                .WithMany(a => a.ApprovisionnementArticles)
                .HasForeignKey(aa => aa.ArticleId);
        }
    }
}
