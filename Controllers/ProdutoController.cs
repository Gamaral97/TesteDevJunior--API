using Microsoft.AspNetCore.Mvc;
using MinhaApiComSQLite.DTOs;
using MinhaApiComSQLite.Models;
using MinhaApiComSQLite.Services.Produtos;

namespace MinhaApiComSQLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseModel<List<ProdutoDTO>>>> ListarProdutos(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var resposta = await _produtoService.ListarProdutos(pageNumber, pageSize);
            return Ok(resposta);
        }

        [HttpGet("{idProduto}")]
        public async Task<ActionResult<ResponseModel<ProdutoDTO>>> BuscarProdutoPorId(int idProduto)
        {
            var resposta = await _produtoService.BuscarProdutoPorId(idProduto);

            if (!resposta.Status)
                return NotFound(resposta);

            return Ok(resposta);
        }

        [HttpPost]
        public async Task<ActionResult<ResponseModel<ProdutoDTO>>> CriarProduto(
            [FromBody] ProdutoDTO produto)
        {
            var resposta = await _produtoService.CriarProduto(produto);

            if (!resposta.Status)
                return BadRequest(resposta);

            return Ok(resposta);
        }

        [HttpPut("{idProduto}")]
        public async Task<ActionResult<ResponseModel<ProdutoDTO>>> EditarProduto(
            int idProduto,
            [FromBody] ProdutoDTO produto)
        {
            var resposta = await _produtoService.EditarProduto(idProduto, produto);

            if (!resposta.Status)
                return BadRequest(resposta);

            return Ok(resposta);
        }

        [HttpDelete("{idProduto}")]
        public async Task<ActionResult<ResponseModel<bool>>> ExcluirProduto(int idProduto)
        {
            var resposta = await _produtoService.ExcluirProduto(idProduto);

            if (!resposta.Status)
                return NotFound(resposta);

            return Ok(resposta);
        }

        [HttpGet("relatorio")]
        public async Task<ActionResult<ResponseModel<RelatorioProdutoDTO>>> GerarRelatorio()
        {
            var resposta = await _produtoService.GerarRelatorio();

            if (!resposta.Status)
                return BadRequest(resposta);

            return Ok(resposta);
        }
    }
}