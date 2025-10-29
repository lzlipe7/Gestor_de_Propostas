using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Application.Core.Models;
using Application.Core.Ports;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class PropostaRepository : IPropostaRepository
    {
        private readonly AppDbContext _db;

        public PropostaRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Proposta> AdicionarAsync(Proposta proposta)
        {
            _db.Propostas.Add(proposta);
            await _db.SaveChangesAsync();
            return proposta;
        }

        public async Task<Proposta?> BuscarPorIdAsync(Guid id)
        {
            return await _db.Propostas.Include(p => p.Cliente).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Proposta>> ListarAsync(int pagina = 1, int tamanho = 20)
        {
            return await _db.Propostas
                .Include(p => p.Cliente)
                .OrderByDescending(p => p.CriadoEm)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToListAsync();
        }

        public async Task AtualizarAsync(Proposta proposta)
        {
            _db.Propostas.Update(proposta);
            await _db.SaveChangesAsync();
        }

        public async Task AtualizarStatusAsync(Guid id, Application.Core.Models.StatusProposta novoStatus)
        {
            var p = await _db.Propostas.FindAsync(id);
            if (p == null) throw new ArgumentException("Proposta não encontrada", nameof(id));
            p.Status = novoStatus;
            await _db.SaveChangesAsync();
        }
    }
}
