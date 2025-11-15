using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Revolts.Models;

[Table("tipoUsuario")]
public class TipoUsuario
{
    [Key]
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Campo Obrigatorio")]
    [Display (Name = "tipo de usuario")]
    [StringLength(90)]
    public int DescricaoTipoUsuario { get; set; }

    public List<Usuario> Usuarios { get; set; }

}

