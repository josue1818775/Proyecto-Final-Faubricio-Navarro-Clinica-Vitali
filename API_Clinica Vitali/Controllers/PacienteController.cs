using API_Clinica_Vitali.Autenticación;
using API_Clinica_Vitali.Data;
using API_Clinica_Vitali.Modelo;
using Microsoft.AspNetCore.Mvc;

namespace API_Clinica_Vitali.Controllers
{
    // Controlador encargado de gestionar las operaciones CRUD de pacientes.
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {
        PacienteQuery pacQuery;

        // Constructor del controlador.
        public PacienteController()
        {
            pacQuery = new PacienteQuery();
        }

        // Obtiene la lista completa de pacientes.
        [HttpGet]
        public List<Paciente> Get()
        {
            List<Paciente> pacientes = pacQuery.GetPacientes();
            return pacientes;
        }

        // Busca un paciente por número de cédula.
        [HttpGet("{id}")]
        public Paciente Get(string id)
        {
            Paciente paciente = pacQuery.BuscarPaciente(id);
            return paciente;
        }

        // Agrega un nuevo paciente.
        [HttpPost]
        public void Post([FromBody] Paciente paciente)
        {
            pacQuery.AgregarPaciente(paciente);
        }

        // Actualiza la información de un paciente existente.
        [HttpPut("{id}")]
        public void Put(string id, [FromBody] Paciente paciente)
        {
            pacQuery.ActualizarPaciente(id, paciente);
        }

        // Inactiva un paciente mediante su cédula.
        [HttpDelete("{id}")]
        public void Delete(string id)
        {
            pacQuery.InactivarPaciente(id);
        }
    }
}