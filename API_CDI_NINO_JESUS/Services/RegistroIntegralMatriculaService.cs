using API_CDI_NINO_JESUS.Data;
using API_CDI_NINO_JESUS.DTOs;
using Microsoft.EntityFrameworkCore;

namespace API_CDI_NINO_JESUS.Services;

public sealed class RegistroIntegralMatriculaService(CdiNinoJesusContext db)
{
    public async Task<RegistroIntegralMatriculaResponse> RegistrarAsync(RegistroIntegralMatriculaRequest request, CancellationToken ct)
    {
        if (request.Nino.IdNino.HasValue == (request.Nino.Nuevo is not null))
            throw new RegistroIntegralException("Indique exactamente un niño existente o los datos de un niño nuevo.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var personas = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var nino = request.Nino.IdNino is int id
                ? await db.Ninos.SingleOrDefaultAsync(x => x.IdNino == id, ct)
                    ?? throw new RegistroIntegralException("El niño seleccionado no existe.")
                : CrearNino(request.Nino.Nuevo ?? throw new RegistroIntegralException("Debe seleccionar un niño o registrar sus datos."));
            if (nino.IdNino == 0) { db.Ninos.Add(nino); await db.SaveChangesAsync(ct); }

            var matriculas = await db.Matriculas.Where(x => x.IdNino == nino.IdNino).ToListAsync(ct);
            if (request.MatriculasLegadas.Select(x => x.IdMatricula).Distinct().Count() != request.MatriculasLegadas.Count)
                throw new RegistroIntegralException("No repita matrículas en la lista de clasificación histórica.");
            var resoluciones = request.MatriculasLegadas.ToDictionary(x => x.IdMatricula);
            foreach (var vieja in matriculas.Where(x => x.Estado == Matricula.EstadoPorClasificar))
            {
                if (!resoluciones.TryGetValue(vieja.IdMatricula, out var r) || !r.Confirmar || r.FechaFin is null || r.EstadoFinal is not (Matricula.EstadoCerrada or Matricula.EstadoAnulada))
                    throw new RegistroIntegralException($"La matrícula histórica {vieja.IdMatricula} requiere una resolución explícita antes de continuar.");
                if (r.FechaFin < vieja.FechaMatricula) throw new RegistroIntegralException($"La fecha de fin de la matrícula {vieja.IdMatricula} no puede ser anterior a su fecha de inicio.");
                vieja.Estado = r.EstadoFinal;
                vieja.FechaFin = r.FechaFin;
                vieja.MotivoCierre = r.Motivo;
            }
            if (resoluciones.Keys.Except(matriculas.Select(x => x.IdMatricula)).Any())
                throw new RegistroIntegralException("Una resolución refiere a una matrícula que no pertenece al niño.");

            var vigentes = matriculas.Where(x => x.Estado == Matricula.EstadoVigente).ToList();
            if (vigentes.Count > 1) throw new RegistroIntegralException("El historial contiene más de una matrícula vigente. Requiere revisión antes de registrar otra.");
            var vigente = vigentes.SingleOrDefault();
            int? cerrada = null;
            if (vigente is not null)
            {
                if (request.IdMatriculaVigenteACerrar != vigente.IdMatricula || !request.ConfirmarCierreMatriculaVigente || request.FechaFinMatriculaAnterior is null)
                    throw new RegistroIntegralException("El niño ya tiene matrícula vigente. Confirme explícitamente su cierre e indique la fecha de fin.");
                if (request.FechaFinMatriculaAnterior < vigente.FechaMatricula || request.FechaFinMatriculaAnterior > request.Matricula.FechaMatricula)
                    throw new RegistroIntegralException("La fecha de cierre debe estar entre el inicio de la matrícula vigente y la nueva matrícula.");
                vigente.Estado = Matricula.EstadoCerrada;
                vigente.FechaFin = request.FechaFinMatriculaAnterior;
                cerrada = vigente.IdMatricula;
            }
            else if (request.IdMatriculaVigenteACerrar is not null || request.ConfirmarCierreMatriculaVigente)
                throw new RegistroIntegralException("No existe una matrícula vigente que corresponda cerrar.");

            var matricula = new Matricula
            {
                IdNino = nino.IdNino, FechaMatricula = request.Matricula.FechaMatricula ?? DateOnly.FromDateTime(DateTime.UtcNow),
                AreaCdi = request.Matricula.AreaCdi, Nivel = request.Matricula.Nivel,
                CuotaMensual = request.Matricula.CuotaMensual, Observaciones = request.Matricula.Observaciones,
                Estado = Matricula.EstadoVigente
            };
            db.Matriculas.Add(matricula);
            await db.SaveChangesAsync(ct);

            var personaIds = await ResolverPersonasAsync(request.Personas, personas, ct);
            foreach (var item in request.Responsables)
            {
                var persona = PersonaId(item.Persona, personaIds);
                var perfil = await db.Responsables.SingleOrDefaultAsync(x => x.IdPersona == persona, ct);
                if (perfil is null)
                {
                    var p = await db.Personas.SingleAsync(x => x.IdPersona == persona, ct);
                    perfil = new Responsable { IdPersona = persona, Nombre = p.Nombres, Apellido = p.Apellidos, Cedula = p.NumeroDocumento is { Length: <= 20 } ? p.NumeroDocumento : null, Celular = p.TelefonoPrincipal is { Length: <= 8 } ? p.TelefonoPrincipal : null, DireccionActual = p.DireccionPrincipal ?? string.Empty };
                    db.Responsables.Add(perfil);
                }
                AplicarPerfil(item.Perfil, perfil);
                db.MatriculaResponsables.Add(new MatriculaResponsable { IdMatricula = matricula.IdMatricula, IdResponsableNavigation = perfil, Parentesco = item.Parentesco });
            }
            foreach (var item in request.Familiares)
            {
                var persona = PersonaId(item.Persona, personaIds);
                var perfil = await db.Familiars.SingleOrDefaultAsync(x => x.IdPersona == persona, ct);
                if (perfil is null)
                {
                    var p = await db.Personas.SingleAsync(x => x.IdPersona == persona, ct);
                    perfil = new Familiar { IdPersona = persona, Nombre = p.Nombres, Apellido = p.Apellidos, Cedula = p.NumeroDocumento is { Length: <= 20 } ? p.NumeroDocumento : null };
                    db.Familiars.Add(perfil);
                }
                perfil.Edad = item.Perfil.Edad ?? perfil.Edad; perfil.Escolaridad = item.Perfil.Escolaridad ?? perfil.Escolaridad; perfil.Ocupacion = item.Perfil.Ocupacion ?? perfil.Ocupacion; perfil.LugarTrabajo = item.Perfil.LugarTrabajo ?? perfil.LugarTrabajo;
                if (!await db.NinoFamiliars.AnyAsync(x => x.IdNino == nino.IdNino && x.IdFamiliar == perfil.IdFamiliar, ct))
                    db.NinoFamiliars.Add(new NinoFamiliar { IdNinoNavigation = nino, IdFamiliarNavigation = perfil, Parentesco = item.Parentesco });
            }
            foreach (var item in request.ContactosEmergencia)
            {
                var p = await db.Personas.SingleAsync(x => x.IdPersona == PersonaId(item.Persona, personaIds), ct);
                db.ContactoEmergencia.Add(new ContactoEmergencium { IdMatricula = matricula.IdMatricula, IdPersona = p.IdPersona, NombreContacto = p.Nombres, ApellidoContacto = p.Apellidos, Celular = p.TelefonoPrincipal is { Length: <= 8 } ? p.TelefonoPrincipal : null, Direccion = p.DireccionPrincipal, Parentesco = item.Parentesco, EsContactoPrincipal = item.EsPrincipal });
            }
            foreach (var item in request.PersonasAutorizadas)
            {
                var p = await db.Personas.SingleAsync(x => x.IdPersona == PersonaId(item.Persona, personaIds), ct);
                db.PersonaRetiros.Add(new PersonaRetiro { IdMatricula = matricula.IdMatricula, IdPersona = p.IdPersona, Nombre = p.Nombres, Apellido = p.Apellidos, Telefono = p.TelefonoPrincipal is { Length: <= 8 } ? p.TelefonoPrincipal : null, Parentesco = item.Parentesco, HorarioRetiro = item.HorarioRetiro, EsAutorizada = item.EsAutorizada, Observaciones = item.Observaciones });
            }
            if (request.Salud is not null)
            {
                var salud = await db.Saluds.SingleOrDefaultAsync(x => x.IdNino == nino.IdNino, ct);
                if (salud is null) { salud = new Salud { IdNino = nino.IdNino }; db.Saluds.Add(salud); }
                salud.NacimientoTermino = request.Salud.NacimientoTermino ?? salud.NacimientoTermino; salud.TipoParto = request.Salud.TipoParto ?? salud.TipoParto; salud.LloroAlNacer = request.Salud.LloroAlNacer ?? salud.LloroAlNacer;
                salud.Enfermedades = request.Salud.Enfermedades ?? salud.Enfermedades; salud.Alergias = request.Salud.Alergias ?? salud.Alergias; salud.TipoAlergia = request.Salud.TipoAlergia ?? salud.TipoAlergia;
                salud.Discapacidad = request.Salud.Discapacidad ?? salud.Discapacidad; salud.TipoDiscapacidad = request.Salud.TipoDiscapacidad ?? salud.TipoDiscapacidad; salud.CuidadosEnfermedad = request.Salud.CuidadosEnfermedad ?? salud.CuidadosEnfermedad; salud.Observaciones = request.Salud.Observaciones ?? salud.Observaciones;
            }
            if (request.Habitos is not null)
            {
                var habito = await db.Habitos.SingleOrDefaultAsync(x => x.IdNino == nino.IdNino, ct);
                if (habito is null) { habito = new Habito { IdNino = nino.IdNino }; db.Habitos.Add(habito); }
                habito.Apetito = request.Habitos.Apetito ?? habito.Apetito; habito.Sueno = request.Habitos.Sueno ?? habito.Sueno; habito.PreferenciaMusica = request.Habitos.PreferenciaMusica ?? habito.PreferenciaMusica;
                habito.SuccionDedo = request.Habitos.SuccionDedo ?? habito.SuccionDedo; habito.UsoChupete = request.Habitos.UsoChupete ?? habito.UsoChupete; habito.UsaColchon = request.Habitos.UsaColchon ?? habito.UsaColchon; habito.UsaAlmohada = request.Habitos.UsaAlmohada ?? habito.UsaAlmohada;
                habito.PresentaBerrinches = request.Habitos.PresentaBerrinches ?? habito.PresentaBerrinches; habito.Comportamiento = request.Habitos.Comportamiento ?? habito.Comportamiento; habito.TipoJuego = request.Habitos.TipoJuego ?? habito.TipoJuego;
                habito.ControlEsfinteres = request.Habitos.ControlEsfinteres ?? habito.ControlEsfinteres; habito.Miedos = request.Habitos.Miedos ?? habito.Miedos; habito.Observaciones = request.Habitos.Observaciones ?? habito.Observaciones;
            }
            if (request.DosisVacunas.GroupBy(x => (x.IdVacuna, x.NumeroDosis)).Any(g => g.Count() > 1)) throw new RegistroIntegralException("Una vacuna y número de dosis no pueden repetirse en la misma solicitud.");
            foreach (var dose in request.DosisVacunas)
            {
                if (!await db.Vacunas.AnyAsync(v => v.IdVacuna == dose.IdVacuna, ct)) throw new RegistroIntegralException($"No existe la vacuna {dose.IdVacuna}.");
                if (await db.NinoVacunas.AnyAsync(v => v.IdNino == nino.IdNino && v.IdVacuna == dose.IdVacuna && v.NumeroDosis == dose.NumeroDosis, ct)) throw new RegistroIntegralException($"La dosis {dose.NumeroDosis} de la vacuna {dose.IdVacuna} ya está registrada para este niño.");
                db.NinoVacunas.Add(new NinoVacuna { IdNino = nino.IdNino, IdVacuna = dose.IdVacuna, NumeroDosis = dose.NumeroDosis, Aplicada = dose.Aplicada, FechaAplicacion = dose.FechaAplicacion, Observacion = dose.Observacion });
            }
            if (request.Documentos.GroupBy(x => x.IdTipoDocumento).Any(g => g.Count() > 1)) throw new RegistroIntegralException("No repita tipos de documento dentro de una matrícula.");
            foreach (var doc in request.Documentos)
            {
                if (!await db.TipoDocumentos.AnyAsync(t => t.IdTipoDocumento == doc.IdTipoDocumento, ct)) throw new RegistroIntegralException($"No existe el tipo de documento {doc.IdTipoDocumento}.");
                db.Documentos.Add(new Documento { IdMatricula = matricula.IdMatricula, IdTipoDocumento = doc.IdTipoDocumento, Entregado = doc.Entregado, FechaEntrega = doc.FechaEntrega, Observacion = doc.Observacion });
            }
            if (request.Casa is not null) db.Casas.Add(new Casa { IdMatricula = matricula.IdMatricula, TipoCasa = request.Casa.TipoCasa, TituloPropiedad = request.Casa.TituloPropiedad, EstadoCasa = request.Casa.EstadoCasa });
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new RegistroIntegralMatriculaResponse { IdNino = nino.IdNino, IdMatricula = matricula.IdMatricula, IdMatriculaCerrada = cerrada, Personas = personaIds };
        }
        catch { await tx.RollbackAsync(ct); throw; }
    }

