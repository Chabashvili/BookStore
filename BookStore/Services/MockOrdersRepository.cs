using BookStore.Models;

namespace BookStore.Services
{
    public class MockOrdersRepository : IRepository<Order>
    {
        List<Order> _orders;
        public MockOrdersRepository()
        {
            _orders = new List<Order>();
        }
        public bool Add(Order item)
        {
            try
            {
                Order order = item;
                order.Id = _orders.Max(x => x.Id) + 1;
                _orders.Add(order);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(Order item)
        {
            throw new NotImplementedException();
        }

        public bool Edit(Order item)
        {
            throw new NotImplementedException();
        }

        public Order Get(int id)
        {
            return _orders.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Order> GetAll()
        {
            return _orders.ToList();
        }
    }
}
