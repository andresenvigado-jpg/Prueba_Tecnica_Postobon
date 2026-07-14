using AutoMapper;
using Prueba.Plataforma.Back.Datos.Models.Seguridad;
using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;

namespace Prueba.Plataforma.Back.Service.Mappings
{
    public class SeguridadProfile : Profile
    {
        public SeguridadProfile()
        {
            CreateMap<Usuario, UsuarioViewModel>()
                .ForMember(d => d.Pass, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(d => d.Pass, opt => opt.Ignore());
        }
    }
}