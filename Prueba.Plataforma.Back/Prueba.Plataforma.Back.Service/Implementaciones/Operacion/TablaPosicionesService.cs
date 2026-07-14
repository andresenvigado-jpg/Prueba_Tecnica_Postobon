using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Context;
using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.Service.Implementaciones.Operacion
{
    public class TablaPosicionesService : ITablaPosicionesService
    {
        private readonly PruebaDbContext _context;

        public TablaPosicionesService(PruebaDbContext context)
        {
            _context = context;
        }

        public async Task<List<TablaPosicionesViewModel>> Calcular()
        {
            var partidos = await _context.Partido
                .AsNoTracking()
                .Include(p => p.LocalTeam)
                .Include(p => p.VisitanteTeam)
                .Where(p => p.Estado == EstadoPartido.Jugado && !p.Eliminado)
                .ToListAsync();

            var equipos = await _context.Equipo
                .AsNoTracking()
                .Where(e => !e.Eliminado)
                .ToDictionaryAsync(e => e.Id);

            // Acumular estadísticas por equipo
            var stats = new Dictionary<int, FilaStats>();

            foreach (var partido in partidos)
            {
                var local = partido.LocalTeamId;
                var visitante = partido.VisitanteTeamId;
                var gfLocal = partido.LocalScore!.Value;
                var gfVisit = partido.VisitanteScore!.Value;

                if (!stats.ContainsKey(local)) stats[local] = new FilaStats();
                if (!stats.ContainsKey(visitante)) stats[visitante] = new FilaStats();

                stats[local].GF += gfLocal;
                stats[local].GC += gfVisit;
                stats[visitante].GF += gfVisit;
                stats[visitante].GC += gfLocal;

                if (gfLocal > gfVisit)
                {
                    stats[local].PG++;
                    stats[visitante].PP++;
                }
                else if (gfLocal < gfVisit)
                {
                    stats[local].PP++;
                    stats[visitante].PG++;
                }
                else
                {
                    stats[local].PE++;
                    stats[visitante].PE++;
                }
            }

            // Incluir equipos que aún no tienen partidos jugados
            foreach (var id in equipos.Keys)
                if (!stats.ContainsKey(id))
                    stats[id] = new FilaStats();

            // Construir filas y aplicar criterios de desempate
            // Orden: 1) PTS  2) DG  3) GF
            // Head-to-head (criterio 4) no implementado en esta versión básica.
            // Para aplicarlo habría que filtrar los partidos entre los equipos empatados
            // y recalcular PTS/DG/GF solo entre ellos, insertando ese sub-ranking.
            var tabla = stats
                .Select(kv =>
                {
                    var s = kv.Value;
                    var pts = s.PG * 3 + s.PE;
                    var dg = s.GF - s.GC;
                    var equipo = equipos.TryGetValue(kv.Key, out var e) ? e : null;
                    return new TablaPosicionesViewModel
                    {
                        EquipoId = kv.Key,
                        Equipo = equipo?.Nombre ?? $"Equipo {kv.Key}",
                        EscudoUrl = equipo?.EscudoUrl,
                        PJ = s.PG + s.PE + s.PP,
                        PG = s.PG,
                        PE = s.PE,
                        PP = s.PP,
                        GF = s.GF,
                        GC = s.GC,
                        DG = dg,
                        PTS = pts
                    };
                })
                .OrderByDescending(x => x.PTS)
                .ThenByDescending(x => x.DG)
                .ThenByDescending(x => x.GF)
                .ThenBy(x => x.Equipo)
                .ToList();

            for (var i = 0; i < tabla.Count; i++)
                tabla[i].Pos = i + 1;

            return tabla;
        }

        private sealed class FilaStats
        {
            public int PG { get; set; }
            public int PE { get; set; }
            public int PP { get; set; }
            public int GF { get; set; }
            public int GC { get; set; }
        }
    }
}
