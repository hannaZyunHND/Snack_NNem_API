using AutoMapper;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.SYS_Configs;

namespace Snack_NNem_BE.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Template: thêm mapping cho entity/DTO khi cần
            CreateMap<SYS_Config, SYS_ConfigsDTO>();
            CreateMap<SYS_ConfigsDTO, SYS_Config>();
        }
    }
}
