using System;

namespace Application.Core.Models
{
    public enum StatusProposta
    {
        Rascunho,
        Enviada,
        EmAnalise,
        Aprovada,
        Rejeitada
    }

    public class Proposta
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public StatusProposta Status { get; set; } = StatusProposta.Rascunho;

        // relacionamento simples
        public Guid ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
    }
}
