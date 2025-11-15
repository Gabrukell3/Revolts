using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Revolts.Models;

[Table("Usuario")]
public class Usuario
{
    [Key]
    public int IdUsuario { get; set; }


    [Required(ErrorMessage = "Campo Obrigatorio")]
    [Display(Name = "Nome")]
    [StringLength(90)]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Campo Obrigatorio")]
    [Display(Name = "Email")]
    [StringLength(90)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Campo Obrigatorio")]
    [Display(Name = "Senha")]
    [StringLength(90)]
    public string Senha { get; set; }

    [Required(ErrorMessage = "Campo Obrigatorio")]
    [Display(Name = "Data De Nascimento")]
    public DateTime DataNascimento { get; set; }

    [Display(Name = "Tipo de Usuario")]
    public int TipoUsuarioId { get; set; }

    public virtual TipoUsuario? TipoUsuario { get; set; }

    [Display (Name = "Ativo")]
    public bool Ativo { get; set; }
}