    private async Task<Dictionary<string, int>> ResolverPersonasAsync(List<PersonaReferenciaDto> refs, Dictionary<string, int> output, CancellationToken ct)
    {
        if (refs.Select(x => x.Referencia).Distinct(StringComparer.OrdinalIgnoreCase).Count() != refs.Count) throw new RegistroIntegralException("Las referencias de persona deben ser únicas.");
        foreach (var r in refs)
        {
            if ((r.IdPersona.HasValue ? 1 : 0) + (r.Nueva is not null ? 1 : 0) != 1) throw new RegistroIntegralException($"La persona '{r.Referencia}' debe seleccionarse o registrarse una sola vez.");
            if (r.IdPersona is int id)
            {
                if (!await db.Personas.AnyAsync(x => x.IdPersona == id, ct)) throw new RegistroIntegralException($"La persona {id} no existe.");
                output.Add(r.Referencia, id);
            }
            else
            {
                var dto = r.Nueva!;
                if (!string.IsNullOrWhiteSpace(dto.NumeroDocumento) && await db.Personas.AnyAsync(x => x.TipoDocumento == dto.TipoDocumento && x.NumeroDocumento == dto.NumeroDocumento, ct))
                    throw new RegistroIntegralException("Ya existe una persona con ese documento. Búsquela y selecciónela; no se fusionaron registros.");
                var p = new Persona { Nombres = dto.Nombres.Trim(), Apellidos = dto.Apellidos.Trim(), TipoDocumento = dto.TipoDocumento, NumeroDocumento = dto.NumeroDocumento, TelefonoPrincipal = dto.TelefonoPrincipal, DireccionPrincipal = dto.DireccionPrincipal };
                db.Personas.Add(p); await db.SaveChangesAsync(ct); output.Add(r.Referencia, p.IdPersona);
            }
        }
        return output;
    }

