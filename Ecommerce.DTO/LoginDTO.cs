

using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTO;

public class LoginDTO
{
  

    [Required(ErrorMessage = "Ingrese correo")]
    public string? Correo { get; set; }

    [Required(ErrorMessage = "Ingrese password")]
    public string? Clave { get; set; }


}
