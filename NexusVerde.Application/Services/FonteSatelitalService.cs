using AutoMapper;
using NexusVerde.Application.DTOs;
using NexusVerde.Application.Interfaces;
using NexusVerde.Domain.Entities;

namespace NexusVerde.Application.Services;

/// <summary>
/// Serviço para gerenciar Fontes Satelitais
/// </summary>
public class FonteSatelitalService : IFonteSatelitalService
{
    // NOTE: lightweight, safe stub implementations so controllers return 200 and not 500
    // These will be replaced by full implementations that use repositories/DbContext later.
    public Task<IEnumerable<FonteSatelitalDto>> ObterTodas()
    {
        return Task.FromResult(Enumerable.Empty<FonteSatelitalDto>());
    }

    public Task<FonteSatelitalDto?> ObterPorId(int id)
    {
        return Task.FromResult<FonteSatelitalDto?>(null);
    }

    public Task<FonteSatelitalDto> Criar(CreateFonteSatelitalDto dto)
    {
        throw new NotSupportedException("Criação de fontes satelitais não implementada nesta versão.");
    }

    public Task<FonteSatelitalDto?> Atualizar(int id, UpdateFonteSatelitalDto dto)
    {
        throw new NotSupportedException("Atualização de fontes satelitais não implementada nesta versão.");
    }

    public Task<bool> Deletar(int id)
    {
        throw new NotSupportedException("Exclusão de fontes satelitais não implementada nesta versão.");
    }
}


