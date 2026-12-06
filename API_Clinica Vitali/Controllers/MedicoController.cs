using API_Clinica_Vitali.Autenticación;
using API_Clinica_Vitali.Data;
using API_Clinica_Vitali.Modelo;
using Microsoft.AspNetCore.Mvc;

namespace API_Clinica_Vitali.Controllers
{
    // Controlador encargado de gestionar las operaciones CRUD de médicos.
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        MedicoQuery medQuery;

        // Constructor del controlador.
        public MedicoController()
        {
            medQuery = new MedicoQuery();
        }

        // Obtiene la lista completa de médicos.
        [HttpGet]
        public List<Medico> Get()
        {
            List<Medico> medicos = medQuery.GetMedicos();
            return medicos;
        }

        // Busca un médico mediante su ID.
        [HttpGet("{id}")]
        public Medico Get(int id)
        {
            Medico medico = medQuery.BuscarMedico(id);
            return medico;
        }

        // Agrega un nuevo médico.
        [HttpPost]
        public void Post([FromBody] Medico medico)
        {
            medQuery.AgregarMedico(medico);
        }

        // Actualiza la información de un médico existente.
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Medico medico)
        {
            medQuery.ActualizarMedico(id, medico);
        }

        // Inactiva un médico mediante su ID.
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            medQuery.InactivarMedico(id);
        }
    }
}