using System.Threading.Tasks;

namespace Application.Core.Ports
{
    public class AnaliseResultado
    {
        public string[] Sugestoes { get; set; } = new string[0];
        public string[] Riscos { get; set; } = new string[0];
        public string RawResponse { get; set; } = string.Empty;
    }

    public interface IIAService
    {
        Task<AnaliseResultado> AnalisarPropostaAsync(string textoProposta);
    }
}
