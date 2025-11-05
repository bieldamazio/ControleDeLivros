using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControleDeLivros.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Display(Name = "Título")]
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(200)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "O autor é obrigatório.")]
        [StringLength(150)]
        public string Autor { get; set; }

        [Display(Name = "Ano de Publicação")]
        [Range(1000, 2100, ErrorMessage = "Informe um ano válido.")]
        [Required(ErrorMessage = "O ano de publicação é obrigatório.")]
        public int AnoPublicacao { get; set; }

        [Required(ErrorMessage = "O estoque é obrigatório.")]
        public int Estoque { get; set; }

        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }
    }
}