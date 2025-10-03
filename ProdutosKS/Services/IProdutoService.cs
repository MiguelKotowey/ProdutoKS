using Microsoft.EntityFrameworkCore;
using ProdutosKS.Data;
using ProdutosKS.DTOs;
using ProdutosKS.Models;

namespace ProdutosKS.Services
{
    public interface IProdutoService
    {
        Task<List<ProdutoDto>> GetAll();
        Task<ProdutoDto?> GetById(int id);
        Task<ProdutoDto> Create(CriaProdutoDto produto);
        Task<ProdutoDto?> Update(int id, AtualizaProdutoDto produto);
        Task<bool> Delete(int id);
    }
}
