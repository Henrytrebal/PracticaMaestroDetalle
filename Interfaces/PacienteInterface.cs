using Practica2MaestroDetalle.Models;
using Practica2MaestroDetalle.Models.ViewModels;

namespace Practica2MaestroDetalle.Interfaces
{
    public interface IPacienteInterface
    {
        Task<bool> GuardarPacienteCompleto(PacienteVM modelo);

        Task<IEnumerable<Paciente>> obtenerTodos();
    }
}
