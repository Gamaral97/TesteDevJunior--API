using Microsoft.EntityFrameworkCore;
using MinhaApiComSQLite.Data;
using MinhaApiComSQLite.DTOs;
using MinhaApiComSQLite.Models;

namespace MinhaApiComSQLite.Services.Categorias
{
    public class CategoriaService : ICategoriaService
    {
        private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel<List<CategoriaDTO>>> ListarCategorias()
        {
            var resposta = new ResponseModel<List<CategoriaDTO>>();

            try
            {
                var categorias = await _context.Categorias.ToListAsync();

                resposta.Dados = categorias.Select(c => new CategoriaDTO
                {
                    Id = c.Id,
                    Nome = c.Nome
                }).ToList();

                resposta.Status = true;
                resposta.Mensagem = "Categorias recuperadas";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<CategoriaDTO>> BuscarCategoriaPorId(int idCategoria)
        {
            var resposta = new ResponseModel<CategoriaDTO>();

            try
            {
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Id == idCategoria);

                if (categoria == null)
                {
                    resposta.Mensagem = "Categoria não encontrada";
                    resposta.Status = false;
                    return resposta;
                }

                resposta.Dados = new CategoriaDTO
                {
                    Id = categoria.Id,
                    Nome = categoria.Nome
                };

                resposta.Status = true;
                resposta.Mensagem = "Categoria encontrada";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<CategoriaDTO>> CriarCategoria(CategoriaDTO categoria)
        {
            var resposta = new ResponseModel<CategoriaDTO>();

            try
            {
                if (string.IsNullOrWhiteSpace(categoria.Nome))
                {
                    resposta.Mensagem = "O nome da categoria é obrigatório";
                    resposta.Status = false;
                    return resposta;
                }

                var Categoria = new Categoria
                {
                    Nome = char.ToUpper(categoria.Nome[0]) +
                           categoria.Nome.Substring(1).ToLower()
                };

                await _context.Categorias.AddAsync(Categoria);
                await _context.SaveChangesAsync();

                resposta.Dados = new CategoriaDTO
                {
                    Id = Categoria.Id,
                    Nome = Categoria.Nome
                };

                resposta.Status = true;
                resposta.Mensagem = "Categoria criada com sucesso";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<CategoriaDTO>> EditarCategoria(int idCategoria, CategoriaDTO categoria)
        {
            var resposta = new ResponseModel<CategoriaDTO>();

            try
            {
                var categoriaBanco = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Id == idCategoria);

                if (categoriaBanco == null)
                {
                    resposta.Mensagem = "Categoria não encontrada";
                    resposta.Status = false;
                    return resposta;
                }

                categoriaBanco.Nome =
                    char.ToUpper(categoria.Nome[0]) +
                    categoria.Nome.Substring(1).ToLower();

                _context.Categorias.Update(categoriaBanco);
                await _context.SaveChangesAsync();

                resposta.Dados = new CategoriaDTO
                {
                    Id = categoriaBanco.Id,
                    Nome = categoriaBanco.Nome
                };

                resposta.Status = true;
                resposta.Mensagem = "Categoria editada com sucesso";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<bool>> ExcluirCategoria(int idCategoria)
        {
            var resposta = new ResponseModel<bool>();

            try
            {
                var categoriaBanco = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Id == idCategoria);

                if (categoriaBanco == null)
                {
                    resposta.Mensagem = "Categoria não encontrada";
                    resposta.Status = false;
                    return resposta;
                }

                _context.Categorias.Remove(categoriaBanco);
                await _context.SaveChangesAsync();

                resposta.Dados = true;
                resposta.Status = true;
                resposta.Mensagem = "Categoria removida com sucesso";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }
    }
}