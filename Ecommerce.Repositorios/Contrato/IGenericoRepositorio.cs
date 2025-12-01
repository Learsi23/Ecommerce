

using System.Linq.Expressions;

namespace Ecommerce.Repositorios.Contrato;

public interface IGenericoRepositorio<TModelo> where TModelo : class
{

    IQueryable<TModelo> Consultar(Expression<Func<TModelo, bool>>? filtro = null);

    Task<TModelo> Crear(TModelo modelo);
    Task<bool> Editar(TModelo modelo);
    Task<bool> Eliminar(TModelo modelo);
}
