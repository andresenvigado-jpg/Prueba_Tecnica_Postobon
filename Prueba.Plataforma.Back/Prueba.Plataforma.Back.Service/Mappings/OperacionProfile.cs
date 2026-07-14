using AutoMapper;
using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;

namespace Prueba.Plataforma.Back.Service.Mappings
{
    public class OperacionProfile : Profile
    {
        public OperacionProfile()
        {
            CreateMap<Equipo, EquipoViewModel>().ReverseMap();

            CreateMap<Partido, PartidoViewModel>()
                .ForMember(d => d.LocalTeamNombre, opt => opt.MapFrom(s => s.LocalTeam != null ? s.LocalTeam.Nombre : null))
                .ForMember(d => d.VisitanteTeamNombre, opt => opt.MapFrom(s => s.VisitanteTeam != null ? s.VisitanteTeam.Nombre : null))
                .ReverseMap()
                .ForMember(d => d.LocalTeam, opt => opt.Ignore())
                .ForMember(d => d.VisitanteTeam, opt => opt.Ignore());

            CreateMap<Gol, GolViewModel>()
                .ForMember(d => d.EquipoNombre, opt => opt.MapFrom(s => s.Equipo != null ? s.Equipo.Nombre : null))
                .ReverseMap()
                .ForMember(d => d.Equipo, opt => opt.Ignore())
                .ForMember(d => d.Partido, opt => opt.Ignore());
        }
    }
}
