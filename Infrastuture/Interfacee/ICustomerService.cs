using Domain;
namespace Infrastuture.Interfacee;

public interface ICustomerService
{
    Task AddCustomer(Customer customer);
    Task<Customer> GetCustomerById(int id);
    Task<List<Customer>> GetAllCustomers();
    Task UpdateCustomer(Customer customer);
    Task DeleteCustomer(int id);
}
