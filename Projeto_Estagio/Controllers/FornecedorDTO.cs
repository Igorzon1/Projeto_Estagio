using Projeto_Estagio.Models;

namespace Projeto_Estagio.Controllers
{
    internal class FornecedorDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public Segmento Segemento { get; set; }
        public string CEP { get; set; }
        public string Endereco { get; set; }
    }
}