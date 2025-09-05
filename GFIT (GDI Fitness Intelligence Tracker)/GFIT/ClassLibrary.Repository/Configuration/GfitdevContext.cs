using System;
using System.Collections.Generic;
using ClassLibrary.Domain.Administration;
using ClassLibrary.Domain.Gym;
using ClassLibrary.Domain.Utility;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repository;

public partial class GfitdevContext : DbContext
{
    public GfitdevContext()
    {
    }

    public GfitdevContext(DbContextOptions<GfitdevContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<DateDimension> DateDimensions { get; set; }

    public virtual DbSet<DateDimensionHoliday> DateDimensionHolidays { get; set; }

    public virtual DbSet<ExerciseMaster> ExerciseMasters { get; set; }

    public virtual DbSet<LocationMaster> LocationMasters { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<MemberExercise> MemberExercises { get; set; }

    public virtual DbSet<MemberExerciseInstance> MemberExerciseInstances { get; set; }

    public virtual DbSet<PackageMaster> PackageMasters { get; set; }

    public virtual DbSet<Reference> References { get; set; }

    public virtual DbSet<ReferenceItem> ReferenceItems { get; set; }

    public virtual DbSet<Trainer> Trainers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserClaim> UserClaims { get; set; }

    public virtual DbSet<UserConversation> UserConversations { get; set; }

    public virtual DbSet<UserConversationMessage> UserConversationMessages { get; set; }

    public virtual DbSet<UserConversationParticipant> UserConversationParticipants { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=win2022ggvm3.centralindia.cloudapp.azure.com,1433;User ID=sa;Password=Testdb99!!;Initial Catalog=GFITDEV; TrustServerCertificate=True; Encrypt=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("AuditLog", "Utility");

            entity.HasIndex(e => e.Ci, "CI_AuditLog")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => e.EntityKey, "IX_AuditLog_EntityKey").IsDescending();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Action)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Data).IsUnicode(false);
            entity.Property(e => e.Entity)
                .HasMaxLength(64)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DateDimension>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DateDime__3214EC07733BE0FC");

