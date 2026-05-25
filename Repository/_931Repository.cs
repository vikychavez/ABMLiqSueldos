
using Microsoft.EntityFrameworkCore;
using ABMLiqSueldos.Models;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Data;

namespace ABMLiqSueldos.Repository
{
    public class _931Repository
    {
        private readonly _931Context _context;
        public _931Repository(_931Context context)
        {
            _context = context;
        }
        public async Task<List<_931>> ABM_931Seleccionar()
        {
            return await _context.Valores
               .FromSqlRaw("EXEC ABM_931Seleccionar")
               .ToListAsync();
        }
        public async Task<int> ABM_931Actualizar(int id,decimal valor,int usuario)
        {
            var resultado = await _context.Set<ResultadoSP>()
            .FromSqlRaw(
            "EXEC ABM_931Actualizar @Id, @Valor, @Usuario",
            new SqlParameter("@Id", id),
            new SqlParameter("@Valor", valor),
            new SqlParameter("@Usuario", usuario)
            )
            .AsNoTracking()
            .ToListAsync();

            return resultado.FirstOrDefault()?.FilasAfectadas ?? 0;

        }
        public async Task<Usuarios> UsuarioSeleccionar(
     string usuario,
     string password)
        {
            var resultado = await _context.Set<Usuarios>()
                .FromSqlRaw(
                    "EXEC UsuariosSeleccionar @usuario,@contraseña",
                    new SqlParameter("@usuario", usuario),
                    new SqlParameter("@contraseña", password)
                )
                .AsNoTracking()
                .ToListAsync();

            return resultado.FirstOrDefault();
        }

    }
}
