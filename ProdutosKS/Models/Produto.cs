using System.ComponentModel.DataAnnotations;

namespace ProdutosKS.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }

        // Nome do Produto
        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        // Descrição do Produto
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string Descricao { get; set; } = string.Empty;

        // Preço Custo
        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
        public decimal PrecoCusto { get; set; }

        // Preço Sugerido
        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
        public decimal PrecoSugerido { get; set; }
        
        // Preço Venda
        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
        public decimal PrecoVenda { get; set; }

        // Quantidade em Estoque
        [Required(ErrorMessage = "A quantidade é obrigatória")]
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa")]
        public int Quantidade { get; set; }

        // Categoria do Produto
        [StringLength(50)]
        public string Categoria { get; set; } = string.Empty;

        // Fornecedor do Produto
        [StringLength(50)]
        public string Fornecedor { get; set; } = string.Empty;

        // Data de Criação e Alteração
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
    }
}
