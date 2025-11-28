using Mapster;
using Restaurante.Application.DTOs;
using Restaurante.Domain.Entities;

namespace Restaurante.Application.Mapping;

public static class MapsterConfig
{
    public static void Register()
    {
        TypeAdapterConfig<Categoria, CategoriaDTO>.NewConfig()
            .Map(dest => dest.QuantidadePratos, src => src.Pratos.Count);

        TypeAdapterConfig<Prato, PratoDTO>.NewConfig();

        // Você pode expandir conforme necessário
    }
}
