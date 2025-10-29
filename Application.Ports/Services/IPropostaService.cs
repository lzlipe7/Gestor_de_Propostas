using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Core.Models;
using Application.Core.Ports;

namespace Application.Ports.Services
{
    public interface IPropostaService
    {
        Task<Proposta> CriarPropostaAsync(Proposta proposta);
        Task<Proposta?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Proposta>> ListarAsync(int pagina = 1, int tamanho = 20);
        Task AtualizarStatusAsync(Guid id, StatusProposta novoStatus);
        Task<AnaliseResultado> AnalisarComIAAsync(Guid propostaId);
    }
}
