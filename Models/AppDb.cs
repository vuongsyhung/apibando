using Microsoft.EntityFrameworkCore;

namespace TaxiAppAPI.Models
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> opt) : base(opt) { }

        // Domain
        public DbSet<DriverProfile> DriverProfiles => Set<DriverProfile>();
        public DbSet<RideRequest> RideRequests => Set<RideRequest>();

        // Auth
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        // GPS
        public DbSet<DriverPosition> DriverPositions => Set<DriverPosition>();
        public DbSet<DriverCurrent> DriverCurrents => Set<DriverCurrent>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // DriverProfile
            b.Entity<DriverProfile>().HasIndex(x => x.NationalId).IsUnique();
            b.Entity<DriverProfile>().HasIndex(x => x.LicensePlate).IsUnique();
            b.Entity<DriverProfile>().HasIndex(x => x.Phone).IsUnique();  // mỗi số 1 hồ sơ
            // Nếu mỗi tài khoản chỉ có 1 hồ sơ:
            // b.Entity<DriverProfile>().HasIndex(x => x.UserId).IsUnique();
            b.Entity<DriverProfile>()
                .HasOne(d => d.User)
                .WithMany() // hoặc .WithOne() nếu muốn 1-1 chặt
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppUser
            b.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
            b.Entity<AppUser>().HasIndex(x => x.Phone).IsUnique();

            // RefreshToken
            b.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<RefreshToken>().HasIndex(rt => rt.Token).IsUnique();


            // Index phục vụ truy vấn theo DeviceKey và thời gian
            b.Entity<DriverPosition>()
                .HasIndex(x => new { x.DeviceKey, x.TsUtc });

            b.Entity<DriverCurrent>()
                .HasKey(x => x.DeviceKey);

            // Đặt xe 
            b.Entity<RideRequest>(e =>
            {
                e.HasIndex(x => x.CustomerPhone);
                e.HasIndex(x => x.RequesterPhone);
                e.HasIndex(x => x.PayerPhone);
                e.Property(x => x.FareAmount).HasPrecision(18, 2);
            });
        }
    }
}


    
    

