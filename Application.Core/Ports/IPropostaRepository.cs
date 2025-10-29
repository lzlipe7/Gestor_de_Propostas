using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Core.Models;

namespace Application.Core.Ports
{
    public interface IPropostaRepository
    {
        Task<Proposta> AdicionarAsync(Proposta proposta);
        Task<Proposta?> BuscarPorIdAsync(Guid id);
        Task<IEnumerable<Proposta>> ListarAsync(int pagina = 1, int tamanho = 20);
        Task AtualizarAsync(Proposta proposta);
        Task AtualizarStatusAsync(Guid id, StatusProposta novoStatus);
    }
}
