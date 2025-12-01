

using Ecommerce.DTO;
using Ecommerce.Modelos;

namespace Ecommerce.Servicios.Implementacion;

public interface IVentaServicio
{
    
    Task<VentaDTO> Registrar(VentaDTO modelo);  


}
