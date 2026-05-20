using MinhaApiComSQLite.Data;
using MinhaApiComSQLite.Models;
using MinhaApiComSQLite.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MinhaApiComSQLite.Services.Produtos
{
    public class ProdutoService : IProdutoService
    {
        private readonly AppDbContext _context;

        public ProdutoService(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<ResponseModel<List<ProdutoDTO>>> ListarProdutos(int numeroPaginas, int tamanhoPaginas)
        {
            var resposta = new ResponseModel<List<ProdutoDTO>>();

            try
            {
                var produtos = await _context.Produtos
                    .Include(p => p.Categoria)
                    .ToListAsync();

                produtos = produtos
                    .OrderBy(p => p.Preco)
                    .Skip((numeroPaginas - 1) * tamanhoPaginas)
                    .Take(tamanhoPaginas)
                    .ToList();

                var produtosDTO = produtos.Select(p => new ProdutoDTO
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Descricao = p.Descricao,
                    Preco = p.Preco,
                    CategoriaId = p.CategoriaId,
                    Categoria = new CategoriaDTO
                    {
                        Id = p.Categoria.Id,
                        Nome = p.Categoria.Nome
                    }
                }).ToList();

                resposta.Dados = produtosDTO;
                resposta.Status = true;

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;

                return resposta;
            }
        }
        

        public async Task<ResponseModel<ProdutoDTO>> BuscarProdutoPorId(int idProduto)
        {
            var resposta = new ResponseModel<ProdutoDTO>();

            try
            {
                var produto = await _context.Produtos
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.Id == idProduto);

                if (produto == null)
                {
                    resposta.Mensagem = "Produto não encontrado";
                    resposta.Status = false;
                    return resposta;
                }

                resposta.Dados = new ProdutoDTO
                {
                    Id = produto.Id,
                    Nome = produto.Nome,
                    Descricao = produto.Descricao,
                    Preco = produto.Preco,
                    CategoriaId = produto.CategoriaId,
                    Categoria = new CategoriaDTO
                    {
                        Id = produto.Categoria.Id,
                        Nome = produto.Categoria.Nome
                    }
                };

                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<ProdutoDTO>> CriarProduto(ProdutoDTO produto)
        {
            var resposta = new ResponseModel<ProdutoDTO>();

            try
            {
                if (produto.Preco <= 0)
                {
                    resposta.Mensagem = "Preço deve ser maior que zero";
                    resposta.Status = false;
                    return resposta;
                }

                if (string.IsNullOrWhiteSpace(produto.Nome))
                {
                    resposta.Mensagem = "Nome inválido";
                    resposta.Status = false;
                    return resposta;
                }

                produto.Nome = char.ToUpper(produto.Nome[0]) + produto.Nome[1..];

                //Lógica de desconto
                var desconto = CalculoDeDesconto(produto.Quantidade);
                var precoFinal = produto.Preco - (produto.Preco * desconto);

                var produtoEntity = new Produto
                {
                    Nome = produto.Nome,
                    Descricao = produto.Descricao,
                    Preco = precoFinal,
                    CategoriaId = produto.CategoriaId
                };

                await _context.Produtos.AddAsync(produtoEntity);
                await _context.SaveChangesAsync();

                resposta.Dados = new ProdutoDTO
                {
                    Id = produtoEntity.Id,
                    Nome = produtoEntity.Nome,
                    Descricao = produtoEntity.Descricao,
                    Preco = produtoEntity.Preco,
                    CategoriaId = produtoEntity.CategoriaId
                };

                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<ProdutoDTO>> EditarProduto(int idProduto, ProdutoDTO produto)
        {
            var resposta = new ResponseModel<ProdutoDTO>();

            try
            {
                var produtoBanco = await _context.Produtos
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.Id == idProduto);

                if (produtoBanco == null)
                {
                    resposta.Mensagem = "Produto não encontrado";
                    resposta.Status = false;
                    return resposta;
                }

                if (produto.Preco <= 0)
                {
                    resposta.Mensagem = "Preço deve ser maior que zero";
                    resposta.Status = false;
                    return resposta;
                }

                if (string.IsNullOrWhiteSpace(produto.Nome))
                {
                    resposta.Mensagem = "Nome inválido";
                    resposta.Status = false;
                    return resposta;
                }

                produtoBanco.Nome = char.ToUpper(produto.Nome[0]) + produto.Nome[1..];
                produtoBanco.Descricao = produto.Descricao;
                produtoBanco.Preco = produto.Preco;
                produtoBanco.CategoriaId = produto.CategoriaId;

                //Logica de desconto
                var desconto = CalculoDeDesconto(produto.Quantidade);
                var precoFinal = produto.Preco - (produto.Preco * desconto);

                produtoBanco.Preco = precoFinal;


                _context.Produtos.Update(produtoBanco);
                await _context.SaveChangesAsync();

                resposta.Dados = new ProdutoDTO
                {
                    Id = produtoBanco.Id,
                    Nome = produtoBanco.Nome,
                    Descricao = produtoBanco.Descricao,
                    Preco = produtoBanco.Preco,
                    CategoriaId = produtoBanco.CategoriaId,
                    Categoria = new CategoriaDTO
                    {
                        Id = produtoBanco.Categoria?.Id ?? 0,
                        Nome = produtoBanco.Categoria?.Nome ?? ""
                    }
                };

                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<bool>> ExcluirProduto(int idProduto)
        {
            var resposta = new ResponseModel<bool>();

            try
            {
                var produtoBanco = await _context.Produtos
                    .FirstOrDefaultAsync(p => p.Id == idProduto);

                if (produtoBanco == null)
                {
                    resposta.Mensagem = "Produto não encontrado";
                    resposta.Status = false;
                    return resposta;
                }

                _context.Produtos.Remove(produtoBanco);
                await _context.SaveChangesAsync();

                resposta.Dados = true;
                resposta.Status = true;
                resposta.Mensagem = "Produto removido com sucesso";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<RelatorioProdutoDTO>> GerarRelatorio()
        {
            var resposta = new ResponseModel<RelatorioProdutoDTO>();

            try
            {
                var produtos = await _context.Produtos.ToListAsync();

                if (produtos == null || produtos.Count == 0)
                {
                    resposta.Mensagem = "Nenhum produto encontrado";
                    resposta.Status = false;
                    return resposta;
                }

                var relatorio = new RelatorioProdutoDTO
                {
                    TotalProdutos = produtos.Count,
                    MediaPreco = produtos.Average(p => p.Preco),
                    ValorTotalEstoque = produtos.Sum(p => p.Preco)
                };

                resposta.Dados = relatorio;
                resposta.Status = true;
                resposta.Mensagem = "Relatório gerado com sucesso";

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        private decimal CalculoDeDesconto(int quantidade)
        {
            if (quantidade > 20)
                return 0.15m;

            if (quantidade > 10)
                return 0.10m;

            if (quantidade > 5)
                return 0.05m;

            return 0m;
        }
    }
}