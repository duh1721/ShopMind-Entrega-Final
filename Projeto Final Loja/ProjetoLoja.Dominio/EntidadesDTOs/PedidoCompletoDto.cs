namespace ProjetoLoja.Dominio.EntidadesDTOs
{
    public class PedidoCompletoDto
    {
        public int PedidoId { get; set; }
        public string Cliente { get; set; }
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public DateTime Data { get; set; }
    }
}