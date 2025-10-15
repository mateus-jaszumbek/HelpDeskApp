using System.ComponentModel.DataAnnotations;

namespace HelpDeskApp.Models
{
        public class Categoria
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Nome { get; set; }
        }
}
