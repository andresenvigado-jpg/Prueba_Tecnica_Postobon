using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Context;

namespace Prueba.Plataforma.Back.Tests.Helpers
{
    internal static class DbContextFactory
    {
        public static PruebaDbContext Create(string dbName)
        {
            var options = new DbContextOptionsBuilder<PruebaDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new PruebaDbContext(options);
        }
    }
}
