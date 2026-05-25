using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ABMLiqSueldos.Models
{
    public class _931Context:DbContext
    {
        
            public _931Context(DbContextOptions<_931Context> options) : base(options)
            {
            }

            public DbSet<_931> Valores { get; set; }
        public DbSet<ResultadoSP> ResultadoSPs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<_931>();
            modelBuilder.Entity<ResultadoSP>().HasNoKey();
            modelBuilder.Entity<Usuarios>().HasNoKey();


        }
    }
}