            entity.ToTable("DateDimension", "Utility");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DaySuffix)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Mmyyyy)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MMYYYY");
            entity.Property(e => e.MonthName)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MonthYear)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.QuarterName)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.WeekDayName)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DateDimensionHoliday>(entity =>
        {
            entity.HasKey(e => new { e.DateDimensionId, e.Text });

            entity.ToTable("DateDimensionHoliday", "Utility");

            entity.Property(e => e.Text)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.DateDimension).WithMany(p => p.DateDimensionHolidays)
                .HasForeignKey(d => d.DateDimensionId)
                .HasConstraintName("FK_DateDimensionHoliday_DateDimension");
        });

        modelBuilder.Entity<ExerciseMaster>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_Exercise")
                .IsClustered(false);

            entity.ToTable("ExerciseMaster", "Utility");

            entity.HasIndex(e => e.Ci, "CI_Exercise")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.Name, e.ExerciseTypeId }, "UQ_Location_Name_ExerciseType").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.Equipment).HasMaxLength(512);
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Udf1)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.Udf2)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.Udf3)
                .HasMaxLength(512)
                .IsUnicode(false);

            entity.HasOne(d => d.ExerciseType).WithMany(p => p.ExerciseMasters)
                .HasForeignKey(d => d.ExerciseTypeId)
                .HasConstraintName("FK_ExerciseMaster_ReferenceItem_ExerciseType");
        });

        modelBuilder.Entity<LocationMaster>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_Location")
                .IsClustered(false);

            entity.ToTable("LocationMaster", "Utility");

            entity.HasIndex(e => e.Ci, "CI_Location")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => e.Name, "UQ_Location_Name").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Address1)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Address2)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.City)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.State)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Udf1)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.Udf2)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.Udf3)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.Zip)
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("Member", "Gym", tb => tb.HasTrigger("TrigMemberChanged"));

            entity.HasIndex(e => e.Ci, "CI_Member")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.UserId, e.PackageId, e.StartDate, e.EndDate }, "UQ_Member_User_Package_Start_End").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.AutoRenew).HasDefaultValue(true);
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Package).WithMany(p => p.Members)
                .HasForeignKey(d => d.PackageId)
                .HasConstraintName("FK_Member_Package");

            entity.HasOne(d => d.Trainer).WithMany(p => p.Members)
                .HasForeignKey(d => d.TrainerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Member_Trainer");

            entity.HasOne(d => d.User).WithMany(p => p.Members)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Member_User");
        });

        modelBuilder.Entity<MemberExercise>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("MemberExercise", "Gym");

            entity.HasIndex(e => e.Ci, "CI_MemberExercise")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.MemberId, e.ExerciseId, e.ScheduleTypeId }, "UQ_MemberExercise_Member_Exercise_ScheduleType").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Exercise).WithMany(p => p.MemberExercises)
                .HasForeignKey(d => d.ExerciseId)
                .HasConstraintName("FK_MemberExercise_Exercise");

            entity.HasOne(d => d.Member).WithMany(p => p.MemberExercises)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK_MemberExercise_Member");

            entity.HasOne(d => d.ScheduleType).WithMany(p => p.MemberExercises)
                .HasForeignKey(d => d.ScheduleTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MemberExercise_ReferenceItem_ScheduleType");
        });

        modelBuilder.Entity<MemberExerciseInstance>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("MemberExerciseInstance", "Gym");

            entity.HasIndex(e => e.Ci, "CI_MemberExerciseInstance")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.MemberExerciseId, e.InstanceDate }, "UQ_MemberExerciseInstance_MemberExercise_InstanceDate").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InstanceDate).HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.MemberExercise).WithMany(p => p.MemberExerciseInstances)
                .HasForeignKey(d => d.MemberExerciseId)
                .HasConstraintName("FK_MemberExerciseInstance_MemberExercise");
        });

        modelBuilder.Entity<PackageMaster>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("PackageMaster", "Utility");

            entity.HasIndex(e => e.Ci, "CI_PackageMaster")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.LocationId, e.Name }, "UQ_PackageMaster_Location_Name").IsUnique();

            entity.HasIndex(e => new { e.LocationId, e.PackageTypeId }, "UQ_PackageMaster_Location_PackageType").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.BarCode).HasMaxLength(512);
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.Cost).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(1028);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.PictureBlobUrl).HasMaxLength(1024);
            entity.Property(e => e.PictureHeader).HasMaxLength(256);
            entity.Property(e => e.Taxable).HasDefaultValue(true);
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Location).WithMany(p => p.PackageMasters)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PackageMaster_LocationMaster_Location");

            entity.HasOne(d => d.PackageType).WithMany(p => p.PackageMasters)
                .HasForeignKey(d => d.PackageTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PackageMaster_ReferenceItem_PackageType");
        });

        modelBuilder.Entity<Reference>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("Reference", "Utility");

            entity.HasIndex(e => e.Ci, "CI_Reference")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => e.Name, "UQ_Reference").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.Name).HasMaxLength(256);
        });

        modelBuilder.Entity<ReferenceItem>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("ReferenceItem", "Utility");

            entity.HasIndex(e => e.Ci, "CI_ReferenceItem")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.ReferenceId, e.Code }, "UQ_ReferenceItem").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.Code).HasMaxLength(256);
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Reference).WithMany(p => p.ReferenceItems)
                .HasForeignKey(d => d.ReferenceId)
                .HasConstraintName("FK_ReferenceItem_Reference");
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("Trainer", "Gym", tb => tb.HasTrigger("TrigTrainerChanged"));

            entity.HasIndex(e => e.Ci, "CI_Trainer")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.UserId, e.LocationId }, "UQ_Trainer_User_Location").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Location).WithMany(p => p.Trainers)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_Trainer_Location");

            entity.HasOne(d => d.User).WithMany(p => p.Trainers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Trainer_User");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("User", "Administration", tb => tb.HasTrigger("TrigUserChanged"));

            entity.HasIndex(e => e.Ci, "CI_User")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => e.UserName, "IX_User_UserName").IsDescending();

            entity.HasIndex(e => e.PhoneNumber, "UQ_User_PhoneNumber").IsUnique();

            entity.HasIndex(e => e.UserName, "UQ_User_UserName").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccessFailedCount).HasDefaultValue(0);
            entity.Property(e => e.Address1)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Address2)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.BarCode).HasMaxLength(512);
            entity.Property(e => e.ChangedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.City)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.EmailConfirmed).HasDefaultValue(false);
            entity.Property(e => e.FirstName).HasMaxLength(256);
            entity.Property(e => e.LastName).HasMaxLength(256);
            entity.Property(e => e.LockoutEnabled).HasDefaultValue(false);
            entity.Property(e => e.LockoutEndDateUtc).HasColumnType("datetime");
            entity.Property(e => e.MiddleName).HasMaxLength(256);
            entity.Property(e => e.PhoneNumber).HasMaxLength(256);
            entity.Property(e => e.PictureBlobUrl).HasMaxLength(1024);
            entity.Property(e => e.PictureHeader).HasMaxLength(256);
            entity.Property(e => e.PrefferedName).HasMaxLength(256);
            entity.Property(e => e.Salt)
                .HasMaxLength(2048)
                .IsUnicode(false);
            entity.Property(e => e.State)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);
            entity.Property(e => e.UserName).HasMaxLength(256);
            entity.Property(e => e.Zip)
                .HasMaxLength(256)
                .IsUnicode(false);

            entity.HasOne(d => d.Gender).WithMany(p => p.Users)
                .HasForeignKey(d => d.GenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_ReferenceItem_Gender");
        });

        modelBuilder.Entity<UserClaim>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ClaimType, e.ClaimValue }).IsClustered(false);

            entity.ToTable("UserClaim", "Administration", tb => tb.HasTrigger("TrigUserClaimDeleted"));

            entity.HasIndex(e => e.Ci, "CI_UserClaim")
                .IsUnique()
                .IsClustered();

            entity.HasIndex(e => new { e.UserId, e.ClaimValue }, "IX_UserClaim_User_ClaimValue");

            entity.Property(e => e.ClaimType)
                .HasMaxLength(256)
                .HasDefaultValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            entity.Property(e => e.ClaimValue)
                .HasMaxLength(256)
                .HasDefaultValue("PROSPECT");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();

            entity.HasOne(d => d.User).WithMany(p => p.UserClaims)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserClaim_User");
        });

        modelBuilder.Entity<UserConversation>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("UserConversation", "Administration");

            entity.HasIndex(e => e.Ci, "CI_UserConversation")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.ConversationType).WithMany(p => p.UserConversations)
                .HasForeignKey(d => d.ConversationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserConversation_ReferenceItem_ConversationType");
        });

        modelBuilder.Entity<UserConversationMessage>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("UserConversationMessage", "Administration");

            entity.HasIndex(e => e.Ci, "CI_UserConversationMessage")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.AttachmentHeader).HasMaxLength(256);
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SentDate).HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Conversation).WithMany(p => p.UserConversationMessages)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_UserConversationMessage_UserConversation");

            entity.HasOne(d => d.Sender).WithMany(p => p.UserConversationMessages)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK_UserConversationMessage_User_Sender");
        });

        modelBuilder.Entity<UserConversationParticipant>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.ToTable("UserConversationParticipant", "Administration");

            entity.HasIndex(e => e.Ci, "CI_UserConversationParticipant")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOnUtc).HasColumnType("datetime");
            entity.Property(e => e.Ci).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedOnUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Udf1).HasMaxLength(512);
            entity.Property(e => e.Udf2).HasMaxLength(512);
            entity.Property(e => e.Udf3).HasMaxLength(512);

            entity.HasOne(d => d.Conversation).WithMany(p => p.UserConversationParticipants)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_UserConversationParticipant_UserConversation");

            entity.HasOne(d => d.LastReadMessage).WithMany(p => p.UserConversationParticipants)
                .HasForeignKey(d => d.LastReadMessageId)
                .HasConstraintName("FK_UserConversationParticipant_UserConversationMessage_LastReadMessage");

            entity.HasOne(d => d.Participant).WithMany(p => p.UserConversationParticipants)
                .HasForeignKey(d => d.ParticipantId)
                .HasConstraintName("FK_UserConversationParticipant_User_Participant");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
