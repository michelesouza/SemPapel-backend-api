using AutoMapper;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Procedimentos;
using AtendimentoSemPapel.WebApi.Models.Prestador;

namespace AtendimentoSemPapel.WebApi.Mappings
{
    public class ProcedimentoProfile : Profile
    {
        public ProcedimentoProfile()
        {
            CreateMap<ProcedimentoRequest, PrestadorFilter>()
                .ForMember(dest => dest.cd_prestador, opt => opt.MapFrom(src => src.cd_prestador))
                .ForMember(dest => dest.cd_externo, opt => opt.MapFrom(src => src.cd_externo))
                .ForMember(dest => dest.ds_externo, opt => opt.MapFrom(src => src.ds_externo))
                .ForMember(dest => dest.dt_atendimento, opt => opt.MapFrom(_ => DateTime.Now.ToString("yyyy-MM-dd")));
        }
    }
}
