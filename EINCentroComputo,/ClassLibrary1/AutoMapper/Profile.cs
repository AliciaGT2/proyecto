using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Ein.DTOS;
using EIN.Entidades;
using Microsoft.Extensions.Options;

namespace EINCentroComputo.DATA.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<GeneracionSetDTO, GeneracionEntity>()
               .ForMember(campo => campo.EstaActivo, asignar => asignar.MapFrom(valor => true));            
           
            CreateMap<GeneracionEntity, GeneracionGetDTO>();

            CreateMap<GrupoSetDto, GrupoEntity>()
                .ForMember(campo => campo.EstaActivo, asignar => asignar.MapFrom(valor => true));

            CreateMap<GrupoEntity, GrupoGetDTO>()
                .ForMember(campo => campo.NombreGeneracion, asignar => asignar.MapFrom(valor => valor.Generacion.Nombre       ));                   

        }

    }

}
