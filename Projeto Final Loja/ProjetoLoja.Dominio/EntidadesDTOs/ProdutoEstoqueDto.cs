namespace ProjetoLoja.Dominio.EntidadesDTOs
{
    public class ProdutoEstoqueDto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }
    }
}