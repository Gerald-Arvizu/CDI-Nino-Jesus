using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Data.PersonalGenerado;

public partial class CdiPersonalContext : DbContext
{
    public CdiPersonalContext(DbContextOptions<CdiPersonalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cargo> Cargos { get; set; }

    public virtual DbSet<Contrato> Contratos { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<SolicitudDependiente> SolicitudDependientes { get; set; }

    public virtual DbSet<SolicitudEmpleo> SolicitudEmpleos { get; set; }

    public virtual DbSet<SolicitudEscolaridad> SolicitudEscolaridads { get; set; }

    public virtual DbSet<SolicitudExperienciaLaboral> SolicitudExperienciaLaborals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(e => e.IdCargo).HasName("cargo_pkey");

            entity.ToTable("cargo");

            entity.HasIndex(e => e.NombreCargo, "cargo_nombre_cargo_key").IsUnique();

            entity.Property(e => e.IdCargo)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_cargo");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreCargo)
                .HasMaxLength(100)
                .HasColumnName("nombre_cargo");
        });

        modelBuilder.Entity<Contrato>(entity =>
        {
            entity.HasKey(e => e.IdContrato).HasName("contrato_pkey");

            entity.ToTable("contrato");

            entity.Property(e => e.IdContrato)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_contrato");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Activo'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaFirma).HasColumnName("fecha_firma");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.Jornada)
                .HasMaxLength(100)
                .HasColumnName("jornada");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .HasColumnName("observaciones");
            entity.Property(e => e.PeriodoPruebaMeses).HasColumnName("periodo_prueba_meses");
            entity.Property(e => e.Salario)
                .HasPrecision(10, 2)
                .HasColumnName("salario");
            entity.Property(e => e.TipoContrato)
                .HasMaxLength(100)
                .HasColumnName("tipo_contrato");

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.Contratos)
                .HasForeignKey(d => d.IdCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contrato_cargo");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Contratos)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contrato_empleado");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("empleado_pkey");

            entity.ToTable("empleado");

            entity.HasIndex(e => e.Cedula, "uq_empleado_cedula").IsUnique();

            entity.Property(e => e.IdEmpleado)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_empleado");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(100)
                .HasColumnName("apellidos");
            entity.Property(e => e.Cedula)
                .HasMaxLength(30)
                .HasColumnName("cedula");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.Direccion)
                .HasMaxLength(300)
                .HasColumnName("direccion");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Activo'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaIngreso).HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.IdSolicitud).HasColumnName("id_solicitud");
            entity.Property(e => e.Nombres)
                .HasMaxLength(100)
                .HasColumnName("nombres");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .HasColumnName("observaciones");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_empleado_cargo");

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdSolicitud)
                .HasConstraintName("fk_empleado_solicitud");
        });

        modelBuilder.Entity<SolicitudDependiente>(entity =>
        {
            entity.HasKey(e => e.IdDependiente).HasName("solicitud_dependiente_pkey");

            entity.ToTable("solicitud_dependiente");

            entity.Property(e => e.IdDependiente)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_dependiente");
            entity.Property(e => e.Edad).HasColumnName("edad");
            entity.Property(e => e.IdSolicitud).HasColumnName("id_solicitud");
            entity.Property(e => e.NombreApellido)
                .HasMaxLength(150)
                .HasColumnName("nombre_apellido");
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(150)
                .HasColumnName("ocupacion");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(100)
                .HasColumnName("parentesco");

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.SolicitudDependientes)
                .HasForeignKey(d => d.IdSolicitud)
                .HasConstraintName("fk_dependiente_solicitud");
        });

        modelBuilder.Entity<SolicitudEmpleo>(entity =>
        {
            entity.HasKey(e => e.IdSolicitud).HasName("solicitud_empleo_pkey");

            entity.ToTable("solicitud_empleo");

            entity.Property(e => e.IdSolicitud)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_solicitud");
            entity.Property(e => e.Direccion)
                .HasMaxLength(300)
                .HasColumnName("direccion");
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(50)
                .HasColumnName("estado_civil");
            entity.Property(e => e.EstadoSolicitud)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pendiente'::character varying")
                .HasColumnName("estado_solicitud");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaSolicitud).HasColumnName("fecha_solicitud");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.LugarNacimiento)
                .HasMaxLength(150)
                .HasColumnName("lugar_nacimiento");
            entity.Property(e => e.LugarTrabajoConyuge)
                .HasMaxLength(200)
                .HasColumnName("lugar_trabajo_conyuge");
            entity.Property(e => e.NombreConyuge)
                .HasMaxLength(150)
                .HasColumnName("nombre_conyuge");
            entity.Property(e => e.NombresApellidos)
                .HasMaxLength(150)
                .HasColumnName("nombres_apellidos");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .HasColumnName("observaciones");
            entity.Property(e => e.OcupacionConyuge)
                .HasMaxLength(150)
                .HasColumnName("ocupacion_conyuge");
            entity.Property(e => e.ProfesionOficio)
                .HasMaxLength(150)
                .HasColumnName("profesion_oficio");

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.SolicitudEmpleos)
                .HasForeignKey(d => d.IdCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_solicitud_cargo");
        });

        modelBuilder.Entity<SolicitudEscolaridad>(entity =>
        {
            entity.HasKey(e => e.IdEscolaridad).HasName("solicitud_escolaridad_pkey");

            entity.ToTable("solicitud_escolaridad");

            entity.Property(e => e.IdEscolaridad)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_escolaridad");
            entity.Property(e => e.CentroEstudio)
                .HasMaxLength(200)
                .HasColumnName("centro_estudio");
            entity.Property(e => e.GradoAnioAprobado)
                .HasMaxLength(100)
                .HasColumnName("grado_anio_aprobado");
            entity.Property(e => e.IdSolicitud).HasColumnName("id_solicitud");
            entity.Property(e => e.Nivel)
                .HasMaxLength(50)
                .HasColumnName("nivel");
            entity.Property(e => e.TitulosObtenidos)
                .HasMaxLength(200)
                .HasColumnName("titulos_obtenidos");

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.SolicitudEscolaridads)
                .HasForeignKey(d => d.IdSolicitud)
                .HasConstraintName("fk_escolaridad_solicitud");
        });

        modelBuilder.Entity<SolicitudExperienciaLaboral>(entity =>
        {
            entity.HasKey(e => e.IdExperiencia).HasName("solicitud_experiencia_laboral_pkey");

            entity.ToTable("solicitud_experiencia_laboral");

            entity.Property(e => e.IdExperiencia)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_experiencia");
            entity.Property(e => e.CargoDesempenado)
                .HasMaxLength(150)
                .HasColumnName("cargo_desempenado");
            entity.Property(e => e.IdSolicitud).HasColumnName("id_solicitud");
            entity.Property(e => e.NombreCentroInstitucion)
                .HasMaxLength(200)
                .HasColumnName("nombre_centro_institucion");
            entity.Property(e => e.RazonRetiroDespido)
                .HasMaxLength(300)
                .HasColumnName("razon_retiro_despido");
            entity.Property(e => e.TiempoTrabajado)
                .HasMaxLength(100)
                .HasColumnName("tiempo_trabajado");

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.SolicitudExperienciaLaborals)
                .HasForeignKey(d => d.IdSolicitud)
                .HasConstraintName("fk_experiencia_solicitud");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
