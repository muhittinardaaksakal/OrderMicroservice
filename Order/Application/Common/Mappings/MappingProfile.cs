using AutoMapper;
using Order.Application.DTOs;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;

namespace Order.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Order, OrderDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.TotalAmount.Currency));

        CreateMap<OrderTourProductPrice, OrderTourProductPriceDto>()
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Amount.Currency));

        CreateMap<OrderTourProductPax, OrderTourProductPaxDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Name.LastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.BirthDate.ToString("yyyy-MM-dd")));

        CreateMap<Currency, CurrencyDto>();

        CreateMap<Commands.CreateOrder.CreateOrderCommand, Domain.Entities.Order>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
            .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
            .ForMember(dest => dest.TourProductPrices, opt => opt.Ignore())
            .ForMember(dest => dest.TourProductPax, opt => opt.Ignore());

        CreateMap<Commands.AddPaxToOrder.AddPaxToOrderCommand, OrderTourProductPax>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.OrderTourProductId, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => new PersonName(src.FirstName, src.LastName)))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => new Email(src.Email)))
            .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => DateOnly.Parse(src.BirthDate)));
    }
}
