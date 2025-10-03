using Microsoft.AspNetCore.Mvc;
using ProdutosKS.Services;
using ProdutosKS.DTOs;

namespace ProdutosKS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProdutoDto>>> GetAll()
        {
            var produtos = await _produtoService.GetAll();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoDto>> GetProduct(int id)
        {
            var produto = await _produtoService.GetById(id);
            if (produto == null)
            {
                return NotFound($"Produto com ID {id} não encontrado.");
            }
            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult<ProdutoDto>> CreateProduct(CriaProdutoDto produtoDto)
        {
            try
            {
                var produto = await _produtoService.Create(produtoDto);
                return CreatedAtAction(nameof(GetProduct), new { id = produto.Id }, produto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao criar produto: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProdutoDto>> UpdateProduct(int id, AtualizaProdutoDto produtoDto)
        {
            try
            {
                var produto = await _produtoService.Update(id, produtoDto);
                if (produto == null)
                {
                    return NotFound($"Produto com ID {id} não encontrado.");
                }
                return Ok(produto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao atualizar produto: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Deleta(int id)
        {
            var resultado = await _produtoService.Delete(id);
            if (!resultado)
            {
                return NotFound($"Produto com ID {id} não encontrado.");
            }
            return NoContent();
        }
    }
}