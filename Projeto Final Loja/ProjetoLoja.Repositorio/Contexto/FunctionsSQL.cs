using Dapper;
using Microsoft.EntityFrameworkCore;
using ProjetoLoja.Dominio.EntidadesDTOs;

namespace ProjetoLoja.Repositorio
{
    public class FunctionsSQL
    {
        private readonly ProjetoLojaContexto _context;

        public FunctionsSQL(ProjetoLojaContexto context)
        {
            _context = context;
        }

        // ================= PROCEDURES SEM RETORNO =================

        public async Task CriarPedidoAsync(int clienteId, int enderecoId, int produtoId, int quantidade)
        {
            var conexao = _context.Database.GetDbConnection();

            var parametros = new
            {
                ClienteId = clienteId,
                EnderecoId = enderecoId,
                ProdutoId = produtoId,
                Quantidade = quantidade
            };

            await conexao.ExecuteAsync(
                "SP_CriarPedido",
                parametros,
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public async Task AtualizarEstoqueAsync(int produtoId, int quantidade)
        {
            var conexao = _context.Database.GetDbConnection();

            var parametros = new
            {
                ProdutoId = produtoId,
                Quantidade = quantidade
            };

            await conexao.ExecuteAsync(
                "SP_AtualizarEstoque",
                parametros,
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public async Task ExcluirPedidoAsync(int pedidoId)
        {
            var conexao = _context.Database.GetDbConnection();

            var parametros = new { PedidoId = pedidoId };

            await conexao.ExecuteAsync(
                "SP_ExcluirPedido",
                parametros,
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        // ================= PROCEDURE COM RETORNO =================

        public async Task ListarProdutosAsync()
        {
            var conexao = _context.Database.GetDbConnection();

            var produtos = await conexao.QueryAsync<ProdutoListaDto>(
                "SP_ListarProdutos",
                commandType: System.Data.CommandType.StoredProcedure
            );

            foreach (var produto in produtos)
            {
                Console.WriteLine($"ID: {produto.ProdutoId}, Nome: {produto.Nome}, Preço: {produto.Preco}");
            }
        }

        // ================= VIEWS =================

        public async Task ListarPedidosCompletosAsync()
        {
            var conexao = _context.Database.GetDbConnection();

            var pedidos = await conexao.QueryAsync<PedidoCompletoDto>(
                "SELECT * FROM VW_PedidosCompletos"
            );

            foreach (var p in pedidos)
            {
                Console.WriteLine($"Pedido {p.PedidoId} - {p.Cliente} - {p.Produto} - Total: {p.ValorTotal}");
            }
        }

        public async Task ListarProdutosEstoqueAsync()
        {
            var conexao = _context.Database.GetDbConnection();

            var produtos = await conexao.QueryAsync<ProdutoEstoqueDto>(
                "SELECT * FROM VW_ProdutosEstoque"
            );

            foreach (var p in produtos)
            {
                Console.WriteLine($"ID: {p.ProdutoId}, Nome: {p.Nome}, Estoque: {p.Quantidade}");
            }
        }

        public async Task ListarClientesEnderecosAsync()
        {
            var conexao = _context.Database.GetDbConnection();

            var clientes = await conexao.QueryAsync<ClienteEnderecoDto>(
                "SELECT * FROM VW_ClientesEnderecos"
            );

            foreach (var c in clientes)
            {
                Console.WriteLine($"{c.Nome} - {c.Rua}, {c.Numero} - {c.Cidade}/{c.Estado}");
            }
        }

        public async Task ListarClientesAsync()
        {
            var conexao = _context.Database.GetDbConnection();

            var clientes = await conexao.QueryAsync<ListagemClienteDto>(
                "SELECT * FROM VW_ListagemClientes"
            );

            foreach (var c in clientes)
            {
                Console.WriteLine($"{c.ClientId} - {c.Nome} - {c.Email}");
            }
        }

        // ================= FUNCTIONS =================

        public async Task<decimal?> ValorTotalPedidoAsync(int pedidoId)
        {
            var conexao = _context.Database.GetDbConnection();

            var parametros = new { PedidoId = pedidoId };

            var total = await conexao.QueryFirstOrDefaultAsync<decimal?>(
                "SELECT dbo.FN_ValorTotalPedido(@PedidoId)",
                parametros
            );

            return total;
        }

        public async Task<int> VerificarEstoqueAsync(int produtoId)
        {
            var conexao = _context.Database.GetDbConnection();

            var parametros = new { ProdutoId = produtoId };

            var quantidade = await conexao.QueryFirstOrDefaultAsync<int>(
                "SELECT dbo.FN_VerificarEstoque(@ProdutoId)",
                parametros
            );

            return quantidade;
        }

        public async Task<string> FormatarNomeAsync(string nome)
        {
            var conexao = _context.Database.GetDbConnection();

            var parametros = new { Nome = nome };

            var nomeFormatado = await conexao.QueryFirstOrDefaultAsync<string>(
                "SELECT dbo.FN_ListagemUsuarios(@Nome)",
                parametros
            );

            return nomeFormatado;
        }
    }
}