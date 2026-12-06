using API_Clinica_Vitali.Modelo;
using System.Text.Json;

namespace API_Clinica_Vitali.Data
{
    public class MedicoQuery
    {
        // Clase encargada de administrar la información de médicos.
        private List<Medico> medicos;
        private const string ArchivoMedicos = @"Archivos\Medicos.json";

        public MedicoQuery()
        {
            medicos = new List<Medico>();
            CargarDatos();
        }
        // Obtiene la lista completa de médicos.
        public List<Medico> GetMedicos()
        {
            return medicos;
        }
        // Busca un médico mediante su ID.
        public Medico BuscarMedico(int id)
        {
            return medicos.FirstOrDefault(m => m.Id == id);
        }
        // Agrega un nuevo médico.
        public void AgregarMedico(Medico medico)
        {
            medicos.Add(medico);
            GuardarMedicos();
        }
        // Actualiza únicamente los datos enviados.
        public void ActualizarMedico(int id, Medico medico)
        {
            var med = medicos.FirstOrDefault(m => m.Id == id);

            if (med != null)
            {
                if (!string.IsNullOrEmpty(medico.Nombre))
                    med.Nombre = medico.Nombre;

                if (!string.IsNullOrEmpty(medico.Especialidad))
                    med.Especialidad = medico.Especialidad;

                if (!string.IsNullOrEmpty(medico.Telefono))
                    med.Telefono = medico.Telefono;

                if (!string.IsNullOrEmpty(medico.Correo))
                    med.Correo = medico.Correo;

                if (!string.IsNullOrEmpty(medico.HorarioConsulta))
                    med.HorarioConsulta = medico.HorarioConsulta;

                GuardarMedicos();
            }
        }
        // Inactiva un médico cambiando el estado a 0.
        public void InactivarMedico(int id)
        {
            var med = medicos.FirstOrDefault(m => m.Id == id);

            if (med != null)
            {
                med.Estado = 0;
                GuardarMedicos();
            }
        }
        // Guarda la información de médicos en el archivo JSON.
        private void GuardarMedicos()
        {
            string json = JsonSerializer.Serialize(
                medicos,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(ArchivoMedicos, json);
        }
        // Carga los médicos almacenados en el archivo JSON.
        private void CargarDatos()
        {
            if (File.Exists(ArchivoMedicos))
            {
                string json = File.ReadAllText(ArchivoMedicos);

                medicos = JsonSerializer.Deserialize<List<Medico>>(json);

                if (medicos == null)
                    medicos = new List<Medico>();
            }
        }
    }
}
