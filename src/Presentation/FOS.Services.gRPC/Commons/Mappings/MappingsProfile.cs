using AutoMapper;
using FOS.Application.UseCases.Features.Customers.Commands;
using FOS.Application.UseCases.Features.Customers.Queries;
using FOS.Application.UseCases.Features.Orders.Commands;
using FOS.Services.gRPC.Protos;
using Google.Protobuf.WellKnownTypes;

namespace FOS.Services.gRPC.Commons.Mappings;

public class MappingsProfile: Profile
{
    public MappingsProfile()
    {
        CreateMap<DateTime, Timestamp>()
                .ConvertUsing(x => Timestamp.FromDateTime(DateTime.SpecifyKind(x, DateTimeKind.Utc)));

        CreateMap<Timestamp, DateTime>()
            .ConvertUsing(x => x.ToDateTime());

        CreateMap<CreateOrderCommand, CreateOrderRequest>().ReverseMap();
        //COMMONS
        CreateMap<Application.UseCases.Features.Customers.Commands.Address, Protos.Address>().ReverseMap();
        //CUSTOMERS
        CreateMap<GetAllCustomersQuery, ListCustomersResponse>().ReverseMap();
        CreateMap<CreateCustomerCommand, CreateCustomerRequest>().ReverseMap();
        CreateMap<FOS.Domain.CustomerAggregate.Customer, Protos.Customer>().ReverseMap();
    }
}
