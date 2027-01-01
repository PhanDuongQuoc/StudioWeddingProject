using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StudioWeddingServer.Models;

public partial class StudioWeddingDbContext : DbContext
{
    public StudioWeddingDbContext(DbContextOptions<StudioWeddingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AboutTimeline> AboutTimelines { get; set; }

    public virtual DbSet<AboutU> AboutUs { get; set; }

    public virtual DbSet<Album> Albums { get; set; }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<BookingItem> BookingItems { get; set; }

    public virtual DbSet<ContactRequest> ContactRequests { get; set; }

    public virtual DbSet<CoupleWedding> CoupleWeddings { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<ImageBanner> ImageBanners { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<PackageService> PackageServices { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Photo> Photos { get; set; }

    public virtual DbSet<PortfolioCategory> PortfolioCategories { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserNotificationRead> UserNotificationReads { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<VideoCategory> VideoCategories { get; set; }

    public virtual DbSet<WeddingRsvp> WeddingRsvps { get; set; }

    public virtual DbSet<WeddingTemplate> WeddingTemplates { get; set; }

    public virtual DbSet<WeddingVideo> WeddingVideos { get; set; }

    public virtual DbSet<WeddingWish> WeddingWishes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<AboutTimeline>(entity =>
        {
            entity.HasKey(e => e.TimelineId).HasName("about_timelines_pkey");

            entity.ToTable("about_timelines");

            entity.HasIndex(e => e.AboutId, "idx_about_timelines_about_id");

            entity.Property(e => e.TimelineId).HasColumnName("timeline_id");
            entity.Property(e => e.AboutId).HasColumnName("about_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .HasColumnName("year");

            entity.HasOne(d => d.About).WithMany(p => p.AboutTimelines)
                .HasForeignKey(d => d.AboutId)
                .HasConstraintName("fk_about_timelines_about");
        });

        modelBuilder.Entity<AboutU>(entity =>
        {
            entity.HasKey(e => e.AboutId).HasName("about_us_pkey");

            entity.ToTable("about_us");

            entity.Property(e => e.AboutId).HasColumnName("about_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.FounderName)
                .HasMaxLength(150)
                .HasColumnName("founder_name");
            entity.Property(e => e.FounderQuote).HasColumnName("founder_quote");
            entity.Property(e => e.HappyCouples)
                .HasDefaultValue(3000)
                .HasColumnName("happy_couples");
            entity.Property(e => e.HeroImageUrl).HasColumnName("hero_image_url");
            entity.Property(e => e.HeroSubtitle).HasColumnName("hero_subtitle");
            entity.Property(e => e.HeroTitle)
                .HasMaxLength(255)
                .HasColumnName("hero_title");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.SatisfactionRate)
                .HasMaxLength(50)
                .HasDefaultValueSql("'99.8%'::character varying")
                .HasColumnName("satisfaction_rate");
            entity.Property(e => e.StoryContent).HasColumnName("story_content");
            entity.Property(e => e.StoryImageUrl).HasColumnName("story_image_url");
            entity.Property(e => e.StoryTitle)
                .HasMaxLength(255)
                .HasColumnName("story_title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.YearsExperience)
                .HasDefaultValue(28)
                .HasColumnName("years_experience");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.AlbumId).HasName("albums_pkey");

            entity.ToTable("albums");

            entity.HasIndex(e => e.CategoryId, "idx_albums_category_id");

            entity.HasIndex(e => e.Slug, "uq_albums_slug").IsUnique();

            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CoverImageUrl).HasColumnName("cover_image_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsFeatured)
                .HasDefaultValue(false)
                .HasColumnName("is_featured");
            entity.Property(e => e.Slug)
                .HasMaxLength(220)
                .HasColumnName("slug");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Category).WithMany(p => p.Albums)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_albums_category");
        });

        modelBuilder.Entity<Banner>(entity =>
        {
            entity.HasKey(e => e.BannerId).HasName("banners_pkey");

            entity.ToTable("banners");

            entity.Property(e => e.BannerId).HasColumnName("banner_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LinkUrl).HasColumnName("link_url");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("bookings_pkey");

            entity.ToTable("bookings");

            entity.HasIndex(e => e.CustomerId, "idx_bookings_customer_id");

            entity.HasIndex(e => e.EventDate, "idx_bookings_event_date");

            entity.HasIndex(e => e.Status, "idx_bookings_status");

            entity.HasIndex(e => e.BookingCode, "uq_bookings_code").IsUnique();

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.BookingCode)
                .HasMaxLength(50)
                .HasColumnName("booking_code");
            entity.Property(e => e.BookingDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("booking_date");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.DepositAmount)
                .HasPrecision(15, 2)
                .HasColumnName("deposit_amount");
            entity.Property(e => e.DiscountAmount)
                .HasPrecision(15, 2)
                .HasColumnName("discount_amount");
            entity.Property(e => e.EventDate).HasColumnName("event_date");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Subtotal)
                .HasPrecision(15, 2)
                .HasColumnName("subtotal");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(15, 2)
                .HasColumnName("total_amount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Customer).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bookings_customer");
        });

        modelBuilder.Entity<BookingItem>(entity =>
        {
            entity.HasKey(e => e.BookingItemId).HasName("booking_items_pkey");

            entity.ToTable("booking_items");

            entity.HasIndex(e => e.BookingId, "idx_booking_items_booking_id");

            entity.HasIndex(e => e.PackageId, "idx_booking_items_package_id");

            entity.HasIndex(e => e.ServiceId, "idx_booking_items_service_id");

            entity.Property(e => e.BookingItemId).HasColumnName("booking_item_id");
            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.ItemName)
                .HasMaxLength(255)
                .HasColumnName("item_name");
            entity.Property(e => e.PackageId).HasColumnName("package_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.TotalPrice)
                .HasPrecision(15, 2)
                .HasColumnName("total_price");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(15, 2)
                .HasColumnName("unit_price");

            entity.HasOne(d => d.Booking).WithMany(p => p.BookingItems)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("fk_booking_items_booking");

            entity.HasOne(d => d.Package).WithMany(p => p.BookingItems)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_booking_items_package");

            entity.HasOne(d => d.Service).WithMany(p => p.BookingItems)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_booking_items_service");
        });

        modelBuilder.Entity<ContactRequest>(entity =>
        {
            entity.HasKey(e => e.ContactRequestId).HasName("contact_requests_pkey");

            entity.ToTable("contact_requests");

            entity.HasIndex(e => e.Status, "idx_contact_requests_status");

            entity.Property(e => e.ContactRequestId).HasColumnName("contact_request_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.HandledAt).HasColumnName("handled_at");
            entity.Property(e => e.HandledBy).HasColumnName("handled_by");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'NEW'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Subject)
                .HasMaxLength(255)
                .HasColumnName("subject");

            entity.HasOne(d => d.HandledByNavigation).WithMany(p => p.ContactRequests)
                .HasForeignKey(d => d.HandledBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_contact_requests_user");
        });

        modelBuilder.Entity<CoupleWedding>(entity =>
        {
            entity.HasKey(e => e.WeddingId).HasName("couple_weddings_pkey");

            entity.ToTable("couple_weddings");

            entity.HasIndex(e => e.Status, "idx_couple_weddings_status");

            entity.HasIndex(e => e.TemplateId, "idx_couple_weddings_template_id");

            entity.HasIndex(e => e.UserId, "idx_couple_weddings_user_id");

            entity.HasIndex(e => e.Slug, "uq_couple_weddings_slug").IsUnique();

            entity.Property(e => e.WeddingId).HasColumnName("wedding_id");
            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.BrideName)
                .HasMaxLength(150)
                .HasColumnName("bride_name");
            entity.Property(e => e.ContentJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("content_json");
            entity.Property(e => e.CoverImageUrl).HasColumnName("cover_image_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.EventDate).HasColumnName("event_date");
            entity.Property(e => e.GroomName)
                .HasMaxLength(150)
                .HasColumnName("groom_name");
            entity.Property(e => e.MusicUrl).HasColumnName("music_url");
            entity.Property(e => e.PublishedAt).HasColumnName("published_at");
            entity.Property(e => e.Slug)
                .HasMaxLength(160)
                .HasColumnName("slug");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'DRAFT'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TemplateId).HasColumnName("template_id");
            entity.Property(e => e.Title)
                .HasMaxLength(220)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VenueAddress).HasColumnName("venue_address");
            entity.Property(e => e.VenueName)
                .HasMaxLength(255)
                .HasColumnName("venue_name");
            entity.Property(e => e.ViewCount)
                .HasDefaultValue(0)
                .HasColumnName("view_count");

            entity.HasOne(d => d.Booking).WithMany(p => p.CoupleWeddings)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_couple_weddings_booking");

            entity.HasOne(d => d.Template).WithMany(p => p.CoupleWeddings)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_couple_weddings_template");

            entity.HasOne(d => d.User).WithMany(p => p.CoupleWeddings)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_couple_weddings_user");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("customers_pkey");

            entity.ToTable("customers");

            entity.HasIndex(e => e.UserId, "idx_customers_user_id");

            entity.HasIndex(e => e.Phone, "uq_customers_phone").IsUnique();

            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Customers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_customers_user");
        });

        modelBuilder.Entity<ImageBanner>(entity =>
        {
            entity.HasKey(e => e.ImageBannerId).HasName("image_banners_pkey");

            entity.ToTable("image_banners");

            entity.HasIndex(e => e.BannerId, "idx_image_banners_banner_id");

            entity.Property(e => e.ImageBannerId).HasColumnName("image_banner_id");
            entity.Property(e => e.AltText)
                .HasMaxLength(255)
                .HasColumnName("alt_text");
            entity.Property(e => e.BannerId).HasColumnName("banner_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.MobileImageUrl).HasColumnName("mobile_image_url");

            entity.HasOne(d => d.Banner).WithMany(p => p.ImageBanners)
                .HasForeignKey(d => d.BannerId)
                .HasConstraintName("fk_image_banners_banner");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("notifications_pkey");

            entity.ToTable("notifications");

            entity.HasIndex(e => new { e.IsActive, e.TargetUserId, e.CreatedAt }, "idx_notifications_active_feed").IsDescending(false, false, true);

            entity.HasIndex(e => new { e.EventType, e.EntityId }, "idx_notifications_event_entity");

            entity.Property(e => e.NotificationId).HasColumnName("notification_id");
            entity.Property(e => e.ActionType)
                .HasMaxLength(20)
                .HasDefaultValueSql("'CREATED'::character varying")
                .HasColumnName("action_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EventType)
                .HasMaxLength(40)
                .HasColumnName("event_type");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LinkUrl)
                .HasMaxLength(255)
                .HasColumnName("link_url");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.TargetUserId).HasColumnName("target_user_id");
            entity.Property(e => e.ThumbnailUrl).HasColumnName("thumbnail_url");
            entity.Property(e => e.Title)
                .HasMaxLength(220)
                .HasColumnName("title");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NotificationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_notifications_created_by");

            entity.HasOne(d => d.TargetUser).WithMany(p => p.NotificationTargetUsers)
                .HasForeignKey(d => d.TargetUserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_notifications_target_user");
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasKey(e => e.PackageId).HasName("packages_pkey");

            entity.ToTable("packages");

            entity.HasIndex(e => e.Slug, "uq_packages_slug").IsUnique();

            entity.Property(e => e.PackageId).HasColumnName("package_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(15, 2)
                .HasColumnName("price");
            entity.Property(e => e.Slug)
                .HasMaxLength(220)
                .HasColumnName("slug");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<PackageService>(entity =>
        {
            entity.HasKey(e => new { e.PackageId, e.ServiceId }).HasName("package_services_pkey");

            entity.ToTable("package_services");

            entity.Property(e => e.PackageId).HasColumnName("package_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");

            entity.HasOne(d => d.Package).WithMany(p => p.PackageServices)
                .HasForeignKey(d => d.PackageId)
                .HasConstraintName("fk_package_services_package");

            entity.HasOne(d => d.Service).WithMany(p => p.PackageServices)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("fk_package_services_service");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("payments_pkey");

            entity.ToTable("payments");

            entity.HasIndex(e => e.BookingId, "idx_payments_booking_id");

            entity.HasIndex(e => e.PaymentStatus, "idx_payments_status");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(15, 2)
                .HasColumnName("amount");
            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(30)
                .HasColumnName("payment_method");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(30)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasColumnName("payment_status");
            entity.Property(e => e.TransactionCode)
                .HasMaxLength(150)
                .HasColumnName("transaction_code");

            entity.HasOne(d => d.Booking).WithMany(p => p.Payments)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("fk_payments_booking");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("permissions_pkey");

            entity.ToTable("permissions");

            entity.HasIndex(e => e.Name, "uq_permissions_name").IsUnique();

            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Photo>(entity =>
        {
            entity.HasKey(e => e.PhotoId).HasName("photos_pkey");

            entity.ToTable("photos");

            entity.HasIndex(e => e.AlbumId, "idx_photos_album_id");

            entity.Property(e => e.PhotoId).HasColumnName("photo_id");
            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.Caption)
                .HasMaxLength(500)
                .HasColumnName("caption");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ThumbnailUrl).HasColumnName("thumbnail_url");

            entity.HasOne(d => d.Album).WithMany(p => p.Photos)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_photos_album");
        });

        modelBuilder.Entity<PortfolioCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("portfolio_categories_pkey");

            entity.ToTable("portfolio_categories");

            entity.HasIndex(e => e.Slug, "uq_portfolio_categories_slug").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(180)
                .HasColumnName("slug");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("reviews_pkey");

            entity.ToTable("reviews");

            entity.HasIndex(e => e.BookingId, "idx_reviews_booking_id");

            entity.HasIndex(e => e.CustomerId, "idx_reviews_customer_id");

            entity.HasIndex(e => e.BookingId, "uq_reviews_booking").IsUnique();

            entity.Property(e => e.ReviewId).HasColumnName("review_id");
            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.IsApproved)
                .HasDefaultValue(false)
                .HasColumnName("is_approved");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Booking).WithOne(p => p.Review)
                .HasForeignKey<Review>(d => d.BookingId)
                .HasConstraintName("fk_reviews_booking");

            entity.HasOne(d => d.Customer).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_reviews_customer");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "uq_roles_name").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId }).HasName("role_permissions_pkey");

            entity.ToTable("role_permissions");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("assigned_at");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("fk_role_permissions_permission");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_role_permissions_role");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("services_pkey");

            entity.ToTable("services");

            entity.HasIndex(e => e.Slug, "uq_services_slug").IsUnique();

            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(15, 2)
                .HasColumnName("price");
            entity.Property(e => e.Slug)
                .HasMaxLength(220)
                .HasColumnName("slug");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "uq_users_email").IsUnique();

            entity.HasIndex(e => e.Username, "uq_users_username").IsUnique();

            entity.Property(e => e.UserId)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        modelBuilder.Entity<UserNotificationRead>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.NotificationId }).HasName("pk_user_notification_reads");

            entity.ToTable("user_notification_reads");

            entity.HasIndex(e => new { e.UserId, e.ReadAt }, "idx_unr_user_read_at").IsDescending(false, true);

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.NotificationId).HasColumnName("notification_id");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.ReadAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("read_at");

            entity.HasOne(d => d.Notification).WithMany(p => p.UserNotificationReads)
                .HasForeignKey(d => d.NotificationId)
                .HasConstraintName("fk_unr_notification");

            entity.HasOne(d => d.User).WithMany(p => p.UserNotificationReads)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_unr_user");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId }).HasName("user_roles_pkey");

            entity.ToTable("user_roles");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("assigned_at");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_user_roles_role");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_roles_user");
        });

