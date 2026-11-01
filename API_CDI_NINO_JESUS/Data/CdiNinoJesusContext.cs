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

    public virtual DbSet<NivelEducativo> NivelesEducativos { get; set; }

    public virtual DbSet<AnioEscolar> AniosEscolares { get; set; }

    public virtual DbSet<Grupo> Grupos { get; set; }

    public virtual DbSet<GrupoDocente> GrupoDocentes { get; set; }

    public virtual DbSet<MatriculaGrupo> MatriculaGrupos { get; set; }

    public virtual DbSet<MatriculaResponsable> MatriculaResponsables { get; set; }

    public virtual DbSet<MovimientoInventario> MovimientoInventarios { get; set; }

    public virtual DbSet<Nino> Ninos { get; set; }

    public virtual DbSet<NinoFamiliar> NinoFamiliars { get; set; }

    public virtual DbSet<NinoVacuna> NinoVacunas { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<PersonaRetiro> PersonaRetiros { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Responsable> Responsables { get; set; }

    public virtual DbSet<Rol> Roles { get; set; }

    public virtual DbSet<Salud> Saluds { get; set; }

    public virtual DbSet<TipoDocumento> TipoDocumentos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioPermiso> UsuarioPermisos { get; set; }

    public virtual DbSet<Vacuna> Vacunas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NivelEducativo>(entity =>
        {
            entity.ToTable("nivel_educativo");
            entity.HasKey(e => e.IdNivel).HasName("nivel_educativo_pkey");
            entity.HasIndex(e => e.Codigo, "uq_nivel_educativo_codigo").IsUnique();
            entity.HasIndex(e => e.Nombre, "uq_nivel_educativo_nombre").IsUnique();
            entity.Property(e => e.IdNivel).UseIdentityAlwaysColumn().HasColumnName("id_nivel");
            entity.Property(e => e.Nombre).HasMaxLength(100).HasColumnName("nombre");
            entity.Property(e => e.Codigo).HasMaxLength(30).HasColumnName("codigo");
            entity.Property(e => e.Descripcion).HasMaxLength(300).HasColumnName("descripcion");
            entity.Property(e => e.Activo).HasDefaultValue(true).HasColumnName("activo");
            entity.Property(e => e.CreadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("creado_en");
            entity.Property(e => e.ActualizadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("actualizado_en");
        });

        modelBuilder.Entity<AnioEscolar>(entity =>
        {
            entity.ToTable("anio_escolar");
            entity.HasKey(e => e.IdAnioEscolar).HasName("anio_escolar_pkey");
            entity.HasIndex(e => e.Codigo, "uq_anio_escolar_codigo").IsUnique();
            entity.Property(e => e.IdAnioEscolar).UseIdentityAlwaysColumn().HasColumnName("id_anio_escolar");
            entity.Property(e => e.Codigo).HasMaxLength(20).HasColumnName("codigo");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("PLANIFICADO").HasColumnName("estado");
            entity.Property(e => e.CreadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("creado_en");
            entity.Property(e => e.ActualizadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("actualizado_en");
        });

        modelBuilder.Entity<Grupo>(entity =>
        {
            entity.ToTable("grupo");
            entity.HasKey(e => e.IdGrupo).HasName("grupo_pkey");
            entity.HasIndex(e => new { e.IdNivel, e.IdAnioEscolar, e.Codigo }, "uq_grupo_nivel_anio_codigo").IsUnique();
            entity.HasIndex(e => new { e.IdNivel, e.IdAnioEscolar, e.Nombre }, "uq_grupo_nivel_anio_nombre").IsUnique();
            entity.Property(e => e.IdGrupo).UseIdentityAlwaysColumn().HasColumnName("id_grupo");
            entity.Property(e => e.IdNivel).HasColumnName("id_nivel");
            entity.Property(e => e.IdAnioEscolar).HasColumnName("id_anio_escolar");
            entity.Property(e => e.Nombre).HasMaxLength(100).HasColumnName("nombre");
            entity.Property(e => e.Codigo).HasMaxLength(30).HasColumnName("codigo");
            entity.Property(e => e.Descripcion).HasMaxLength(300).HasColumnName("descripcion");
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("ACTIVO").HasColumnName("estado");
            entity.Property(e => e.CreadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("creado_en");
            entity.Property(e => e.ActualizadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("actualizado_en");
            entity.HasOne(e => e.Nivel).WithMany(e => e.Grupos).HasForeignKey(e => e.IdNivel).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grupo_nivel");
            entity.HasOne(e => e.AnioEscolar).WithMany(e => e.Grupos).HasForeignKey(e => e.IdAnioEscolar).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grupo_anio_escolar");
        });

        modelBuilder.Entity<GrupoDocente>(entity =>
        {
            entity.ToTable("grupo_docente");
            entity.HasKey(e => e.IdGrupoDocente).HasName("grupo_docente_pkey");
            entity.HasIndex(e => e.IdGrupo, "uq_grupo_docente_vigente").IsUnique().HasFilter("estado = 'VIGENTE'");
            entity.HasIndex(e => new { e.IdGrupo, e.FechaInicio }, "ix_grupo_docente_historial");
            entity.Property(e => e.IdGrupoDocente).UseIdentityAlwaysColumn().HasColumnName("id_grupo_docente");
            entity.Property(e => e.IdGrupo).HasColumnName("id_grupo");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("VIGENTE").HasColumnName("estado");
            entity.Property(e => e.Observaciones).HasMaxLength(500).HasColumnName("observaciones");
            entity.Property(e => e.CreadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("creado_en");
            entity.HasOne(e => e.Grupo).WithMany(e => e.Docentes).HasForeignKey(e => e.IdGrupo).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grupo_docente_grupo");
        });

        modelBuilder.Entity<MatriculaGrupo>(entity =>
        {
            entity.ToTable("matricula_grupo");
            entity.HasKey(e => e.IdMatriculaGrupo).HasName("matricula_grupo_pkey");
            entity.HasIndex(e => e.IdMatricula, "uq_matricula_grupo_vigente").IsUnique().HasFilter("estado = 'VIGENTE'");
            entity.HasIndex(e => new { e.IdGrupo, e.FechaInicio }, "ix_matricula_grupo_grupo_historial");
            entity.Property(e => e.IdMatriculaGrupo).UseIdentityAlwaysColumn().HasColumnName("id_matricula_grupo");
            entity.Property(e => e.IdMatricula).HasColumnName("id_matricula");
            entity.Property(e => e.IdGrupo).HasColumnName("id_grupo");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("VIGENTE").HasColumnName("estado");
            entity.Property(e => e.Observaciones).HasMaxLength(500).HasColumnName("observaciones");
            entity.Property(e => e.CreadoEn).HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("creado_en");
            entity.HasOne(e => e.Grupo).WithMany(e => e.Matriculas).HasForeignKey(e => e.IdGrupo).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_matricula_grupo_grupo");
            entity.HasOne(e => e.Matricula).WithMany(e => e.Grupos).HasForeignKey(e => e.IdMatricula).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_matricula_grupo_matricula");
        });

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
            entity.Property(e => e.IdPersona).HasColumnName("id_persona");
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

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.ContactosEmergencia)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contacto_emergencia_persona");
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

            entity.HasIndex(e => e.IdPersona, "uq_familiar_id_persona")
                .IsUnique()
                .HasFilter("id_persona IS NOT NULL");

            entity.Property(e => e.IdFamiliar)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_familiar");
            entity.Property(e => e.IdPersona).HasColumnName("id_persona");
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

            entity.HasOne(d => d.IdPersonaNavigation).WithOne(p => p.Familiar)
                .HasForeignKey<Familiar>(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_familiar_persona");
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

            entity.HasIndex(e => new { e.IdNino, e.FechaMatricula }, "ix_matricula_id_nino_fecha")
                .IsDescending(false, true);
            entity.HasIndex(e => e.IdNino, "uq_matricula_nino_vigente")
                .IsUnique()
                .HasFilter("estado = 'VIGENTE'");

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
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue(Matricula.EstadoPorClasificar)
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.MotivoCierre)
                .HasMaxLength(300)
                .HasColumnName("motivo_cierre");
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
            entity.HasKey(e => e.IdNinoVacuna).HasName("nino_vacuna_pkey");

            entity.ToTable("nino_vacuna");

            entity.HasIndex(e => new { e.IdNino, e.IdVacuna, e.NumeroDosis }, "uq_nino_vacuna_dosis").IsUnique();

            entity.Property(e => e.IdNinoVacuna)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_nino_vacuna");

            entity.Property(e => e.IdNino).HasColumnName("id_nino");
            entity.Property(e => e.IdVacuna).HasColumnName("id_vacuna");
            entity.Property(e => e.NumeroDosis)
                .HasDefaultValue(1)
                .HasColumnName("numero_dosis");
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
            entity.Property(e => e.IdPersona).HasColumnName("id_persona");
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

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.AutorizacionesRetiro)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_persona_retiro_persona");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("persona_pkey");

            entity.ToTable("persona");

            entity.HasIndex(e => new { e.TipoDocumento, e.NumeroDocumento }, "ix_persona_documento")
                .HasFilter("tipo_documento IS NOT NULL AND numero_documento IS NOT NULL");

            entity.Property(e => e.IdPersona)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_persona");
            entity.Property(e => e.Nombres)
                .HasMaxLength(100)
                .HasColumnName("nombres");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(100)
                .HasColumnName("apellidos");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(30)
                .HasColumnName("tipo_documento");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(30)
                .HasColumnName("numero_documento");
            entity.Property(e => e.TelefonoPrincipal)
                .HasMaxLength(20)
                .HasColumnName("telefono_principal");
            entity.Property(e => e.DireccionPrincipal).HasColumnName("direccion_principal");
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

            entity.HasIndex(e => e.IdPersona, "uq_responsables_id_persona")
                .IsUnique()
                .HasFilter("id_persona IS NOT NULL");

            entity.Property(e => e.IdResponsable)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_responsable");
            entity.Property(e => e.IdPersona).HasColumnName("id_persona");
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

            entity.HasOne(d => d.IdPersonaNavigation).WithOne(p => p.Responsable)
                .HasForeignKey<Responsable>(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_responsables_persona");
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

        modelBuilder.Entity<UsuarioPermiso>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdPermiso })
                .HasName("usuario_permiso_pkey");
            entity.ToTable("usuario_permiso");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdPermiso).HasColumnName("id_permiso");
            entity.Property(e => e.Permitido).HasColumnName("permitido");

            entity.HasOne(e => e.Usuario).WithMany(u => u.UsuarioPermisos)
                .HasForeignKey(e => e.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_usuario_permiso_usuario");
            entity.HasOne(e => e.Permiso).WithMany(p => p.UsuarioPermisos)
                .HasForeignKey(e => e.IdPermiso)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_usuario_permiso_permiso");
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
