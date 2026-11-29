namespace ShoppingCart.Api.Shared.Domain.Entities;

public class Cart : Entity
{
    private Cart()
    {}
    private Cart(Guid id, string code, string userId): base(id)
    {
        Code = code;
        UserId = userId;
    }

    public string? Code { get; private set; } 
    public string? UserId { get; private set; }
    public ICollection<Item> Items {get;set;} = [];

    // public static Cart Create(string code, string userId)
    // {
    //     var cartEntity = new Cart(Guid.NewGuid(), code, userId);
    //     cartEntity.CreatedBy = userId;
    //     cartEntity.CreatedOn = DateTime.UtcNow;

    //     return cartEntity;
    // }

}