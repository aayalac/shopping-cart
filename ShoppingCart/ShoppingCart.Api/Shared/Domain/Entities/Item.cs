namespace ShoppingCart.Api.Shared.Domain.Entities;

public class Item: Entity
{
    private Item(
        Guid id,
        string code,
        string imageUrl,
        int qty,
        decimal price,
        string name,
        string description,
        Guid cartId
    ) : base(id)
    {
        Id = id;
        Code = code;
        ImageUrl = imageUrl;
        Quantity = qty;
        Price = price;
        Name = name;
        Description = description;
        CartId = cartId;    
    }

    private Item()
    {}

    public string? Code {get; private set;} 
    public string? ImageUrl {get; private set;} 
    public decimal Price {get; private set;} 
    public int Quantity {get; private set;} 
    public string? Name {get; private set;} 
    public string? Description {get; private set;}

    public Guid CartId {get;private set;} 
    public Cart? Cart {get; private set;}

    
    public void Edit(
        string code,
        string imageUrl,
        int qty,
        decimal price,
        string name,
        string description
    )
    {
        Code = code;
        ImageUrl = imageUrl;
        Quantity = qty;
        Price = price;
        Name = name;
        Description = description;
    }

    public static Item Create(
        string code,
        string imageUrl,
        int qty,
        decimal price,
        string name, 
        string description,
        Guid cartId
    )
    {
        return new Item(
            Guid.NewGuid(),
            code, 
            imageUrl,
            qty,
            price,
            name,
            description,
            cartId
        );
    }

    public static Item CreateDefault(
        string code,
        string imageUrl,
        int qty,
        decimal price,
        string name, 
        string description
    )
    {
         return new Item(
            Guid.NewGuid(),
            code, 
            imageUrl,
            qty,
            price,
            name,
            description,
            default
        );
    }

}