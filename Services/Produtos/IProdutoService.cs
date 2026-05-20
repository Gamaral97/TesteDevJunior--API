using MinhaApiComSQLite.Models;
using MinhaApiComSQLite.DTOs;

namespace MinhaApiComSQLite.Services.Produtos
{
    public interface IProdutoService
    {
        Task<ResponseModel<List<ProdutoDTO>>> ListarProdutos(int numeroPaginas, int tamanhoPaginas);
        Task<ResponseModel<ProdutoDTO>> BuscarProdutoPorId(int idProduto);
        Task<ResponseModel<ProdutoDTO>> CriarProduto(ProdutoDTO produto);
        Task<ResponseModel<ProdutoDTO>> EditarProduto(int idProduto, ProdutoDTO produto);
        Task<ResponseModel<bool>> ExcluirProduto(int idProduto);
        Task<ResponseModel<RelatorioProdutoDTO>> GerarRelatorio();
    }
}
