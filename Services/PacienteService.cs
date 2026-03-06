using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Practica2MaestroDetalle.Interfaces;
using Practica2MaestroDetalle.Models;
using Practica2MaestroDetalle.Models.ViewModels;

namespace Practica2MaestroDetalle.Services
{
    public class PacienteService : IPacienteInterface
    {
        private readonly GestorPacienteContext _context;

        public PacienteService(GestorPacienteContext context)
        {
            _context = context;
        }


        public async Task<bool> GuardarPacienteCompleto(PacienteVM modelo)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var nuevopaciente = new Paciente
                    {
                        Nombre = modelo.Nombre,
                        CodConsulta = modelo.CodConsulta,
                        FechaNacimiento = modelo.FechaNacimiento,
                        IdPais = modelo.IdPais,
                        IdGenero = modelo.IdGenero,
                        DetalleConsulta = modelo.DetalleConsulta

                    };
                    _context.Pacientes.Add(nuevopaciente);
                    await _context.SaveChangesAsync();

                    if (modelo.Estudios != null && modelo.Estudios.Any())
                    {
                        foreach (var item in modelo.Estudios)
                        {
                            _context.EstudioMedicos.Add(new Models.EstudioMedico
                            {
                                IdPaciente = nuevopaciente.IdPaciente,
                                EstudioRealizados = item.EstudioRealizados,
                                Fecha = item.Fecha,
                                IdResultado = item.IdResultado
                            });
                        }
                        await _context.SaveChangesAsync();
                    }
                    await transaction.CommitAsync();
                    return true;
                }
                catch (Exception ex) 
                { await transaction.RollbackAsync();
                    return false;
                }
            }
        }

     
        public async Task<IEnumerable<Paciente>> obtenerTodos()
        {
            return await _context.Pacientes.ToListAsync();
        }

       
    }
}

