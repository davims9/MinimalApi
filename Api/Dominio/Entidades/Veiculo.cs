using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinimalApi.Api.Dominio.Entidades;

public class Veiculo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; } = default!;

    [Required(ErrorMessage = "nome é obrigatório")]
    [StringLength(150)]
    public string Nome { get; set; } = default!;

    [Required(ErrorMessage = "marca é obrigatório")]
    [StringLength(100)]
    public string Marca { get; set; } = default!;

    [Required(ErrorMessage = "ano é obrigatório")]
    public int Ano { get; set; } = default!;
}