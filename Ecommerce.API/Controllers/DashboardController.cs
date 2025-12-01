using Ecommerce.DTO;
using Ecommerce.Servicios.Implementacion;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController(IDashboardServicio dashboardServicio) : ControllerBase
    {
        private readonly IDashboardServicio _dashboardServicio = dashboardServicio;

    

        [HttpGet("Resumen")]

        public IActionResult Resumen()
        {
            var response = new ResponseDTO<DashboardDTO>();

            try
            {


                response.EsCorrecto = true;
                response.Resultado =  _dashboardServicio.Resumen();
            }
            catch (Exception ex)
            {
                response.EsCorrecto = false;
                response.Mensaje = ex.Message;
            }

            return Ok(response);
        }





    }
}
