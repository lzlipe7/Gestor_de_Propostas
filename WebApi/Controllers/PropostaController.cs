using Microsoft.AspNetCore.Mvc;
using Application.Ports.Services;
using Application.Core.Models;
using System;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropostaController : ControllerBase
    {
        private readonly IPropostaService _service;

        public PropostaController(IPropostaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] Proposta proposta)
        {
            var created = await _service.CriarPropostaAsync(proposta);
            return CreatedAtAction(nameof(Obter), new { id = created.Id }, created);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Obter(Guid id)
        {
            var p = await _service.ObterPorIdAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanho = 20)
        {
            var list = await _service.ListarAsync(pagina, tamanho);
            return Ok(list);
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] StatusProposta novoStatus)
        {
            await _service.AtualizarStatusAsync(id, novoStatus);
            return NoContent();
        }

        [HttpPost("{id:guid}/analisar")]
        public async Task<IActionResult> Analisar(Guid id)
        {
            var resultado = await _service.AnalisarComIAAsync(id);
            return Ok(resultado);
        }
    }
}
