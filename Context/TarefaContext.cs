using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinhaApiComControllers.Modules;

namespace MinhaApiComControllers.Context
{
    public class TarefaContext : DbContext
    {
        public TarefaContext(DbContextOptions<TarefaContext> options) : base(options)
        {

        }
        public DbSet<Tarefa> Tarefas { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tarefa>().
            HasData(new Tarefa { Id = 1, Nome = "FAZER FAXINA", Descrição = "SEM DESCRIÇÃO", Statusfinal = Tarefa.Status.pendente, Data = new DateTime(2025, 8, 15), Finalizada = false }
            );
            base.OnModelCreating(modelBuilder);
          }
    }
}