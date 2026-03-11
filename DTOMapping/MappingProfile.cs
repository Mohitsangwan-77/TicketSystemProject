using AutoMapper;
using TicketSystem.DTOs;
using TicketSystem.Models;

namespace TicketSystem.DTOMapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto, ApplicationUser>();
        }
    }
}
