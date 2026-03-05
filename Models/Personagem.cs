using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CsharpAPI.Models
{
    public class Personagem
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Nome é um campo obrigatório")]
        [MaxLength(50, ErrorMessage = "Nome precisa ter no máximo 50 caracteres")]
        [MinLength(3, ErrorMessage = "Nome precisa ter no mínimo 3 caracteres")]
        public string Nome { get; set; }
        public string Tipo { get; set; }
    }
}