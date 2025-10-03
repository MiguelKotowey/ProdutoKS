using Microsoft.EntityFrameworkCore;
using ProdutosKS.Data;
using ProdutosKS.DTOs;
using ProdutosKS.Models;

namespace ProdutosKS.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly AppDbContext _context;

        public ProdutoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProdutoDto>> GetAll()
        {
            return await _context.Produtos.Select(p => new ProdutoDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Categoria = p.Categoria,
                Descricao = p.Descricao,
                PrecoCusto = p.PrecoCusto,
                PrecoVenda = p.PrecoVenda,
                Fornecedor = p.Fornecedor,
                Quantidade = p.Quantidade,
                DataCriacao = p.DataCriacao,
                PrecoSugerido = p.PrecoSugerido
            }).ToListAsync();
        }

        public async Task<ProdutoDto?> GetById(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return null;

            return new ProdutoDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Categoria = produto.Categoria,
                Descricao = produto.Descricao,
                PrecoCusto = produto.PrecoCusto,
                PrecoVenda = produto.PrecoVenda,
                Fornecedor = produto.Fornecedor,
                Quantidade = produto.Quantidade,
                DataCriacao = produto.DataCriacao,
                PrecoSugerido = produto.PrecoSugerido
            };
        }

        public async Task<ProdutoDto> Create(CriaProdutoDto produtoDto)
        {
            var produto = new Produto
            {
                Nome = produtoDto.Nome,
                Categoria = produtoDto.Categoria,
                Descricao = produtoDto.Descricao,
                PrecoCusto = produtoDto.PrecoCusto,
                PrecoVenda = produtoDto.PrecoVenda,
                Fornecedor = produtoDto.Fornecedor,
                Quantidade = produtoDto.Quantidade,
                DataCriacao = produtoDto.DataCriacao,
                PrecoSugerido = produtoDto.PrecoSugerido
            };

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return new ProdutoDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Categoria = produto.Categoria,
                Descricao = produto.Descricao,
                PrecoCusto = produto.PrecoCusto,
                PrecoVenda = produto.PrecoVenda,
                Fornecedor = produto.Fornecedor,
                Quantidade = produto.Quantidade,
                DataCriacao = produto.DataCriacao,
                PrecoSugerido = produto.PrecoSugerido
            };
        }

        public async Task<ProdutoDto?> Update(int id, AtualizaProdutoDto atualizaProdutoDto)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return null;

            produto.DataAlteracao = DateTime.Now;
            produto.Nome = atualizaProdutoDto.Nome;
            produto.Categoria = atualizaProdutoDto.Categoria;
            produto.Descricao = atualizaProdutoDto.Descricao;
            produto.PrecoCusto = atualizaProdutoDto.PrecoCusto;
            produto.PrecoVenda = atualizaProdutoDto.PrecoVenda;
            produto.Fornecedor = atualizaProdutoDto.Fornecedor;
            produto.Quantidade = atualizaProdutoDto.Quantidade;
            produto.PrecoSugerido = atualizaProdutoDto.PrecoSugerido;

            await _context.SaveChangesAsync();

            return new ProdutoDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Categoria = produto.Categoria,
                Descricao = produto.Descricao,
                PrecoCusto = produto.PrecoCusto,
                PrecoVenda = produto.PrecoVenda,
                Fornecedor = produto.Fornecedor,
                Quantidade = produto.Quantidade,
                PrecoSugerido = produto.PrecoSugerido
            };
        }

        public async Task<bool> Delete(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return false;

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
