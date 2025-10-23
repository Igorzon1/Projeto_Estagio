using System.ComponentModel.DataAnnotations;

namespace Projeto_Estagio.DTOs
{
    public class FornecedorUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é Obrigatório")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CNPJ é Obrigatório")]
        [RegularExpression(@"\d{14}", ErrorMessage = "O CNPJ deve conter 14 dígitos numéricos")]
        public string Cnpj { get; set; } = string.Empty;

        [Required(ErrorMessage = "O segmento é Obrigatório")]
        public string Segemento { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CEP é obrigatório")]
        [RegularExpression(@"\d{8}", ErrorMessage = "O CEP deve conter 8 dígitos numéricos")]
        public string CEP { get; set; } = string.Empty;

        [Required(ErrorMessage = "O endereço é Obrigatório")]
        [MaxLength(255, ErrorMessage = "O endereço deve ter no máximo 255 caracteres")]
        public string Endereco { get; set; } = string.Empty;

        public bool Excluido { get; set; } = false;
        public string? ImagemFileName { get; set; } // para mostrar a imagem atual no form de edição
    }
}
