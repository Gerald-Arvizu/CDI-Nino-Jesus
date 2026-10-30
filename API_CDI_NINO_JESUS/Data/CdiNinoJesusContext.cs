using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Data;

public partial class CdiNinoJesusContext : DbContext
{
    public CdiNinoJesusContext(DbContextOptions<CdiNinoJesusContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Casa> Casas { get; set; }

    public virtual DbSet<CategoriaProducto> CategoriaProductos { get; set; }

    public virtual DbSet<Color> Colors { get; set; }

    public virtual DbSet<ContactoEmergencium> ContactoEmergencia { get; set; }

    public virtual DbSet<Documento> Documentos { get; set; }

    public virtual DbSet<Familiar> Familiars { get; set; }

    public virtual DbSet<Habito> Habitos { get; set; }

    public virtual DbSet<Matricula> Matriculas { get; set; }

    public virtual DbSet<MatriculaResponsable> MatriculaResponsables { get; set; }

    public virtual DbSet<MovimientoInventario> MovimientoInventarios { get; set; }

    public virtual DbSet<Nino> Ninos { get; set; }

    public virtual DbSet<NinoFamiliar> NinoFamiliars { get; set; }

    public virtual DbSet<NinoVacuna> NinoVacunas { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<PersonaRetiro> PersonaRetiros { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Responsable> Responsables { get; set; }

    public virtual DbSet<Rol> Roles { get; set; }

    public virtual DbSet<Salud> Saluds { get; set; }

    public virtual DbSet<TipoDocumento> TipoDocumentos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vacuna> Vacunas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Casa>(entity =>
        {
            entity.HasKey(e => e.IdCasa).HasName("casa_pkey");

            entity.ToTable("casa");

            entity.HasIndex(e => e.IdMatricula, "casa_id_matricula_key").IsUnique();

            entity.Property(e => e.IdCasa)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_casa");
            entity.Property(e => e.EstadoCasa)
                .HasMaxLength(20)
                .HasColumnName("estado_casa");
            entity.Property(e => e.IdMatricula).HasColumnName("id_matricula");
            entity.Property(e => e.TipoCasa)
                .HasMaxLength(20)
                .HasColumnName("tipo_casa");
            entity.Property(e => e.TituloPropiedad)
                .HasMaxLength(20)
                .HasColumnName("titulo_propiedad");

            entity.HasOne(d => d.IdMatriculaNavigation).WithOne(p => p.Casa)
                .HasForeignKey<Casa>(d => d.IdMatricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_casa_matricula");
        });

        modelBuilder.Entity<CategoriaProducto>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("categoria_producto_pkey");

            entity.ToTable("categoria_producto");

            entity.HasIndex(e => e.NombreCategoria, "categoria_producto_nombre_categoria_key").IsUnique();

            entity.Property(e => e.IdCategoria)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_categoria");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreCategoria)
                .HasMaxLength(100)
                .HasColumnName("nombre_categoria");
        });

        modelBuilder.Entity<Color>(entity =>
        {
            entity.HasKey(e => e.IdColor).HasName("color_pkey");

            entity.ToTable("color");

            entity.HasIndex(e => e.NombreColor, "color_nombre_color_key").IsUnique();

            entity.Property(e => e.IdColor)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_color");
            entity.Property(e => e.CodigoHex)
                .HasMaxLength(7)
                .HasColumnName("codigo_hex");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.NombreColor)
                .HasMaxLength(50)
                .HasColumnName("nombre_color");
        });

        modelBuilder.Entity<ContactoEmergencium>(entity =>
        {
            entity.HasKey(e => e.IdContacto).HasName("contacto_emergencia_pkey");

            entity.ToTable("contacto_emergencia");

            entity.Property(e => e.IdContacto)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_contacto");
            entity.Property(e => e.ApellidoContacto)
                .HasMaxLength(100)
                .HasColumnName("apellido_contacto");
            entity.Property(e => e.Celular)
                .HasMaxLength(8)
                .HasColumnName("celular");
            entity.Property(e => e.Direccion).HasColumnName("direccion");
            entity.Property(e => e.EsContactoPrincipal)
                .HasDefaultValue(false)
                .HasColumnName("es_contacto_principal");
            entity.Property(e => e.IdMatricula).HasColumnName("id_matricula");
            entity.Property(e => e.NombreContacto)
                .HasMaxLength(100)
                .HasColumnName("nombre_contacto");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(50)
                .HasColumnName("parentesco");

            entity.HasOne(d => d.IdMatriculaNavigation).WithMany(p => p.ContactoEmergencia)
                .HasForeignKey(d => d.IdMatricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contacto_emergencia_matricula");
        });

        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(e => e.IdDocumento).HasName("documento_pkey");

            entity.ToTable("documento");

            entity.HasIndex(e => new { e.IdMatricula, e.IdTipoDocumento }, "uq_documento_matricula_tipo").IsUnique();

            entity.Property(e => e.IdDocumento)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_documento");
            entity.Property(e => e.Entregado)
                .HasDefaultValue(false)
                .HasColumnName("entregado");
            entity.Property(e => e.FechaEntrega).HasColumnName("fecha_entrega");
            entity.Property(e => e.IdMatricula).HasColumnName("id_matricula");
            entity.Property(e => e.IdTipoDocumento).HasColumnName("id_tipo_documento");
            entity.Property(e => e.Observacion)
                .HasMaxLength(300)
                .HasColumnName("observacion");

            entity.HasOne(d => d.IdMatriculaNavigation).WithMany(p => p.Documentos)
                .HasForeignKey(d => d.IdMatricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_documento_matricula");

            entity.HasOne(d => d.IdTipoDocumentoNavigation).WithMany(p => p.Documentos)
                .HasForeignKey(d => d.IdTipoDocumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_documento_tipo");
        });

        modelBuilder.Entity<Familiar>(entity =>
        {
            entity.HasKey(e => e.IdFamiliar).HasName("familiar_pkey");

            entity.ToTable("familiar");

            entity.Property(e => e.IdFamiliar)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_familiar");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Cedula)
                .HasMaxLength(20)
                .HasColumnName("cedula");
            entity.Property(e => e.Edad).HasColumnName("edad");
            entity.Property(e => e.Escolaridad)
                .HasMaxLength(100)
                .HasColumnName("escolaridad");
            entity.Property(e => e.LugarTrabajo)
                .HasMaxLength(100)
                .HasColumnName("lugar_trabajo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(100)
                .HasColumnName("ocupacion");
        });

        modelBuilder.Entity<Habito>(entity =>
        {
            entity.HasKey(e => e.IdHabito).HasName("habito_pkey");

            entity.ToTable("habito");

            entity.HasIndex(e => e.IdNino, "habito_id_nino_key").IsUnique();

            entity.Property(e => e.IdHabito)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_habito");
            entity.Property(e => e.Apetito)
                .HasMaxLength(50)
                .HasColumnName("apetito");
            entity.Property(e => e.Comportamiento)
                .HasMaxLength(50)
                .HasColumnName("comportamiento");
            entity.Property(e => e.ControlEsfinteres).HasColumnName("control_esfinteres");
            entity.Property(e => e.IdNino).HasColumnName("id_nino");
            entity.Property(e => e.Miedos).HasColumnName("miedos");
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");
            entity.Property(e => e.PreferenciaMusica)
                .HasMaxLength(50)
                .HasColumnName("preferencia_musica");
            entity.Property(e => e.PresentaBerrinches).HasColumnName("presenta_berrinches");
            entity.Property(e => e.SuccionDedo).HasColumnName("succion_dedo");
            entity.Property(e => e.Sueno)
                .HasMaxLength(50)
                .HasColumnName("sueno");
            entity.Property(e => e.TipoJuego)
                .HasMaxLength(50)
                .HasColumnName("tipo_juego");
            entity.Property(e => e.UsaAlmohada).HasColumnName("usa_almohada");
            entity.Property(e => e.UsaColchon).HasColumnName("usa_colchon");
            entity.Property(e => e.UsoChupete).HasColumnName("uso_chupete");

            entity.HasOne(d => d.IdNinoNavigation).WithOne(p => p.Habito)
                .HasForeignKey<Habito>(d => d.IdNino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_habito_nino");
        });

        modelBuilder.Entity<Matricula>(entity =>
        {
            entity.HasKey(e => e.IdMatricula).HasName("matricula_pkey");

            entity.ToTable("matricula");

            entity.Property(e => e.IdMatricula)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_matricula");
            entity.Property(e => e.AreaCdi)
                .HasMaxLength(50)
                .HasColumnName("area_cdi");
            entity.Property(e => e.CuotaMensual)
                .HasPrecision(10, 2)
                .HasColumnName("cuota_mensual");
            entity.Property(e => e.FechaMatricula)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("fecha_matricula");
            entity.Property(e => e.IdNino).HasColumnName("id_nino");
            entity.Property(e => e.Nivel)
                .HasMaxLength(50)
                .HasColumnName("nivel");
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");

            entity.HasOne(d => d.IdNinoNavigation).WithMany(p => p.Matriculas)
                .HasForeignKey(d => d.IdNino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_matricula_nino");
        });

        modelBuilder.Entity<MatriculaResponsable>(entity =>
        {
            entity.HasKey(e => new { e.IdMatricula, e.IdResponsable }).HasName("matricula_responsables_pkey");

            entity.ToTable("matricula_responsables");

            entity.Property(e => e.IdMatricula).HasColumnName("id_matricula");
            entity.Property(e => e.IdResponsable).HasColumnName("id_responsable");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(20)
                .HasColumnName("parentesco");

            entity.HasOne(d => d.IdMatriculaNavigation).WithMany(p => p.MatriculaResponsables)
                .HasForeignKey(d => d.IdMatricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_matricula_responsable_matricula");

            entity.HasOne(d => d.IdResponsableNavigation).WithMany(p => p.MatriculaResponsables)
                .HasForeignKey(d => d.IdResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_matricula_responsable_responsable");
        });

        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("movimiento_inventario_pkey");

            entity.ToTable("movimiento_inventario");

            entity.Property(e => e.IdMovimiento)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_movimiento");
            entity.Property(e => e.CantidadPaquetes)
                .HasDefaultValue(0)
                .HasColumnName("cantidad_paquetes");
            entity.Property(e => e.CantidadUnidades)
                .HasDefaultValue(0)
                .HasColumnName("cantidad_unidades");
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_movimiento");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdColor).HasColumnName("id_color");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Observacion)
                .HasMaxLength(300)
                .HasColumnName("observacion");
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(10)
                .HasColumnName("tipo_movimiento");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.MovimientoInventarios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimiento_producto");

            entity.HasOne(d => d.IdColorNavigation).WithMany()
                .HasForeignKey(d => d.IdColor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimiento_color");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.MovimientoInventarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimiento_usuario");
        });

        modelBuilder.Entity<Nino>(entity =>
        {
            entity.HasKey(e => e.IdNino).HasName("nino_pkey");

            entity.ToTable("nino");

            entity.Property(e => e.IdNino)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_nino");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.ApellidoNino)
                .HasMaxLength(100)
                .HasColumnName("apellido_nino");
            entity.Property(e => e.DepartamentoNacimiento)
                .HasMaxLength(100)
                .HasColumnName("departamento_nacimiento");
            entity.Property(e => e.Direccion).HasColumnName("direccion");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.HermanosMayores7).HasColumnName("hermanos_mayores7");
            entity.Property(e => e.HermanosMenores7).HasColumnName("hermanos_menores7");
            entity.Property(e => e.LugarNacimiento)
                .HasMaxLength(150)
                .HasColumnName("lugar_nacimiento");
            entity.Property(e => e.MunicipioNacimiento)
                .HasMaxLength(100)
                .HasColumnName("municipio_nacimiento");
            entity.Property(e => e.NombreConocido)
                .HasMaxLength(100)
                .HasColumnName("nombre_conocido");
            entity.Property(e => e.NombreNino)
                .HasMaxLength(100)
                .HasColumnName("nombre_nino");
            entity.Property(e => e.TieneHermanos)
                .HasDefaultValue(false)
                .HasColumnName("tiene_hermanos");
        });

        modelBuilder.Entity<NinoFamiliar>(entity =>
        {
            entity.HasKey(e => new { e.IdNino, e.IdFamiliar }).HasName("nino_familiar_pkey");

            entity.ToTable("nino_familiar");

            entity.Property(e => e.IdNino).HasColumnName("id_nino");
            entity.Property(e => e.IdFamiliar).HasColumnName("id_familiar");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(50)
                .HasColumnName("parentesco");

            entity.HasOne(d => d.IdFamiliarNavigation).WithMany(p => p.NinoFamiliars)
                .HasForeignKey(d => d.IdFamiliar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_nino_familiar_familiar");

            entity.HasOne(d => d.IdNinoNavigation).WithMany(p => p.NinoFamiliars)
                .HasForeignKey(d => d.IdNino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_nino_familiar_nino");
        });

        modelBuilder.Entity<NinoVacuna>(entity =>
        {
            entity.HasKey(e => new { e.IdNino, e.IdVacuna }).HasName("nino_vacuna_pkey");

            entity.ToTable("nino_vacuna");

            entity.Property(e => e.IdNino).HasColumnName("id_nino");
            entity.Property(e => e.IdVacuna).HasColumnName("id_vacuna");
            entity.Property(e => e.Aplicada)
                .HasDefaultValue(false)
                .HasColumnName("aplicada");
            entity.Property(e => e.FechaAplicacion).HasColumnName("fecha_aplicacion");
            entity.Property(e => e.Observacion)
                .HasMaxLength(300)
                .HasColumnName("observacion");

            entity.HasOne(d => d.IdNinoNavigation).WithMany(p => p.NinoVacunas)
                .HasForeignKey(d => d.IdNino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_nino_vacuna_nino");

            entity.HasOne(d => d.IdVacunaNavigation).WithMany(p => p.NinoVacunas)
                .HasForeignKey(d => d.IdVacuna)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_nino_vacuna_vacuna");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("permiso_pkey");

            entity.ToTable("permiso");

            entity.HasIndex(e => e.NombrePermiso, "permiso_nombre_permiso_key").IsUnique();

            entity.Property(e => e.IdPermiso)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_permiso");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombrePermiso)
                .HasMaxLength(100)
                .HasColumnName("nombre_permiso");
        });

        modelBuilder.Entity<PersonaRetiro>(entity =>
        {
            entity.HasKey(e => e.IdPersonaRetiro).HasName("persona_retiro_pkey");

            entity.ToTable("persona_retiro");

            entity.Property(e => e.IdPersonaRetiro)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_persona_retiro");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.EsAutorizada)
                .HasDefaultValue(true)
                .HasColumnName("es_autorizada");
            entity.Property(e => e.HorarioRetiro)
                .HasMaxLength(100)
                .HasColumnName("horario_retiro");
            entity.Property(e => e.IdMatricula).HasColumnName("id_matricula");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(300)
                .HasColumnName("observaciones");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(50)
                .HasColumnName("parentesco");
            entity.Property(e => e.Telefono)
                .HasMaxLength(8)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdMatriculaNavigation).WithMany(p => p.PersonaRetiros)
                .HasForeignKey(d => d.IdMatricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_persona_retiro_matricula");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("producto_pkey");

            entity.ToTable("producto");

            entity.HasIndex(e => e.Codigo, "producto_codigo_key").IsUnique();

            entity.Property(e => e.IdProducto)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_producto");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CantidadPresentacion)
                .HasDefaultValue(1)
                .HasColumnName("cantidad_presentacion");
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.NombreProducto)
                .HasMaxLength(150)
                .HasColumnName("nombre_producto");
            entity.Property(e => e.Presentacion)
                .HasMaxLength(50)
                .HasColumnName("presentacion");
            entity.Property(e => e.StockMinimo)
                .HasDefaultValue(0)
                .HasColumnName("stock_minimo");
            entity.Property(e => e.UnidadMedida)
                .HasMaxLength(50)
                .HasColumnName("unidad_medida");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_producto_categoria");

            entity.HasMany(d => d.IdColors).WithMany(p => p.IdProductos)
                .UsingEntity<Dictionary<string, object>>(
                    "ProductoColor",
                    r => r.HasOne<Color>().WithMany()
                        .HasForeignKey("IdColor")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_producto_color_color"),
                    l => l.HasOne<Producto>().WithMany()
                        .HasForeignKey("IdProducto")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_producto_color_producto"),
                    j =>
                    {
                        j.HasKey("IdProducto", "IdColor").HasName("producto_color_pkey");
                        j.ToTable("producto_color");
                        j.IndexerProperty<int>("IdProducto").HasColumnName("id_producto");
                        j.IndexerProperty<int>("IdColor").HasColumnName("id_color");
                    });
        });

        modelBuilder.Entity<Responsable>(entity =>
        {
            entity.HasKey(e => e.IdResponsable).HasName("responsables_pkey");

            entity.ToTable("responsables");

            entity.Property(e => e.IdResponsable)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_responsable");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Cedula)
                .HasMaxLength(20)
                .HasColumnName("cedula");
            entity.Property(e => e.Celular)
                .HasMaxLength(8)
                .HasColumnName("celular");
            entity.Property(e => e.DireccionActual).HasColumnName("direccion_actual");
            entity.Property(e => e.Edad).HasColumnName("edad");
            entity.Property(e => e.Escolaridad)
                .HasMaxLength(100)
                .HasColumnName("escolaridad");
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(50)
                .HasColumnName("estado_civil");
            entity.Property(e => e.HorarioTrabajo)
                .HasMaxLength(100)
                .HasColumnName("horario_trabajo");
            entity.Property(e => e.LugarTrabajo)
                .HasMaxLength(100)
                .HasColumnName("lugar_trabajo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Ocupacion)
                .HasMaxLength(100)
                .HasColumnName("ocupacion");
            entity.Property(e => e.Salario)
                .HasPrecision(12, 2)
                .HasColumnName("salario");
            entity.Property(e => e.TelefonoCasa)
                .HasMaxLength(8)
                .HasColumnName("telefono_casa");
            entity.Property(e => e.TelefonoTrabajo)
                .HasMaxLength(8)
                .HasColumnName("telefono_trabajo");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("rol_pkey");

            entity.ToTable("rol");

            entity.HasIndex(e => e.NombreRol, "rol_nombre_rol_key").IsUnique();

            entity.Property(e => e.IdRol)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_rol");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(50)
                .HasColumnName("nombre_rol");

            entity.HasMany(d => d.IdPermisos).WithMany(p => p.IdRols)
                .UsingEntity<Dictionary<string, object>>(
                    "RolPermiso",
                    r => r.HasOne<Permiso>().WithMany()
                        .HasForeignKey("IdPermiso")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_rol_permiso_permiso"),
                    l => l.HasOne<Rol>().WithMany()
                        .HasForeignKey("IdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_rol_permiso_rol"),
                    j =>
                    {
                        j.HasKey("IdRol", "IdPermiso").HasName("rol_permiso_pkey");
                        j.ToTable("rol_permiso");
                        j.IndexerProperty<int>("IdRol").HasColumnName("id_rol");
                        j.IndexerProperty<int>("IdPermiso").HasColumnName("id_permiso");
                    });
        });

        modelBuilder.Entity<Salud>(entity =>
        {
            entity.HasKey(e => e.IdSalud).HasName("salud_pkey");

            entity.ToTable("salud");

            entity.HasIndex(e => e.IdNino, "salud_id_nino_key").IsUnique();

            entity.Property(e => e.IdSalud)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_salud");
            entity.Property(e => e.Alergias).HasColumnName("alergias");
            entity.Property(e => e.CuidadosEnfermedad).HasColumnName("cuidados_enfermedad");
            entity.Property(e => e.Discapacidad).HasColumnName("discapacidad");
            entity.Property(e => e.Enfermedades).HasColumnName("enfermedades");
            entity.Property(e => e.IdNino).HasColumnName("id_nino");
            entity.Property(e => e.LloroAlNacer).HasColumnName("lloro_al_nacer");
            entity.Property(e => e.NacimientoTermino)
                .HasMaxLength(20)
                .HasColumnName("nacimiento_termino");
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");
            entity.Property(e => e.TipoAlergia)
                .HasMaxLength(150)
                .HasColumnName("tipo_alergia");
            entity.Property(e => e.TipoDiscapacidad)
                .HasMaxLength(150)
                .HasColumnName("tipo_discapacidad");
            entity.Property(e => e.TipoParto)
                .HasMaxLength(50)
                .HasColumnName("tipo_parto");

            entity.HasOne(d => d.IdNinoNavigation).WithOne(p => p.Salud)
                .HasForeignKey<Salud>(d => d.IdNino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_salud_nino");
        });

        modelBuilder.Entity<TipoDocumento>(entity =>
        {
            entity.HasKey(e => e.IdTipoDocumento).HasName("tipo_documento_pkey");

            entity.ToTable("tipo_documento");

            entity.HasIndex(e => e.NombreDocumento, "tipo_documento_nombre_documento_key").IsUnique();

            entity.Property(e => e.IdTipoDocumento)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_tipo_documento");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreDocumento)
                .HasMaxLength(150)
                .HasColumnName("nombre_documento");
            entity.Property(e => e.Obligatorio)
                .HasDefaultValue(false)
                .HasColumnName("obligatorio");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("usuario_pkey");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Usuario1, "usuario_usuario_key").IsUnique();

            entity.Property(e => e.IdUsuario)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_usuario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(255)
                .HasColumnName("contrasena");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Usuario1)
                .HasMaxLength(50)
                .HasColumnName("usuario");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_usuario_rol");
        });

        modelBuilder.Entity<Vacuna>(entity =>
        {
            entity.HasKey(e => e.IdVacuna).HasName("vacuna_pkey");

            entity.ToTable("vacuna");

            entity.HasIndex(e => e.NombreVacuna, "vacuna_nombre_vacuna_key").IsUnique();

            entity.Property(e => e.IdVacuna)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_vacuna");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreVacuna)
                .HasMaxLength(100)
                .HasColumnName("nombre_vacuna");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
