using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Core.Models;
using Application.Core.Ports;

namespace Application.Ports.Services
{
    public class PropostaService : IPropostaService
    {
        private readonly IPropostaRepository _repository;
        private readonly IIAService _iaService;

        public PropostaService(IPropostaRepository repository, IIAService iaService)
        {
            _repository = repository;
            _iaService = iaService;
        }

        public async Task<Proposta> CriarPropostaAsync(Proposta proposta)
        {
            proposta.CriadoEm = DateTime.UtcNow;
            proposta.Status = StatusProposta.Rascunho;
            return await _repository.AdicionarAsync(proposta);
        }

        public async Task<Proposta?> ObterPorIdAsync(Guid id)
        {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task<IEnumerable<Proposta>> ListarAsync(int pagina = 1, int tamanho = 20)
        {
            return await _repository.ListarAsync(pagina, tamanho);
        }

        public async Task AtualizarStatusAsync(Guid id, StatusProposta novoStatus)
        {
            await _repository.AtualizarStatusAsync(id, novoStatus);
        }

        public async Task<AnaliseResultado> AnalisarComIAAsync(Guid propostaId)
        {
            var proposta = await _repository.BuscarPorIdAsync(propostaId);
            if (proposta == null) throw new ArgumentException("Proposta não encontrada", nameof(propostaId));

            // delega análise para o serviço de IA
            var resultado = await _iaService.AnalisarPropostaAsync(proposta.Texto);
            return resultado;
        }
    }
}
