using Ecommerce.Modelos;

namespace Ecommerce.Repositorios.Contrato;

public interface IVentaRepositorio : IGenericoRepositorio<Venta>
{

    Task<Venta> Registrar(Venta modelo);


}
