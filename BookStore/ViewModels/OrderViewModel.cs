using BookStore.Models;

namespace BookStore.ViewModels
{
    public class OrderViewModel
    {
        public Book BookToOrder { get; set; }
        public Order OrderDetails { get; set; }
    }
}