    private static int PersonaId(string key, Dictionary<string, int> ids) => ids.TryGetValue(key, out var id) ? id : throw new RegistroIntegralException($"No se definió la persona '{key}'.");
    private static void AplicarPerfil(ResponsablePerfilRegistroDto dto, Responsable e)
    {
        e.Edad = dto.Edad ?? e.Edad; e.Ocupacion = dto.Ocupacion ?? e.Ocupacion; e.Escolaridad = dto.Escolaridad ?? e.Escolaridad;
        e.LugarTrabajo = dto.LugarTrabajo ?? e.LugarTrabajo; e.TelefonoTrabajo = dto.TelefonoTrabajo ?? e.TelefonoTrabajo;
        e.HorarioTrabajo = dto.HorarioTrabajo ?? e.HorarioTrabajo; e.Salario = dto.Salario ?? e.Salario; e.EstadoCivil = dto.EstadoCivil ?? e.EstadoCivil;
    }
    private static Nino CrearNino(NinoCreateDto d) => new() { NombreNino = d.NombreNino, ApellidoNino = d.ApellidoNino, NombreConocido = d.NombreConocido, LugarNacimiento = d.LugarNacimiento, DepartamentoNacimiento = d.DepartamentoNacimiento, MunicipioNacimiento = d.MunicipioNacimiento, FechaNacimiento = d.FechaNacimiento, Direccion = d.Direccion, TieneHermanos = d.TieneHermanos, HermanosMenores7 = d.HermanosMenores7, HermanosMayores7 = d.HermanosMayores7, Activo = d.Activo };
}

public sealed class RegistroIntegralException(string message) : Exception(message);
