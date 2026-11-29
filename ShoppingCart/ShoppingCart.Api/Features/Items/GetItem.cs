using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Api.Shared.Domain.Entities;
using ShoppingCart.Api.Shared.Persistence;
using ShoppingCart.Api.Shared.Slices;

namespace ShoppingCart.Api.Features.Items;

public sealed class GetItem : ISlice
{
    public void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder)
    {
        
        endpointRouteBuilder.MapGet(
            "api/items/{id}",
            async (
                [FromRoute] Guid id,
                IMediator mediator,
                CancellationToken cancellationToken
            ) => {
                
                return await mediator.Send(new GetItemQuery(id), cancellationToken);

            }
        ).WithName("GetItem");

    }

    public sealed class GetItemQuery(Guid id) : IRequest<IResult>
    {
        public Guid Id { get; } = id;
    }

    public sealed class GetItemResponse(ItemDTO item)
    {
        public ItemDTO Item {get;} = item;
    }

    public sealed class GetItemQueryHandler(
        ShoppingDbContext context,
        IMapper mapper
    ) : IRequestHandler<GetItemQuery, IResult>
    {
        private readonly ShoppingDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        
        public async Task<IResult> Handle(
            GetItemQuery request, 
            CancellationToken cancellationToken
        )
        {
            var itemEntity = await _context.Items.FindAsync(request.Id, cancellationToken);
            if(itemEntity is null)
            {
                return null!;
            }

            var item = _mapper.Map<ItemDTO>(itemEntity);

            return Results.Ok(new GetItemResponse(item));
        }
    }


    public sealed class GetItemMapProfile : Profile
    {
        public GetItemMapProfile()
        {
            CreateMap<Item, ItemDTO>();
        }
    }


    public sealed class ItemDTO
    {
        public required Guid Id {get;set;}
        public required string Name {get;set;}
        public required string Description {get;set;}
    }

}