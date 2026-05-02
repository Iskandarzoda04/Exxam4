using Domain;
namespace Infrastuture.Interfacee;

public interface IOrderService
{
     
     Task CreateOrder(Order order);
    Task<Order> GetOrderById(int id);
    Task<List<Order>> GetOrdersByCustomer(int customerId);
    Task UpdateOrder(Order order);
    Task DeleteOrder(int id);

   
}
