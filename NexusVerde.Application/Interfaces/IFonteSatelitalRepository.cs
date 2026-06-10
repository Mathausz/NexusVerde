using NexusVerde.Domain.Entities;

namespace NexusVerde.Application.Interfaces;

/// <summary>
/// Interface para repositório de Fonte Satelital
/// Define as operações de acesso a dados para Fontes Satelitais
/// </summary>
public interface IFonteSatelitalRepository
{
    Task<IEnumerable<FonteSatelital>> ObterTodosAsync();
    Task<FonteSatelital?> ObterPorIdAsync(int id);
    Task<FonteSatelital> CriarAsync(FonteSatelital entity);
    Task<FonteSatelital> AtualizarAsync(FonteSatelital entity);
    Task<bool> DeletarAsync(int id);
}

