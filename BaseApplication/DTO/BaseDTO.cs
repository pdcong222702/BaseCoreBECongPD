using AutoMapper;
using BaseDomain.Entities;

namespace BaseApplication.DTO
{
    public class BaseDTO
    {
        public Guid id { get; set; }
        public DateTime? ngay_tao { get; set; }

        public string? nguoi_tao { get; set; }

        public DateTime? ngay_chinh_sua { get; set; }

        public string? nguoi_chinh_sua { get; set; }
    }
    public class BaseDTOProfile : Profile
    {
        public BaseDTOProfile()
        {
            CreateMap<BaseTableEntity, BaseDTO>();
            CreateMap<BaseDTO, BaseTableEntity>()
                .IncludeAllDerived()
                .ForMember(d => d.nguoi_tao, opt => opt.Ignore())
                .ForMember(d => d.ngay_tao, opt => opt.Ignore())
                .ForMember(d => d.nguoi_chinh_sua, opt => opt.Ignore())
                .ForMember(d => d.ngay_chinh_sua, opt => opt.Ignore());
        }
    }
}
