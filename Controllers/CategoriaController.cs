using Microsoft.AspNetCore.Mvc;
using MinhaApiComSQLite.DTOs;
using MinhaApiComSQLite.Models;
using MinhaApiComSQLite.Services.Categorias;

namespace MinhaApiComSQLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpPost]
        public async Task<ActionResult<ResponseModel<CategoriaDTO>>> CriarCategoria(
            [FromBody] CategoriaDTO categoria)
        {
            var resposta = await _categoriaService.CriarCategoria(categoria);

            if (!resposta.Status)
                return BadRequest(resposta);

            return Ok(resposta);
        }

        [HttpGet]
        public async Task<ActionResult<ResponseModel<List<CategoriaDTO>>>> ListarCategorias()
        {
            var resposta = await _categoriaService.ListarCategorias();
            return Ok(resposta);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseModel<CategoriaDTO>>> BuscarCategoriaPorId(int id)
        {
            var resposta = await _categoriaService.BuscarCategoriaPorId(id);

            if (!resposta.Status)
                return NotFound(resposta);

            return Ok(resposta);
        }

        [HttpPut("{idCategoria}")]
        public async Task<ActionResult<ResponseModel<CategoriaDTO>>> EditarCategoria(
            int idCategoria,
            [FromBody] CategoriaDTO categoria)
        {
            var resposta = await _categoriaService.EditarCategoria(idCategoria, categoria);

            if (!resposta.Status)
                return BadRequest(resposta);

            return Ok(resposta);
        }

        [HttpDelete("{idCategoria}")]
        public async Task<ActionResult<ResponseModel<bool>>> ExcluirCategoria(int idCategoria)
        {
            var resposta = await _categoriaService.ExcluirCategoria(idCategoria);

            if (!resposta.Status)
                return NotFound(resposta);

            return Ok(resposta);
        }
    }
}