using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinimalApi.Dominio.Entidades
{
    public class Administrador
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } = default!;
        [Required(ErrorMessage = "O email é obrigatório.")]
        [StringLength(255)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "a senha não pode ser em branco")]
        [StringLength(50)]
        public string Senha { get; set; } = default!;

        [Required(ErrorMessage = "perfil obrigatorio")]
        [StringLength(10)]
        public string Perfil { get; set; } = default!;
        

    }
        
}
