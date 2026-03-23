using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Livraria_rm560209.Models
{
    [Table("TB_LIVROS")]
    public class Livro
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; }

        [Required]
        [StringLength(150)]
        public string Autor { get; set; }

        [Required]
        [Column(TypeName = "NUMBER(10,2)")]
        public decimal Preco { get; set; }

        [Required]
        public int AnoPublicacao { get; set; }
    }
}