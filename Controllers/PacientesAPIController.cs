using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2MaestroDetalle.Interfaces;
using Practica2MaestroDetalle.Models;
using Practica2MaestroDetalle.Models.ViewModels;
using Practica2MaestroDetalle.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Practica2MaestroDetalle.Controllers
{
    [Route("api/Pacientes")]
    [ApiController]
    public class PacientesAPIController : ControllerBase
    {
        private readonly IPacienteInterface _pacienteservice;

        public PacientesAPIController(IPacienteInterface PacienteService)
        {
           _pacienteservice = PacienteService;
        }


        [HttpPost("Guardardatos")]
        public async Task<ActionResult> Guardardatos([FromBody] PacienteVM modelo)
        {
            if (modelo == null) return BadRequest("Datos invalidos"); {

                bool resultado =await _pacienteservice.GuardarPacienteCompleto(modelo);
                return Ok(resultado);
            }
        }
    }
}