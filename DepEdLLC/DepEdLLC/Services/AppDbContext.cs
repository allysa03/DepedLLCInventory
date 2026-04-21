using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }

        public DbSet<UsersRole> UsersRoles { get; set; } = null!;
        public DbSet<User> Users { get; set; }

        public DbSet<OfficeWithHeadDapper> OfficeWithHeadDapper { get; set; }
        public DbSet<PersonnelDropdownDapper> PersonnelDropdownDapper { get; set; }
        public DbSet<UACSDropDownDapper> UACSDropDownDapper { get; set; }
        public DbSet<OfficePersonnelListDapper> OfficePersonnelListDapper { get; set; }
        public DbSet<OfficeEquipmentListDapper> OfficeEquipmentListDapper { get; set; }
        public DbSet<PersonnelListDapper> PersonnelListDapper { get; set; } // NEW ADDED
        public DbSet<PositionDropdownDapper> PositionDropdownDapper { get; set; }
        public DbSet<OfficeDropdownDapper> OfficeDropdownDapper { get; set; }
        public DbSet<AccountingRecord> AccountingRecord { get; set; }
        public DbSet<UserListDapper> UserListDapper { get; set; }
        public DbSet<UserProfileDapper> userProfileDappers { get; set; }

        public DbSet<Office> Offices { get; set; } = null!;
        public DbSet<Personnel> Personnel { get; set; } = null!;
        public DbSet<PositionsModel> PositionsModel { get; set; } = null!;
        public DbSet<OfficeTransferRequestModel> TransferRequests { get; set; } = null!;

        public DbSet <NotificationsModel> notifications { get; set; } = null!;
        public DbSet<PurchaseRequestListView> purchaseRequestListViews { get; set; } = null!;
        public DbSet<PurchaseRequest> purchaseRequests { get; set; } = null!;

        public DbSet<MaterialRequestForm> MaterialRequests { get; set; } // for MRF
        public DbSet<MrfListView> MrfListViews { get; set; } // for MRF list view
        public DbSet<UnitDropdownDapper> UnitDropdownDapper { get; set; }

        public DbSet<PurchaseRequestItem> purchaseRequestItems { get; set; } = null!;

        public DbSet<DBSeriesFormatSetting> SeriesFormatSettings { get; set; } // for settings

        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<AccoutingRecordCreate> newRecordCreates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Office>().ToTable("offices");
            modelBuilder.Entity<Personnel>().ToTable("personnel");
            modelBuilder.Entity<OfficeTransferRequestModel>().ToTable("transfer_requests");
            modelBuilder.Entity<NotificationsModel>().ToTable("tbl_notifications");
            modelBuilder.Entity<OfficeWithHeadDapper>().HasNoKey();
            modelBuilder.Entity<OfficePersonnelListDapper>().HasNoKey();
            modelBuilder.Entity<OfficeEquipmentListDapper>().HasNoKey();

            modelBuilder.Entity<UserProfileDapper>().HasNoKey();

            modelBuilder.Entity<PersonnelListDapper>().HasNoKey();
            modelBuilder.Entity<PositionDropdownDapper>().HasNoKey();
            modelBuilder.Entity<OfficeDropdownDapper>().HasNoKey();
            modelBuilder.Entity<AccountingRecord>().HasNoKey();
            modelBuilder.Entity<UACSDropDownDapper>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }
    }
}