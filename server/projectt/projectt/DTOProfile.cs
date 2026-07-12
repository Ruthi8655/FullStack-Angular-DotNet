using AutoMapper;
using projectt.DTO;
using projectt.Models;
namespace projectt
{
    public class DTOProfile: Profile
    {
        public DTOProfile()
        {
            CreateMap<Gift, GiftDTO>().ReverseMap();
        }
    }
}