        modelBuilder.Entity<VideoCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("video_categories_pkey");

            entity.ToTable("video_categories");

            entity.HasIndex(e => new { e.IsActive, e.DisplayOrder }, "idx_video_categories_active_order");

            entity.HasIndex(e => e.Slug, "uq_video_categories_slug").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(150)
                .HasColumnName("slug");
        });

        modelBuilder.Entity<WeddingRsvp>(entity =>
        {
            entity.HasKey(e => e.RsvpId).HasName("wedding_rsvps_pkey");

            entity.ToTable("wedding_rsvps");

            entity.HasIndex(e => new { e.WeddingId, e.CreatedAt }, "idx_wedding_rsvps_wedding_id").IsDescending(false, true);

            entity.Property(e => e.RsvpId).HasColumnName("rsvp_id");
            entity.Property(e => e.AttendanceStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ATTENDING'::character varying")
                .HasColumnName("attendance_status");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.GuestCount)
                .HasDefaultValue(1)
                .HasColumnName("guest_count");
            entity.Property(e => e.GuestName)
                .HasMaxLength(150)
                .HasColumnName("guest_name");
            entity.Property(e => e.GuestSide)
                .HasMaxLength(20)
                .HasDefaultValueSql("'BOTH'::character varying")
                .HasColumnName("guest_side");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .HasColumnName("phone");
            entity.Property(e => e.WeddingId).HasColumnName("wedding_id");

            entity.HasOne(d => d.Wedding).WithMany(p => p.WeddingRsvps)
                .HasForeignKey(d => d.WeddingId)
                .HasConstraintName("fk_wedding_rsvps_wedding");
        });

        modelBuilder.Entity<WeddingTemplate>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("wedding_templates_pkey");

            entity.ToTable("wedding_templates");

            entity.HasIndex(e => new { e.IsActive, e.DisplayOrder }, "idx_wedding_templates_active_order");

            entity.HasIndex(e => e.TemplateKey, "uq_wedding_templates_key").IsUnique();

            entity.Property(e => e.TemplateId).HasColumnName("template_id");
            entity.Property(e => e.Category)
                .HasMaxLength(80)
                .HasDefaultValueSql("'Vintage'::character varying")
                .HasColumnName("category");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DefaultConfigJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("default_config_json");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsFeatured)
                .HasDefaultValue(false)
                .HasColumnName("is_featured");
            entity.Property(e => e.IsFreeWithVip)
                .HasDefaultValue(true)
                .HasColumnName("is_free_with_vip");
            entity.Property(e => e.Name)
                .HasMaxLength(180)
                .HasColumnName("name");
            entity.Property(e => e.PreviewImageUrl).HasColumnName("preview_image_url");
            entity.Property(e => e.Price)
                .HasPrecision(15, 2)
                .HasColumnName("price");
            entity.Property(e => e.TemplateKey)
                .HasMaxLength(80)
                .HasColumnName("template_key");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<WeddingVideo>(entity =>
        {
            entity.HasKey(e => e.VideoId).HasName("wedding_videos_pkey");

            entity.ToTable("wedding_videos");

            entity.HasIndex(e => e.AlbumId, "idx_wedding_videos_album_id");

            entity.HasIndex(e => new { e.CategoryId, e.IsActive, e.DisplayOrder }, "idx_wedding_videos_category_active");

            entity.HasIndex(e => new { e.IsFeatured, e.IsActive, e.DisplayOrder }, "idx_wedding_videos_featured");

            entity.HasIndex(e => e.Slug, "uq_wedding_videos_slug").IsUnique();

            entity.Property(e => e.VideoId).HasColumnName("video_id");
            entity.Property(e => e.AlbumId).HasColumnName("album_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CoupleName)
                .HasMaxLength(150)
                .HasColumnName("couple_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue(0)
                .HasColumnName("display_order");
            entity.Property(e => e.DurationSeconds)
                .HasDefaultValue(0)
                .HasColumnName("duration_seconds");
            entity.Property(e => e.EmbedId)
                .HasMaxLength(100)
                .HasColumnName("embed_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsFeatured)
                .HasDefaultValue(false)
                .HasColumnName("is_featured");
            entity.Property(e => e.Location)
                .HasMaxLength(180)
                .HasColumnName("location");
            entity.Property(e => e.ShootDate).HasColumnName("shoot_date");
            entity.Property(e => e.Slug)
                .HasMaxLength(220)
                .HasColumnName("slug");
            entity.Property(e => e.ThumbnailUrl).HasColumnName("thumbnail_url");
            entity.Property(e => e.Title)
                .HasMaxLength(220)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.VideoSource)
                .HasMaxLength(20)
                .HasDefaultValueSql("'YOUTUBE'::character varying")
                .HasColumnName("video_source");
            entity.Property(e => e.VideoUrl).HasColumnName("video_url");
            entity.Property(e => e.ViewCount)
                .HasDefaultValue(0)
                .HasColumnName("view_count");

            entity.HasOne(d => d.Album).WithMany(p => p.WeddingVideos)
                .HasForeignKey(d => d.AlbumId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_wedding_videos_album");

            entity.HasOne(d => d.Category).WithMany(p => p.WeddingVideos)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wedding_videos_category");
        });

        modelBuilder.Entity<WeddingWish>(entity =>
        {
            entity.HasKey(e => e.WishId).HasName("wedding_wishes_pkey");

            entity.ToTable("wedding_wishes");

            entity.HasIndex(e => new { e.WeddingId, e.IsVisible, e.CreatedAt }, "idx_wedding_wishes_wedding_id").IsDescending(false, false, true);

            entity.Property(e => e.WishId).HasColumnName("wish_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.GuestName)
                .HasMaxLength(150)
                .HasColumnName("guest_name");
            entity.Property(e => e.IsVisible)
                .HasDefaultValue(true)
                .HasColumnName("is_visible");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Relationship)
                .HasMaxLength(100)
                .HasColumnName("relationship");
            entity.Property(e => e.WeddingId).HasColumnName("wedding_id");

            entity.HasOne(d => d.Wedding).WithMany(p => p.WeddingWishes)
                .HasForeignKey(d => d.WeddingId)
                .HasConstraintName("fk_wedding_wishes_wedding");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
