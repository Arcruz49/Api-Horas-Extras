using ApontamentoHorasAPI.Data;
using ApontamentoHorasAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ApontamentoHorasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrincipalController : ControllerBase
    {
        private readonly AppDbContext db;

        public PrincipalController(AppDbContext _db)
        {
            db = _db;
        }

        [HttpGet("GetAllApontamentos")]
        public IActionResult GetAllApontamentos()
        {
            try
            {
                var dados = db.apontamentos.ToList();
                return Ok(new { success = true, data = dados });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



        [HttpPost("CreateApontamento")]
        public IActionResult CreateApontamento(string numeroTarefa = "", decimal qtdHoras = 0, DateTime? data = null)
        {
            try
            {

                if (numeroTarefa == "") return BadRequest(new { success = false, message = "Numero tarefa inválido" });
                if (qtdHoras == 0) return BadRequest(new { success = false, message = "Quantidade horas inválido" });
                if (data == null) return BadRequest(new { success = false, message = "Data inválida" });

                Apontamento apontamento = new Apontamento
                {
                    NumeroTarefa = numeroTarefa,
                    QtdHoras = qtdHoras,
                    Data = data.Value
                };

                db.apontamentos.Add(apontamento);
                db.SaveChanges();
                return Ok(new { success = true, message = "Apontamento registrado!" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }

        }
    }
}
