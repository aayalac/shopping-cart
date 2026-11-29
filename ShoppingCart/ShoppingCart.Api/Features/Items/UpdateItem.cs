using System.Data;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.Api.Shared.Domain.Entities;
using ShoppingCart.Api.Shared.Networking.CatalogoApi;
using ShoppingCart.Api.Shared.Persistence;
using ShoppingCart.Api.Shared.Slices;

namespace ShoppingCart.Api.Features.Items;

public sealed class UpdateItem : ISlice
{
    public void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder)
    {
        //localhost:5001/api/items?id=34322
        // endpointRouteBuilder.MapPut(
        //     "api/items",
        //     (
        //         [FromQuery(Name="id")] Guid id,
        //         [FromBody] UpdateItemRequest updateItemRequest,
        //         [FromServices] IMediator mediator,
        //         [FromServices] CancellationToken cancellationToken
        //     ) => {

        //     }
        // );

        endpointRouteBuilder.MapPut(
           "api/items/{id}",
           async (
               [FromRoute] Guid id,
               [FromBody] UpdateItemRequest updateItemRequest,
               [FromServices] IMediator mediator,
               CancellationToken cancellationToken
           ) =>
           {
               var updateItemCommand = new UpdateItemCommand(
                     id,
                     updateItemRequest.ProductCode,
                     updateItemRequest.Quantity
                 );

               return await mediator.Send(updateItemCommand, cancellationToken);
           }
       );


    }

    public sealed class UpdateItemRequest(string productCode, int quantity)
    {
        public string ProductCode { get; } = productCode;
        public int Quantity { get; } = quantity;
    }

    public sealed class UpdateItemCommand(
        Guid id,
        string productCode,
        int qty
    ) : IRequest<IResult>
    {
        public Guid Id { get; set; } = id;
        public string ProductCode { get; set; } = productCode;
        public int Quantity { get; set; } = qty;
    }

    public sealed class UpdateItemCommandValidator : AbstractValidator<UpdateItemCommand>
    {
        public UpdateItemCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("No tiene Id");
            RuleFor(x => x.Quantity).NotEmpty().WithMessage("No tiene Cantidad");
            RuleFor(x => x.ProductCode).NotEmpty()
            .WithMessage("No tiene Codigo de Producto");
        }
    }

    public sealed class UpdateItemCommandHandler(
        ShoppingDbContext context,
        IMapper mapper,
        ICatalogoApiClient catalogoClient
    ) : IRequestHandler<UpdateItemCommand, IResult>
    {
        private readonly ShoppingDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly ICatalogoApiClient _catalogoApiClient = catalogoClient;
        public async Task<IResult> Handle(
            UpdateItemCommand request,
            CancellationToken cancellationToken
        )
        {

            var producto = await _catalogoApiClient
                              .GetProductByCodeAsync(
                                  request.ProductCode,
                                  cancellationToken
                              );

            if (producto is null)
            {
                return Results.NotFound();
            }

            //   var rowsAffected = await _context.Items
            //   .Where(x => x.Id == request.Id)
            //   .ExecuteUpdateAsync(setters => setters
            //     .SetProperty(b => b.Code, producto.Code)
            //     .SetProperty(b => b.Name, producto.Name)
            //     .SetProperty(b => b.Description, producto.Description)
            //     .SetProperty(b => b.Price, producto.Price)
            //     .SetProperty(b => b.ImageUrl, producto.ImageUrl)
            //     .SetProperty(b => b.Quantity, request.Quantity)
            //   );

            var itemEntity = await _context.Items.FindAsync(request.Id, cancellationToken);
            if (itemEntity is null)
            {
                return Results.NotFound();
            }

            _context.Items.Attach(itemEntity);

            itemEntity.Edit(
                producto.Code!,
                producto.ImageUrl!,
                request.Quantity,
                producto.Price ?? producto.Price!.Value,
                producto.Name!,
                producto.Description!
            );

            //context.Entry(itemEntity).State = EntityState.Modified;
            
            var rowsAffected = await _context.SaveChangesAsync(cancellationToken);

            if (rowsAffected == 0)
            {
                return Results.InternalServerError();
            }

            return Results.AcceptedAtRoute(
                routeName: "GetItem",
                routeValues: new { id = request.Id },
                _mapper.Map<ItemDTO>(itemEntity)
            );
        }
    }

    public sealed class ItemDTO
    {
        public required Guid Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
    }

    public sealed class ItemMapProfileAfterUpdate : Profile
    {
        public ItemMapProfileAfterUpdate()
        {
            CreateMap<Item, ItemDTO>();
        }

    }

}