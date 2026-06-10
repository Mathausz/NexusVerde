using AutoMapper;
using NexusVerde.Application.DTOs;
using NexusVerde.Application.Interfaces;
using NexusVerde.Domain.Entities;

namespace NexusVerde.Application.Services;

/// <summary>
/// Serviço para gerenciar Regiões Monitoradas
/// </summary>
public class RegiaoMonitoradaService : IRegiaoMonitoradaService
{
    // Lightweight stubs to allow controllers to return empty arrays (200) when DB is empty
    public Task<IEnumerable<RegiaoMonitoradaDto>> ObterTodas()
    {
        return Task.FromResult(Enumerable.Empty<RegiaoMonitoradaDto>());
    }

    public Task<RegiaoMonitoradaDto?> ObterPorId(int id)
    {
        return Task.FromResult<RegiaoMonitoradaDto?>(null);
    }

    public Task<IEnumerable<RegiaoMonitoradaDto>> ObterPorBioma(string bioma)
    {
        return Task.FromResult(Enumerable.Empty<RegiaoMonitoradaDto>());
    }

    public Task<IEnumerable<RegiaoMonitoradaDto>> ObterPorEstado(string estado)
    {
        return Task.FromResult(Enumerable.Empty<RegiaoMonitoradaDto>());
    }

    public Task<RegiaoMonitoradaDto> Criar(CreateRegiaoMonitoradaDto dto)
    {
        throw new NotSupportedException("Criação de regiões não implementada nesta versão.");
    }

    public Task<RegiaoMonitoradaDto?> Atualizar(int id, UpdateRegiaoMonitoradaDto dto)
    {
        throw new NotSupportedException("Atualização de regiões não implementada nesta versão.");
    }

    public Task<bool> Deletar(int id)
    {
        throw new NotSupportedException("Exclusão de regiões não implementada nesta versão.");
    }
}




