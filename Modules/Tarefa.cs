using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace MinhaApiComControllers.Modules
{
    public class Tarefa
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; }
        [Required]
        public string Descrição { get; set; }

        public DateTime Data { get; set; }

        public enum Status
        {
            pendente,

            concluída

        }

        public bool Finalizada { get; set; }
        [Required]
       
        public Status Statusfinal { get; set; }
        public void Setpendente()
        {
            Statusfinal = Status.pendente;
            Finalizada = false;
        }
        public void SetConcluída()
        {
            Statusfinal = Status.concluída;
            Finalizada = true;
        }  
      
    }
}