using System.Collections.Generic;
using System.Linq;

public class CartService
{
    public List<(string Name, double Price)> Items { get; } = new();

    public void AddToCart(string name, double price)
    {
        Items.Add((name, price));
    }

    public double Total => Items.Sum(i => i.Price);
}
