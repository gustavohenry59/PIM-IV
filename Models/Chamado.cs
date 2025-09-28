using System;
using System.ComponentModel.DataAnnotations;

namespace PIMIV.Models
{
    public class Chamado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "A descrição é obrigatória")]
        public string Descricao { get; set; }

        public string Status { get; set; } = "Aberto";

        [Required]
        public string Categoria { get; set; }

        public DateTime DataAbertura { get; set; } = DateTime.Now;

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}