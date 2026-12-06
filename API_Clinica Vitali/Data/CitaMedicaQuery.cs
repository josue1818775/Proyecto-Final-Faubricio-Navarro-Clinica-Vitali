using API_Clinica_Vitali.Modelo;
using System.Text.Json;

namespace API_Clinica_Vitali.Data
{
    // Clase encargada de administrar las citas médicas.
    public class CitaMedicaQuery
    {
        private List<CitaMedica> citas;
        private const string ArchivoCitas = @"Archivos\Citas.json";

        public CitaMedicaQuery()
        {
            citas = new List<CitaMedica>();
            CargarDatos();
        }
        // Obtiene todas las citas registradas.
        public List<CitaMedica> GetCitas()
        {
            return citas;
        }
        // Busca una cita utilizando su identificador.
        public CitaMedica BuscarCita(int id)
        {
            return citas.FirstOrDefault(c => c.Id == id);
        }
        // Agrega una nueva cita.
        public void AgregarCita(CitaMedica cita)
        {
            citas.Add(cita);
            GuardarCitas();
        }
        // Actualiza únicamente los datos enviados de la cita.
        public void ActualizarCita(int id, CitaMedica cita)
        {
            var cit = citas.FirstOrDefault(c => c.Id == id);

            if (cit != null)
            {
                if (cita.Fecha != DateTime.MinValue)
                {
                    cit.Fecha = cita.Fecha;
                }

                if (!string.IsNullOrEmpty(cita.Hora))
                {
                    cit.Hora = cita.Hora;
                }

                if (!string.IsNullOrEmpty(cita.Estado))
                {
                    cit.Estado = cita.Estado;
                }

                if (!string.IsNullOrEmpty(cita.Especialidad))
                {
                    cit.Especialidad = cita.Especialidad;
                }

                GuardarCitas();
            }
        }
        // Elimina una cita médica.
        public void EliminarCita(int id)
        {
            var cit = citas.FirstOrDefault(c => c.Id == id);

            if (cit != null)
            {
                citas.Remove(cit);
                GuardarCitas();
            }
        }
        // Guarda las citas en el archivo JSON.
        private void GuardarCitas()
        {
            string json = JsonSerializer.Serialize(
                citas,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(ArchivoCitas, json);
        }
        // Carga las citas almacenadas en el archivo JSON.
        private void CargarDatos()
        {
            if (File.Exists(ArchivoCitas))
            {
                string json = File.ReadAllText(ArchivoCitas);

                citas = JsonSerializer.Deserialize<List<CitaMedica>>(json);

                if (citas == null)
                {
                    citas = new List<CitaMedica>();
                }
            }
        }
    }
}