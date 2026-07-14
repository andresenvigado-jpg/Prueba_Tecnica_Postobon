using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Service.Implementaciones.Operacion;
using Prueba.Plataforma.Back.Tests.Helpers;

namespace Prueba.Plataforma.Back.Tests.TablaPosiciones
{
    public class TablaPosicionesServiceTests
    {
        private const int EquipoA = 1;
        private const int EquipoB = 2;
        private const int EquipoC = 3;

        // Crea un contexto con los 3 equipos ya guardados, lista para agregar partidos
        private static (TablaPosicionesService svc, Action<Partido[]> agregarPartidos) Setup(string db)
        {
            var context = DbContextFactory.Create(db);

            context.Equipo.AddRange(
                new Equipo { Id = EquipoA, Nombre = "Equipo A", FechaRegistro = DateTime.UtcNow, Eliminado = false },
                new Equipo { Id = EquipoB, Nombre = "Equipo B", FechaRegistro = DateTime.UtcNow, Eliminado = false },
                new Equipo { Id = EquipoC, Nombre = "Equipo C", FechaRegistro = DateTime.UtcNow, Eliminado = false }
            );
            context.SaveChanges();

            void AgregarPartidos(Partido[] partidos)
            {
                context.Partido.AddRange(partidos);
                context.SaveChanges();
            }

            return (new TablaPosicionesService(context), AgregarPartidos);
        }

        // ── Puntuación ────────────────────────────────────────────────────────────

        [Fact]
        public async Task Victoria_otorga_3_puntos()
        {
            var (svc, add) = Setup("victoria-3pts");
            add([PartidoBuilder.Jugado(1, EquipoA, EquipoB, 2, 0)]);

            var tabla = await svc.Calcular();

            var filaA = tabla.Single(x => x.EquipoId == EquipoA);
            Assert.Equal(3, filaA.PTS);
            Assert.Equal(1, filaA.PG);
            Assert.Equal(0, filaA.PE);
            Assert.Equal(0, filaA.PP);
        }

        [Fact]
        public async Task Derrota_otorga_0_puntos()
        {
            var (svc, add) = Setup("derrota-0pts");
            add([PartidoBuilder.Jugado(1, EquipoA, EquipoB, 0, 2)]);

            var tabla = await svc.Calcular();

            var filaA = tabla.Single(x => x.EquipoId == EquipoA);
            Assert.Equal(0, filaA.PTS);
            Assert.Equal(0, filaA.PG);
            Assert.Equal(0, filaA.PE);
            Assert.Equal(1, filaA.PP);
        }

        [Fact]
        public async Task Empate_otorga_1_punto_a_cada_equipo()
        {
            var (svc, add) = Setup("empate-1pt");
            add([PartidoBuilder.Jugado(1, EquipoA, EquipoB, 1, 1)]);

            var tabla = await svc.Calcular();

            var filaA = tabla.Single(x => x.EquipoId == EquipoA);
            var filaB = tabla.Single(x => x.EquipoId == EquipoB);
            Assert.Equal(1, filaA.PTS);
            Assert.Equal(1, filaB.PTS);
            Assert.Equal(1, filaA.PE);
            Assert.Equal(1, filaB.PE);
        }

        // ── Acumulación de estadísticas ──────────────────────────────────────────

