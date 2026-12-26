using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    public sealed class CartItemCheckoutDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 1_000_000)]
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }

    public sealed class CheckoutRequestDto
    {
        public string? CashierUsername { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerPhone { get; set; }
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
