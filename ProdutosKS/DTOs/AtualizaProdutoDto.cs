namespace ProdutosKS.DTOs
{
    public class AtualizaProdutoDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal PrecoCusto { get; set; }
        public decimal PrecoSugerido { get; set; }
        public decimal PrecoVenda { get; set; }
        public int Quantidade { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;

    }
}
