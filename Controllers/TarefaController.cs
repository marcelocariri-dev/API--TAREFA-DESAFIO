using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaApiComControllers.Context;
using MinhaApiComControllers.Modules;

namespace MinhaApiComControllers.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly TarefaContext context;
        public TarefaController(TarefaContext _context)
        {
            context = _context;
        }

        [HttpGet("tarefa/{id}")]
        public async Task<IActionResult> GetTarefa(int id)
        {
            var query = await context.Tarefas.FirstOrDefaultAsync(i => i.Id == id);
            if (query == null)
            {
                return NotFound();
            }
            return Ok(query);
        }


        [HttpGet("tarefa/obtertodos")]
        public async Task<IActionResult> GetTodos()
        {
            var todos = await context.Tarefas.ToListAsync();
            if (todos == null)
            {
                return NotFound();
            }
            return Ok(todos);
        }

        [HttpGet("tarefa/ObterPorTitulo")]

        public async Task<IActionResult> GetPorTitulo(string nome)
        {
            IQueryable<Tarefa> Titulo = context.Tarefas.Where(t => t.Nome == nome);

            if (Titulo is null)
            {
                return NotFound();
            }
            return Ok(await Titulo.ToListAsync());
        }
        [HttpGet("Tarefa/ObterPorData")]
        public async Task<IActionResult> GetporData(DateTime data)
        {
            IQueryable<Tarefa> Data = context.Tarefas.Where(d => d.Data == data);

            if (Data is null)
            {
                return NotFound();
            }
            return Ok(await Data.ToListAsync());

        }
        [HttpGet("Tarefa/ObterStatus")]
        public async Task<IActionResult> GetStatus(string status)
        {
            IQueryable<Tarefa> Status = context.Tarefas.Where(d => d.Statusfinal.ToString() == status);
            if (Status is null)
            {
                return NotFound();
            }
            return Ok(await Status.ToListAsync());



        }

        [HttpPost("tarefa")]
        public async Task<IActionResult> PostTarefa([FromBody] int id, string nome, string descrição, DateTime data)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var resposta = new List<Tarefa>();
            Tarefa tarefa = new Tarefa();
            {

                tarefa.Nome = nome;
                tarefa.Descrição = descrição;
                tarefa.Data = DateTime.Now;
            }
            tarefa.Setpendente();
            resposta.Add(tarefa);
            context.Tarefas.Add(tarefa);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"erro ao salvar banco de dados {ex.Message}");
                return StatusCode(500, "Não foi possível salvar no banco de dados");
            }
            return CreatedAtAction(nameof(GetTodos), new { }, resposta);

        }
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateTarefa([FromBody] int id, string nome, string descricao, string status)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var BuscaId = await context.Tarefas.FirstOrDefaultAsync(I => id == I.Id);
            if (BuscaId == null) {
                return NotFound();
            }
            {
                BuscaId.Nome = nome;
                BuscaId.Descrição = descricao;
                BuscaId.Data = DateTime.Now;
                if (status == "Pendente")
                {
                    BuscaId.Setpendente();
                    Console.WriteLine("colocamos pendente");
                }else
                {
                    BuscaId.SetConcluída();
                }
                try
                {
                    await context.SaveChangesAsync();
                    return Ok(BuscaId);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERRO AO SALVAR NO BANCO {ex.Message}");
                    return StatusCode(500, "Não Foi possível salvar no banco de dados");
                }

            }
            return NoContent();

        }
        [HttpDelete("deleteTarefa")]
        public async Task<IActionResult> DeleteTarefa(int id)
        {
            var TarefaDelete = await context.Tarefas.FirstOrDefaultAsync(I => I.Id == id);


            if (TarefaDelete is null)
            {
                return NotFound();
            }
            context.Tarefas.Remove(TarefaDelete);

            try
            {
                await context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                return StatusCode(500, "Não Foi possível salvar no banco de dados");

            }
}

    }

  
}