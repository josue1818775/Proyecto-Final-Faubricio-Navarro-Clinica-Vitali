using API_Clinica_Vitali.Autenticación;
using API_Clinica_Vitali.Data;
using API_Clinica_Vitali.Modelo;
using Microsoft.AspNetCore.Mvc;

namespace API_Clinica_Vitali.Controllers
{
    // Controlador encargado de gestionar las operaciones CRUD de citas médicas.
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class CitaMedicaController : ControllerBase
    {
        CitaMedicaQuery citaQuery;

        // Constructor del controlador.
        public CitaMedicaController()
        {
            citaQuery = new CitaMedicaQuery();
        }

        // Obtiene la lista completa de citas médicas.
        [HttpGet]
        public List<CitaMedica> Get()
        {
            List<CitaMedica> citas = citaQuery.GetCitas();
            return citas;
        }

        // Busca una cita médica por su identificador.
        [HttpGet("{id}")]
        public CitaMedica Get(int id)
        {
            CitaMedica cita = citaQuery.BuscarCita(id);
            return cita;
        }

        // Agrega una nueva cita médica.
        [HttpPost]
        public void Post([FromBody] CitaMedica cita)
        {
            citaQuery.AgregarCita(cita);
        }

        // Actualiza la información de una cita médica existente.
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] CitaMedica cita)
        {
            citaQuery.ActualizarCita(id, cita);
        }

        // Elimina una cita médica mediante su identificador.
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            citaQuery.EliminarCita(id);
        }
    }
}