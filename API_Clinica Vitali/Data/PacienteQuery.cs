using API_Clinica_Vitali.Modelo;
using System.Text.Json;

namespace API_Clinica_Vitali.Data
{
    public class PacienteQuery
    {
        // Clase encargada de administrar los pacientes mediante archivos JSON.
        private List<Paciente> pacientes;
        private const string ArchivoPacientes = @"Archivos\Pacientes.json";

        public PacienteQuery()
        {
            pacientes = new List<Paciente>();
            CargarDatos();
        }
        // Obtiene todos los pacientes registrados.
        public List<Paciente> GetPacientes()
        {
            return pacientes;
        }
        // Busca un paciente utilizando el número de cédula.
        public Paciente BuscarPaciente(string cedula)
        {
            return pacientes.FirstOrDefault(p => p.Cedula == cedula);
        }
        // Agrega un nuevo paciente al sistema.
        public void AgregarPaciente(Paciente paciente)
        {
            pacientes.Add(paciente);
            GuardarPacientes();
        }
        // Actualiza únicamente los campos enviados del paciente.
        public void ActualizarPaciente(string cedula, Paciente paciente)
        {
            var pac = pacientes.FirstOrDefault(p => p.Cedula == cedula);

            if (pac != null)
            {
                if (!string.IsNullOrEmpty(paciente.Nombre))
                    pac.Nombre = paciente.Nombre;

                if (!string.IsNullOrEmpty(paciente.Direccion))
                    pac.Direccion = paciente.Direccion;

                if (!string.IsNullOrEmpty(paciente.Telefono))
                    pac.Telefono = paciente.Telefono;

                if (!string.IsNullOrEmpty(paciente.Correo))
                    pac.Correo = paciente.Correo;

                if (!string.IsNullOrEmpty(paciente.EstadoClinico))
                    pac.EstadoClinico = paciente.EstadoClinico;

                GuardarPacientes();
            }
        }
        // Inactiva un paciente cambiando su estado clínico.
        public void InactivarPaciente(string cedula)
        {
            var pac = pacientes.FirstOrDefault(p => p.Cedula == cedula);

            if (pac != null)
            {
                pac.EstadoClinico = "Inactivo";
                GuardarPacientes();
            }
        }
        // Guarda la información de pacientes en el archivo JSON.
        private void GuardarPacientes()
        {
            string json = JsonSerializer.Serialize(
                pacientes,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(ArchivoPacientes, json);
        }
        // Carga los pacientes almacenados en el archivo JSON.
        private void CargarDatos()
        {
            if (File.Exists(ArchivoPacientes))
            {
                string json = File.ReadAllText(ArchivoPacientes);

                pacientes = JsonSerializer.Deserialize<List<Paciente>>(json);

                if (pacientes == null)
                    pacientes = new List<Paciente>();
            }
        }
    }
}
