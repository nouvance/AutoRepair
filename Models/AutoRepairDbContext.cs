using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AutoRepair.Models;

public partial class AutoRepairDbContext : DbContext
{
    public AutoRepairDbContext()
    {
    }

    public AutoRepairDbContext(DbContextOptions<AutoRepairDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Acceptancetransferact> Acceptancetransferacts { get; set; }

    public virtual DbSet<Additionalwork> Additionalworks { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Master> Masters { get; set; }

    public virtual DbSet<Masterschedule> Masterschedules { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderpart> Orderparts { get; set; }

    public virtual DbSet<Orderservice> Orderservices { get; set; }

    public virtual DbSet<Part> Parts { get; set; }

    public virtual DbSet<Partorder> Partorders { get; set; }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<Servicehistory> Servicehistories { get; set; }

    public virtual DbSet<Servicetype> Servicetypes { get; set; }

    public virtual DbSet<Technicalinspection> Technicalinspections { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Acceptancetransferact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("acceptancetransferacts_pkey");

            entity.ToTable("acceptancetransferacts", tb => tb.HasComment("Акты приема-передачи автомобилей (из диаграммы)"));

            entity.HasIndex(e => e.Orderid, "idx_acceptance_acts_order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Actdate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("actdate");
            entity.Property(e => e.Administratorsignature)
                .HasMaxLength(255)
                .HasColumnName("administratorsignature");
            entity.Property(e => e.Clientid).HasColumnName("clientid");
            entity.Property(e => e.Clientsignature)
                .HasMaxLength(255)
                .HasColumnName("clientsignature");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Finalreport).HasColumnName("finalreport");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Paymentdate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("paymentdate");
            entity.Property(e => e.Paymentstatus)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Pending'::character varying")
                .HasColumnName("paymentstatus");
            entity.Property(e => e.Totalamount)
                .HasPrecision(10, 2)
                .HasColumnName("totalamount");
            entity.Property(e => e.Vehicleid).HasColumnName("vehicleid");

            entity.HasOne(d => d.Client).WithMany(p => p.Acceptancetransferacts)
                .HasForeignKey(d => d.Clientid)
                .HasConstraintName("acceptancetransferacts_clientid_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.Acceptancetransferacts)
                .HasForeignKey(d => d.Orderid)
                .HasConstraintName("acceptancetransferacts_orderid_fkey");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Acceptancetransferacts)
                .HasForeignKey(d => d.Vehicleid)
                .HasConstraintName("acceptancetransferacts_vehicleid_fkey");
        });

        modelBuilder.Entity<Additionalwork>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("additionalworks_pkey");

            entity.ToTable("additionalworks", tb => tb.HasComment("Дополнительные работы, выявленные при осмотре (из диаграммы)"));

            entity.HasIndex(e => e.Technicalinspectionid, "idx_additional_works_inspection");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Clientapprovaldate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("clientapprovaldate");
            entity.Property(e => e.Clientapproved)
                .HasDefaultValue(false)
                .HasColumnName("clientapproved");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Estimatedprice)
                .HasPrecision(10, 2)
                .HasColumnName("estimatedprice");
            entity.Property(e => e.Requestupdated)
                .HasDefaultValue(false)
                .HasColumnName("requestupdated");
            entity.Property(e => e.Servicetypeid).HasColumnName("servicetypeid");
            entity.Property(e => e.Technicalinspectionid).HasColumnName("technicalinspectionid");

            entity.HasOne(d => d.Servicetype).WithMany(p => p.Additionalworks)
                .HasForeignKey(d => d.Servicetypeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("additionalworks_servicetypeid_fkey");

            entity.HasOne(d => d.Technicalinspection).WithMany(p => p.Additionalworks)
                .HasForeignKey(d => d.Technicalinspectionid)
                .HasConstraintName("additionalworks_technicalinspectionid_fkey");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("clients_pkey");

            entity.ToTable("clients", tb => tb.HasComment("Информация о клиентах"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.Clients)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("clients_userid_fkey");
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("masters_pkey");

            entity.ToTable("masters", tb => tb.HasComment("Мастера автосервиса"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Experienceyears).HasColumnName("experienceyears");
            entity.Property(e => e.Isavailable)
                .HasDefaultValue(true)
                .HasColumnName("isavailable");
            entity.Property(e => e.Specialization)
                .HasMaxLength(255)
                .HasColumnName("specialization");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.Masters)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("masters_userid_fkey");
        });

        modelBuilder.Entity<Masterschedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("masterschedule_pkey");

            entity.ToTable("masterschedule", tb => tb.HasComment("Расписание мастеров для записи на конкретное время"));

            entity.HasIndex(e => e.Scheduleddate, "idx_master_schedule_date");

            entity.HasIndex(e => e.Masterid, "idx_master_schedule_master");

            entity.HasIndex(e => new { e.Masterid, e.Scheduleddate, e.Starttime }, "masterschedule_masterid_scheduleddate_starttime_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Endtime).HasColumnName("endtime");
            entity.Property(e => e.Isavailable)
                .HasDefaultValue(true)
                .HasColumnName("isavailable");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Scheduleddate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("scheduleddate");
            entity.Property(e => e.Starttime).HasColumnName("starttime");

            entity.HasOne(d => d.Master).WithMany(p => p.Masterschedules)
                .HasForeignKey(d => d.Masterid)
                .HasConstraintName("masterschedule_masterid_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.Masterschedules)
                .HasForeignKey(d => d.Orderid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("masterschedule_orderid_fkey");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notifications_pkey");

            entity.ToTable("notifications", tb => tb.HasComment("Уведомления пользователей"));

            entity.HasIndex(e => e.Isread, "idx_notifications_read");

            entity.HasIndex(e => e.Userid, "idx_notifications_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Isread)
                .HasDefaultValue(false)
                .HasColumnName("isread");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Order).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.Orderid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("notifications_orderid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("notifications_userid_fkey");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders", tb => tb.HasComment("Заказы на выполнение работ"));

            entity.HasIndex(e => e.Masterid, "idx_orders_master");

            entity.HasIndex(e => e.Scheduleddate, "idx_orders_scheduled_date");

            entity.HasIndex(e => e.Status, "idx_orders_status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Enddate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("enddate");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Requestid).HasColumnName("requestid");
            entity.Property(e => e.Scheduleddate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("scheduleddate");
            entity.Property(e => e.Startdate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("startdate");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Created'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Totalprice)
                .HasPrecision(10, 2)
                .HasColumnName("totalprice");
            entity.Property(e => e.Updatedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("updatedat");

            entity.HasOne(d => d.Master).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Masterid)
                .HasConstraintName("orders_masterid_fkey");

            entity.HasOne(d => d.Request).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Requestid)
                .HasConstraintName("orders_requestid_fkey");
        });

        modelBuilder.Entity<Orderpart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orderparts_pkey");

            entity.ToTable("orderparts", tb => tb.HasComment("Использованные запчасти в заказе"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Partid).HasColumnName("partid");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Totalprice)
                .HasPrecision(10, 2)
                .HasColumnName("totalprice");
            entity.Property(e => e.Unitprice)
                .HasPrecision(10, 2)
                .HasColumnName("unitprice");
            entity.Property(e => e.Usedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("usedat");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderparts)
                .HasForeignKey(d => d.Orderid)
                .HasConstraintName("orderparts_orderid_fkey");

            entity.HasOne(d => d.Part).WithMany(p => p.Orderparts)
                .HasForeignKey(d => d.Partid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orderparts_partid_fkey");
        });

        modelBuilder.Entity<Orderservice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orderservices_pkey");

            entity.ToTable("orderservices", tb => tb.HasComment("Работы в заказе"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.Servicetypeid).HasColumnName("servicetypeid");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Planned'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Totalprice)
                .HasPrecision(10, 2)
                .HasColumnName("totalprice");
            entity.Property(e => e.Unitprice)
                .HasPrecision(10, 2)
                .HasColumnName("unitprice");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderservices)
                .HasForeignKey(d => d.Orderid)
                .HasConstraintName("orderservices_orderid_fkey");

            entity.HasOne(d => d.Servicetype).WithMany(p => p.Orderservices)
                .HasForeignKey(d => d.Servicetypeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orderservices_servicetypeid_fkey");
        });

        modelBuilder.Entity<Part>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("parts_pkey");

            entity.ToTable("parts", tb => tb.HasComment("Запчасти на складе"));

            entity.HasIndex(e => e.Quantityinstock, "idx_parts_stock");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .HasColumnName("manufacturer");
            entity.Property(e => e.Minimumquantity)
                .HasDefaultValue(0)
                .HasColumnName("minimumquantity");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Partnumber)
                .HasMaxLength(100)
                .HasColumnName("partnumber");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Quantityinstock)
                .HasDefaultValue(0)
                .HasColumnName("quantityinstock");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasDefaultValueSql("'шт'::character varying")
                .HasColumnName("unit");
        });

        modelBuilder.Entity<Partorder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("partorders_pkey");

            entity.ToTable("partorders", tb => tb.HasComment("Заказы на пополнение склада"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Orderedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("orderedat");
            entity.Property(e => e.Partid).HasColumnName("partid");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Receivedat)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("receivedat");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Pending'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Supplier)
                .HasMaxLength(255)
                .HasColumnName("supplier");
            entity.Property(e => e.Unitprice)
                .HasPrecision(10, 2)
                .HasColumnName("unitprice");

            entity.HasOne(d => d.Part).WithMany(p => p.Partorders)
                .HasForeignKey(d => d.Partid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("partorders_partid_fkey");
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("requests_pkey");

            entity.ToTable("requests", tb => tb.HasComment("Заявки от клиентов на ремонт"));

            entity.HasIndex(e => e.Clientid, "idx_requests_client");

            entity.HasIndex(e => e.Status, "idx_requests_status");

            entity.HasIndex(e => e.Vehicleid, "idx_requests_vehicle");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Clientid).HasColumnName("clientid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Requesteddate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("requesteddate");
            entity.Property(e => e.Servicetypeid).HasColumnName("servicetypeid");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'New'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Updatedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("updatedat");
            entity.Property(e => e.Vehicleid).HasColumnName("vehicleid");

            entity.HasOne(d => d.Client).WithMany(p => p.Requests)
                .HasForeignKey(d => d.Clientid)
                .HasConstraintName("requests_clientid_fkey");

            entity.HasOne(d => d.Servicetype).WithMany(p => p.Requests)
                .HasForeignKey(d => d.Servicetypeid)
                .HasConstraintName("requests_servicetypeid_fkey");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Requests)
                .HasForeignKey(d => d.Vehicleid)
                .HasConstraintName("requests_vehicleid_fkey");
        });

        modelBuilder.Entity<Servicehistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("servicehistory_pkey");

            entity.ToTable("servicehistory", tb => tb.HasComment("История обслуживания автомобилей"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Servicedate)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("servicedate");
            entity.Property(e => e.Servicetypeid).HasColumnName("servicetypeid");
            entity.Property(e => e.Totalcost)
                .HasPrecision(10, 2)
                .HasColumnName("totalcost");
            entity.Property(e => e.Vehicleid).HasColumnName("vehicleid");

            entity.HasOne(d => d.Master).WithMany(p => p.Servicehistories)
                .HasForeignKey(d => d.Masterid)
                .HasConstraintName("servicehistory_masterid_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.Servicehistories)
                .HasForeignKey(d => d.Orderid)
                .HasConstraintName("servicehistory_orderid_fkey");

            entity.HasOne(d => d.Servicetype).WithMany(p => p.Servicehistories)
                .HasForeignKey(d => d.Servicetypeid)
                .HasConstraintName("servicehistory_servicetypeid_fkey");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Servicehistories)
                .HasForeignKey(d => d.Vehicleid)
                .HasConstraintName("servicehistory_vehicleid_fkey");
        });

        modelBuilder.Entity<Servicetype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("servicetypes_pkey");

            entity.ToTable("servicetypes", tb => tb.HasComment("Типы услуг/работ"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Baseprice)
                .HasPrecision(10, 2)
                .HasColumnName("baseprice");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Estimatedduration).HasColumnName("estimatedduration");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Technicalinspection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("technicalinspections_pkey");

            entity.ToTable("technicalinspections", tb => tb.HasComment("Технические осмотры автомобилей (из диаграммы)"));

            entity.HasIndex(e => e.Orderid, "idx_technical_inspections_order");

            entity.HasIndex(e => e.Requestid, "idx_technical_inspections_request");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Additionalproblemsfound)
                .HasDefaultValue(false)
                .HasColumnName("additionalproblemsfound");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Inspectiondate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("inspectiondate");
            entity.Property(e => e.Inspectionresult).HasColumnName("inspectionresult");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Requestid).HasColumnName("requestid");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Completed'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Master).WithMany(p => p.Technicalinspections)
                .HasForeignKey(d => d.Masterid)
                .HasConstraintName("technicalinspections_masterid_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.Technicalinspections)
                .HasForeignKey(d => d.Orderid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("technicalinspections_orderid_fkey");

            entity.HasOne(d => d.Request).WithMany(p => p.Technicalinspections)
                .HasForeignKey(d => d.Requestid)
                .HasConstraintName("technicalinspections_requestid_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users", tb => tb.HasComment("Пользователи системы (клиенты, администраторы, мастера)"));

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(255)
                .HasColumnName("fullname");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(255)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vehicles_pkey");

            entity.ToTable("vehicles", tb => tb.HasComment("Автомобили клиентов"));

            entity.HasIndex(e => e.Licenseplate, "vehicles_licenseplate_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Brand)
                .HasMaxLength(100)
                .HasColumnName("brand");
            entity.Property(e => e.Clientid).HasColumnName("clientid");
            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .HasColumnName("color");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Licenseplate)
                .HasMaxLength(20)
                .HasColumnName("licenseplate");
            entity.Property(e => e.Mileage).HasColumnName("mileage");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.Vin)
                .HasMaxLength(50)
                .HasColumnName("vin");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.Client).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.Clientid)
                .HasConstraintName("vehicles_clientid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public override int SaveChanges() => base.SaveChanges();
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
        

}