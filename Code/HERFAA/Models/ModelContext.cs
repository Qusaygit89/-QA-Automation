using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HERFAA.Models;

public partial class ModelContext : DbContext
{
    public ModelContext()
    {
    }

    public ModelContext(DbContextOptions<ModelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AboutusFp> AboutusFps { get; set; }

    public virtual DbSet<BankvisaFp> BankvisaFps { get; set; }

    public virtual DbSet<BookTask> BookTasks { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<CategoryFp> CategoryFps { get; set; }

    public virtual DbSet<ContactusFp> ContactusFps { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<EmployeeTask> EmployeeTasks { get; set; }

    public virtual DbSet<FeedbackFp> FeedbackFps { get; set; }

    public virtual DbSet<LoginFp> LoginFps { get; set; }

    public virtual DbSet<MdApplication> MdApplications { get; set; }

    public virtual DbSet<MyloginFp> MyloginFps { get; set; }

    public virtual DbSet<OrderFp> OrderFps { get; set; }

    public virtual DbSet<OurwebsiteFp> OurwebsiteFps { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCustomer> ProductCustomers { get; set; }

    public virtual DbSet<ProductFp> ProductFps { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolesFp> RolesFps { get; set; }

    public virtual DbSet<SliderFp> SliderFps { get; set; }

    public virtual DbSet<UserFp> UserFps { get; set; }

    public virtual DbSet<UserLogin> UserLogins { get; set; }

    public virtual DbSet<VisacardFp> VisacardFps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("USER ID=JOR16_User75;PASSWORD=Ahmad.12345;DATA SOURCE=94.56.229.181:3488/traindb");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("JOR16_USER75")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<AboutusFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ABOUTUSFP");

            entity.ToTable("ABOUTUS_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.DescriptionAboutuspage)
                .HasMaxLength(550)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION_ABOUTUSPAGE");
            entity.Property(e => e.DescriptionHomepage)
                .HasMaxLength(550)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION_HOMEPAGE");
            entity.Property(e => e.ImagepathAboutuspage)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH_ABOUTUSPAGE");
            entity.Property(e => e.ImagepathHomepage)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH_HOMEPAGE");
            entity.Property(e => e.ImagepathOurvisionAboutuspage)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH_OURVISION_ABOUTUSPAGE");
            entity.Property(e => e.ImagepathVideoAbout)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH_VIDEO_ABOUT");
            entity.Property(e => e.OurvisionDescriptionAboutuspage)
                .HasMaxLength(550)
                .IsUnicode(false)
                .HasColumnName("OURVISION_DESCRIPTION_ABOUTUSPAGE");
            entity.Property(e => e.VideopathAboutuspage)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("VIDEOPATH_ABOUTUSPAGE");
            entity.Property(e => e.WebsiteId)
                .HasDefaultValueSql("1 ")
                .HasColumnType("NUMBER(38)")
                .HasColumnName("WEBSITE_ID");
            entity.Property(e => e.WelcomesentenceAboutuspage)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("WELCOMESENTENCE_ABOUTUSPAGE");
            entity.Property(e => e.WelcomesentenceHomepage)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("WELCOMESENTENCE_HOMEPAGE");
            entity.Property(e => e.WelcomesentenceVideoAbout)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("WELCOMESENTENCE_VIDEO_ABOUT");

            entity.HasOne(d => d.Website).WithMany(p => p.AboutusFps)
                .HasForeignKey(d => d.WebsiteId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_WEBSITE_ID");
        });

        modelBuilder.Entity<BankvisaFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BANKVISAFP");

            entity.ToTable("BANKVISA_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Availablebalance)
                .HasColumnType("NUMBER")
                .HasColumnName("AVAILABLEBALANCE");
            entity.Property(e => e.Cardholdername)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARDHOLDERNAME");
            entity.Property(e => e.Cardnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARDNUMBER");
            entity.Property(e => e.Cvv)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CVV");
            entity.Property(e => e.Expirationdate)
                .HasPrecision(6)
                .HasColumnName("EXPIRATIONDATE");
        });

        modelBuilder.Entity<BookTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BOOKTASKID");

            entity.ToTable("BOOK_TASK");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Bookname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BOOKNAME");
            entity.Property(e => e.Bookpath)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("BOOKPATH");
            entity.Property(e => e.Dateofpublication)
                .HasColumnType("DATE")
                .HasColumnName("DATEOFPUBLICATION");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Emailforpublisher)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("EMAILFORPUBLISHER");
            entity.Property(e => e.Emailfortuner)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("EMAILFORTUNER");
            entity.Property(e => e.Phonenumberforpublisher)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PHONENUMBERFORPUBLISHER");
            entity.Property(e => e.Phonenumberfortuner)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PHONENUMBERFORTUNER");
            entity.Property(e => e.Publisher)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PUBLISHER");
            entity.Property(e => e.Tunername)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TUNERNAME");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("CATEGORY");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_NAME");
            entity.Property(e => e.ImagePath)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("IMAGE_PATH");
        });

        modelBuilder.Entity<CategoryFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CATEGORYFP");

            entity.ToTable("CATEGORY_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<ContactusFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CONTACTUSFP");

            entity.ToTable("CONTACTUS_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Message)
                .HasMaxLength(550)
                .IsUnicode(false)
                .HasColumnName("MESSAGE");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PHONENUMBER");
            entity.Property(e => e.Respond)
                .HasMaxLength(850)
                .IsUnicode(false)
                .HasDefaultValueSql("0")
                .HasColumnName("RESPOND");
            entity.Property(e => e.Subject)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SUBJECT");
            entity.Property(e => e.WebsiteId)
                .HasDefaultValueSql("1 ")
                .HasColumnType("NUMBER(38)")
                .HasColumnName("WEBSITE_ID");

            entity.HasOne(d => d.Website).WithMany(p => p.ContactusFps)
                .HasForeignKey(d => d.WebsiteId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_OURWEBSITID");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("CUSTOMER");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.Fname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FNAME");
            entity.Property(e => e.ImagePath)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGE_PATH");
            entity.Property(e => e.Lname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LNAME");
        });

        modelBuilder.Entity<EmployeeTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EMPLOYEETASKID");

            entity.ToTable("EMPLOYEE_TASK");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Dateofbeinghired)
                .HasColumnType("DATE")
                .HasColumnName("DATEOFBEINGHIRED");
            entity.Property(e => e.Dateofbirth)
                .HasColumnType("DATE")
                .HasColumnName("DATEOFBIRTH");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Email)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Firstname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIRSTNAME");
            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GENDER");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH");
            entity.Property(e => e.Lastname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LASTNAME");
            entity.Property(e => e.Nationality)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NATIONALITY");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PHONENUMBER");
            entity.Property(e => e.Salary)
                .HasColumnType("NUMBER")
                .HasColumnName("SALARY");
            entity.Property(e => e.Ssn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SSN");
        });

        modelBuilder.Entity<FeedbackFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FEEDBACKFP");

            entity.ToTable("FEEDBACK_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Checkadmin)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CHECKADMIN");
            entity.Property(e => e.Evaluation)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("EVALUATION");
            entity.Property(e => e.Feedback)
                .HasMaxLength(850)
                .IsUnicode(false)
                .HasColumnName("FEEDBACK");
            entity.Property(e => e.Userid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USERID");

            entity.HasOne(d => d.User).WithMany(p => p.FeedbackFps)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_USERIDID");
        });

        modelBuilder.Entity<LoginFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LOGINFP");

            entity.ToTable("LOGIN_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Email)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Password)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Roleid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ROLEID");
            entity.Property(e => e.Userid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USERID");

            entity.HasOne(d => d.Role).WithMany(p => p.LoginFps)
                .HasForeignKey(d => d.Roleid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ROLEID");

            entity.HasOne(d => d.User).WithMany(p => p.LoginFps)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_USERID");
        });

        modelBuilder.Entity<MdApplication>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MD_APPLICATIONS");

            entity.Property(e => e.BackupDir)
                .IsUnicode(false)
                .HasColumnName("BACKUP_DIR");
            entity.Property(e => e.BaseDir)
                .IsUnicode(false)
                .HasColumnName("BASE_DIR");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CREATED_BY");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("sysdate ")
                .HasColumnType("DATE")
                .HasColumnName("CREATED_ON");
            entity.Property(e => e.Description)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Id)
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.Inplace)
                .HasColumnType("NUMBER")
                .HasColumnName("INPLACE");
            entity.Property(e => e.LastUpdatedBy)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LAST_UPDATED_BY");
            entity.Property(e => e.LastUpdatedOn)
                .HasColumnType("DATE")
                .HasColumnName("LAST_UPDATED_ON");
            entity.Property(e => e.Name)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.OutputDir)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_DIR");
            entity.Property(e => e.ProjectIdFk)
                .HasColumnType("NUMBER")
                .HasColumnName("PROJECT_ID_FK");
            entity.Property(e => e.SecurityGroupId)
                .HasDefaultValueSql("0 ")
                .HasColumnType("NUMBER")
                .HasColumnName("SECURITY_GROUP_ID");
        });

        modelBuilder.Entity<MyloginFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C00325836");

            entity.ToTable("MYLOGIN_FP");

            entity.Property(e => e.Id)
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.Email)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Password)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Roleid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ROLEID");
            entity.Property(e => e.Userid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USERID");

            entity.HasOne(d => d.Role).WithMany(p => p.MyloginFps)
                .HasForeignKey(d => d.Roleid)
                .HasConstraintName("SYS_C00325837");

            entity.HasOne(d => d.User).WithMany(p => p.MyloginFps)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("SYS_C00325838");
        });

        modelBuilder.Entity<OrderFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ORDERFP");

            entity.ToTable("ORDER_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Dateorder)
                .HasPrecision(6)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Productid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("PRODUCTID");
            entity.Property(e => e.Quantity)
                .HasDefaultValueSql("1 ")
                .HasColumnType("NUMBER(38)")
                .HasColumnName("QUANTITY");
            entity.Property(e => e.Usercheck)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USERCHECK");
            entity.Property(e => e.Userid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USERID");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderFps)
                .HasForeignKey(d => d.Productid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PRODUCTID");

            entity.HasOne(d => d.User).WithMany(p => p.OrderFps)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_USEROID");
        });

        modelBuilder.Entity<OurwebsiteFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_OURWEBSITEFP");

            entity.ToTable("OURWEBSITE_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Commissionrate)
                .HasColumnType("NUMBER")
                .HasColumnName("COMMISSIONRATE");
            entity.Property(e => e.Contactusimgpath)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CONTACTUSIMGPATH");
            entity.Property(e => e.Costhostanddomainperyear)
                .HasColumnType("NUMBER")
                .HasColumnName("COSTHOSTANDDOMAINPERYEAR");
            entity.Property(e => e.Descriptionfooter)
                .HasMaxLength(550)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTIONFOOTER");
            entity.Property(e => e.Email)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Fax)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("FAX");
            entity.Property(e => e.LinkFacebook)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("LINK_FACEBOOK");
            entity.Property(e => e.LinkInstagram)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("LINK_INSTAGRAM");
            entity.Property(e => e.LinkLinkedin)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("LINK_LINKEDIN");
            entity.Property(e => e.LinkTwitter)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("LINK_TWITTER");
            entity.Property(e => e.Logopath)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("LOGOPATH");
            entity.Property(e => e.Mappath)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("MAPPATH");
            entity.Property(e => e.Namewebsite)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("NAMEWEBSITE");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PHONENUMBER");
            entity.Property(e => e.YearCopyright)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("YEAR_COPYRIGHT");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("PRODUCT");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.CategoryId)
                .HasColumnType("NUMBER")
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.Namee)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAMEE");
            entity.Property(e => e.Price)
                .HasColumnType("NUMBER(38,5)")
                .HasColumnName("PRICE");
            entity.Property(e => e.Sale)
                .HasColumnType("NUMBER")
                .HasColumnName("SALE");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_CATEGORY_ID");
        });

        modelBuilder.Entity<ProductCustomer>(entity =>
        {
            entity.ToTable("PRODUCT_CUSTOMER");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("NUMBER")
                .HasColumnName("CUSTOMER_ID");
            entity.Property(e => e.DateFrom)
                .HasColumnType("DATE")
                .HasColumnName("DATE_FROM");
            entity.Property(e => e.DateTo)
                .HasColumnType("DATE")
                .HasColumnName("DATE_TO");
            entity.Property(e => e.ProductId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Quantity)
                .HasColumnType("NUMBER")
                .HasColumnName("QUANTITY");

            entity.HasOne(d => d.Customer).WithMany(p => p.ProductCustomers)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK1_CUSTOMER_ID");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductCustomers)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK1_PRODUCT_ID");
        });

        modelBuilder.Entity<ProductFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRODUCTFP");

            entity.ToTable("PRODUCT_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Categoryid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("CATEGORYID");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH");
            entity.Property(e => e.Name)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.Numberliked)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMBERLIKED");
            entity.Property(e => e.Price)
                .HasColumnType("NUMBER")
                .HasColumnName("PRICE");
            entity.Property(e => e.Sale)
                .HasColumnType("NUMBER")
                .HasColumnName("SALE");
            entity.Property(e => e.UseridVendor)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USERID_VENDOR");

            entity.HasOne(d => d.Category).WithMany(p => p.ProductFps)
                .HasForeignKey(d => d.Categoryid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CATEGORYID");

            entity.HasOne(d => d.UseridVendorNavigation).WithMany(p => p.ProductFps)
                .HasForeignKey(d => d.UseridVendor)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_USERPID");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("ROLES");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.Rolename)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ROLENAME");
        });

        modelBuilder.Entity<RolesFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ROLESFP");

            entity.ToTable("ROLES_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Rolename)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ROLENAME");
        });

        modelBuilder.Entity<SliderFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SLIDERFP");

            entity.ToTable("SLIDER_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH");
            entity.Property(e => e.WebsiteId)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("WEBSITE_ID");
            entity.Property(e => e.Welcomesentence)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("WELCOMESENTENCE");

            entity.HasOne(d => d.Website).WithMany(p => p.SliderFps)
                .HasForeignKey(d => d.WebsiteId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_WEBSITEID");
        });

        modelBuilder.Entity<UserFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_USERFP");

            entity.ToTable("USER_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Checkadmin)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValueSql("0 ")
                .HasColumnName("CHECKADMIN");
            entity.Property(e => e.Dateofbirth)
                .HasColumnType("DATE")
                .HasColumnName("DATEOFBIRTH");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValueSql("0 ")
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Fname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FNAME");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GENDER");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("IMAGEPATH");
            entity.Property(e => e.Lname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LNAME");
            entity.Property(e => e.Owner)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValueSql("0 ")
                .HasColumnName("OWNER");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PHONENUMBER");
            entity.Property(e => e.Proofofprofessiondocumentpath)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasDefaultValueSql("0 ")
                .HasColumnName("PROOFOFPROFESSIONDOCUMENTPATH");
            entity.Property(e => e.Salary)
                .HasDefaultValueSql("0 ")
                .HasColumnType("NUMBER")
                .HasColumnName("SALARY");
        });

        modelBuilder.Entity<UserLogin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LOGIN");

            entity.ToTable("USER_LOGIN");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("NUMBER")
                .HasColumnName("CUSTOMER_ID");
            entity.Property(e => e.Passwordd)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("PASSWORDD");
            entity.Property(e => e.RoleId)
                .HasColumnType("NUMBER")
                .HasColumnName("ROLE_ID");
            entity.Property(e => e.UserName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("USER_NAME");

            entity.HasOne(d => d.Customer).WithMany(p => p.UserLogins)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_CUSTOMER_ID");

            entity.HasOne(d => d.Role).WithMany(p => p.UserLogins)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("USER_LOGIN_FK1");
        });

        modelBuilder.Entity<VisacardFp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_VISACARDFP");

            entity.ToTable("VISACARD_FP");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(38)")
                .HasColumnName("ID");
            entity.Property(e => e.Cardholdername)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARDHOLDERNAME");
            entity.Property(e => e.Cardnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARDNUMBER");
            entity.Property(e => e.Cvv)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CVV");
            entity.Property(e => e.Expirationdate)
                .HasColumnType("TIMESTAMP(6) WITH LOCAL TIME ZONE")
                .HasColumnName("EXPIRATIONDATE");
            entity.Property(e => e.Userid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USERID");

            entity.HasOne(d => d.User).WithMany(p => p.VisacardFps)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_USERVID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
