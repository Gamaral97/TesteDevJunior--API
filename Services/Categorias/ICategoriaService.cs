using MinhaApiComSQLite.DTOs;
using MinhaApiComSQLite.Models;

namespace MinhaApiComSQLite.Services.Categorias
{
    public interface ICategoriaService
    {
        Task<ResponseModel<List<CategoriaDTO>>> ListarCategorias();

        Task<ResponseModel<CategoriaDTO>> BuscarCategoriaPorId(int idCategoria);

        Task<ResponseModel<CategoriaDTO>> CriarCategoria(CategoriaDTO categoria);

        Task<ResponseModel<CategoriaDTO>> EditarCategoria(int idCategoria, CategoriaDTO categoria);

        Task<ResponseModel<bool>> ExcluirCategoria(int idCategoria);
    }
}
