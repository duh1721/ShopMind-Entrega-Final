namespace ProjetoLoja.Dominio.EntidadesDTOs
{
    public class ProdutoListaDto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
    }

}