        [Fact]
        public async Task PJ_cuenta_todos_los_partidos_jugados_por_el_equipo()
        {
            var (svc, add) = Setup("pj-contador");
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoB, 1, 0),
                PartidoBuilder.Jugado(2, EquipoA, EquipoC, 2, 2),
                PartidoBuilder.Jugado(3, EquipoB, EquipoA, 3, 0)
            ]);

            var tabla = await svc.Calcular();
            var filaA = tabla.Single(x => x.EquipoId == EquipoA);

            Assert.Equal(3, filaA.PJ);
        }

        [Fact]
        public async Task GF_y_GC_se_acumulan_correctamente()
        {
            var (svc, add) = Setup("gf-gc");
            // A mete 3 goles en total, recibe 2
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoB, 2, 1),
                PartidoBuilder.Jugado(2, EquipoA, EquipoC, 1, 1)
            ]);

            var tabla = await svc.Calcular();
            var filaA = tabla.Single(x => x.EquipoId == EquipoA);

            Assert.Equal(3, filaA.GF);
            Assert.Equal(2, filaA.GC);
        }

        [Fact]
        public async Task DG_es_diferencia_entre_GF_y_GC()
        {
            var (svc, add) = Setup("dg");
            add([PartidoBuilder.Jugado(1, EquipoA, EquipoB, 4, 1)]);

            var tabla = await svc.Calcular();

            Assert.Equal(3,  tabla.Single(x => x.EquipoId == EquipoA).DG);  // 4-1
            Assert.Equal(-3, tabla.Single(x => x.EquipoId == EquipoB).DG);  // 1-4
        }

        // ── Ordenamiento y desempate ─────────────────────────────────────────────

        [Fact]
        public async Task Equipo_con_mas_puntos_queda_primero()
        {
            var (svc, add) = Setup("orden-pts");
            // B y C ganan, A pierde ambos → A debe ser último
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoB, 0, 1),
                PartidoBuilder.Jugado(2, EquipoA, EquipoC, 0, 1)
            ]);

            var tabla = await svc.Calcular();

            Assert.Equal(EquipoA, tabla.Last().EquipoId);
        }

        [Fact]
        public async Task Desempate_por_DG_cuando_PTS_son_iguales()
        {
            var (svc, add) = Setup("desempate-dg");
            // A y B: 3 pts cada uno; A DG=+2, B DG=+1 → A primero
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoC, 3, 1),  // A: DG +2
                PartidoBuilder.Jugado(2, EquipoB, EquipoC, 2, 1)   // B: DG +1
            ]);

            var tabla = await svc.Calcular();

            Assert.Equal(EquipoA, tabla[0].EquipoId);
            Assert.Equal(EquipoB, tabla[1].EquipoId);
        }

        [Fact]
        public async Task Desempate_por_GF_cuando_PTS_y_DG_son_iguales()
        {
            var (svc, add) = Setup("desempate-gf");
            // A y B: 3pts, DG=+3; A tiene GF=5, B tiene GF=3 → A primero
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoC, 5, 2),  // A: GF=5 DG=+3
                PartidoBuilder.Jugado(2, EquipoB, EquipoC, 3, 0)   // B: GF=3 DG=+3
            ]);

            var tabla = await svc.Calcular();

            Assert.Equal(EquipoA, tabla[0].EquipoId);
            Assert.Equal(EquipoB, tabla[1].EquipoId);
        }

        // ── Casos borde ──────────────────────────────────────────────────────────

        [Fact]
        public async Task Sin_partidos_jugados_todos_los_equipos_aparecen_con_ceros()
        {
            var (svc, _) = Setup("sin-partidos");

            var tabla = await svc.Calcular();

            Assert.Equal(3, tabla.Count);
            Assert.All(tabla, f =>
            {
                Assert.Equal(0, f.PTS);
                Assert.Equal(0, f.PJ);
                Assert.Equal(0, f.GF);
            });
        }

        [Fact]
        public async Task Partidos_no_jugados_no_afectan_la_tabla()
        {
            var (svc, add) = Setup("excluir-no-jugados");
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoB, 2, 0),
                PartidoBuilder.Programado(2, EquipoA, EquipoC)     // no debe contar
            ]);

            var tabla = await svc.Calcular();
            var filaA = tabla.Single(x => x.EquipoId == EquipoA);

            Assert.Equal(1, filaA.PJ);
            Assert.Equal(3, filaA.PTS);
        }

        [Fact]
        public async Task Partidos_eliminados_no_afectan_la_tabla()
        {
            var (svc, add) = Setup("excluir-eliminados");
            var p = PartidoBuilder.Jugado(1, EquipoA, EquipoB, 5, 0);
            p.Eliminado = true;
            add([p]);

            var tabla = await svc.Calcular();

            Assert.All(tabla, f => Assert.Equal(0, f.PJ));
        }

        [Fact]
        public async Task Posiciones_asignadas_correctamente_y_empiezan_en_1()
        {
            var (svc, add) = Setup("posiciones");
            add([
                PartidoBuilder.Jugado(1, EquipoA, EquipoB, 1, 0),
                PartidoBuilder.Jugado(2, EquipoA, EquipoC, 1, 0),
                PartidoBuilder.Jugado(3, EquipoB, EquipoC, 1, 0)
            ]);

            var tabla = await svc.Calcular();

            Assert.Equal(3, tabla.Count);
            Assert.Equal(1, tabla[0].Pos);
            Assert.Equal(2, tabla[1].Pos);
            Assert.Equal(3, tabla[2].Pos);
        }
    }
}
