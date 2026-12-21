
using MessagingApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MessagingApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Message> Messages { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationParticipant> ConversationParticipants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Primary key
            modelBuilder.Entity<ConversationParticipant>()
                .HasKey(p => new
                {
                    p.ConversationId,
                    p.UserId
                });

            // Find conversations belonging to a user
            modelBuilder.Entity<ConversationParticipant>()
                .HasIndex(p => p.UserId);

            // Retrieve messages within a conversation in chronological order
            modelBuilder.Entity<Message>()
                .HasIndex(m => new
                {
                    m.ConversationId,
                    m.CreatedAt,
                    m.Id
                });

            // Order conversations by creation date
            modelBuilder.Entity<Conversation>()
                .HasIndex(c => c.CreatedAt);

            modelBuilder.Entity<Conversation>()
                .HasIndex(c => new
                {
                    c.PetReportId,
                    c.User1Id,
                    c.User2Id
                })
                .IsUnique();
        }
    }
}
