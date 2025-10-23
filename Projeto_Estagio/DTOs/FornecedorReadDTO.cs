namespace Projeto_Estagio.DTOs
{
    public class FornecedorReadDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public string Segemento { get; set; } = string.Empty; // ou Segmento
        public string CEP { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string? ImagemFileName { get; set; }
    }
}