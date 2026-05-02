using Domain;
using Dapper;
using Infrastuture.Interfacee;
using Infrastructure.Date;
namespace Infrastuture;

public class CustomerService : ICustomerService
{
    public readonly DateContext context = new DateContext();
    public async Task AddCustomer(Customer customer)
    {
         using var con = context.GetConnection();
         con.Open();

        
        var sql = "insert into customers(fullname) values (@FullName)";

         await con.ExecuteAsync(sql, customer);
    }

    public  async Task DeleteCustomer(int id)
    {
        using var con = context.GetConnection();
        con.Open();

        var sql = "delete * from customers where id=@id";

     await con.ExecuteAsync(sql, new {id});
    }

    public async Task<List<Customer>> GetAllCustomers()
    {
       using var con = context.GetConnection();
        con.Open();

        var sql = "select * from customers";

        var cs = con.Query<Customer>(sql).ToList();
        
         return cs;
    }

    public async Task<Customer> GetCustomerById(int id)
    {
      using var con = context.GetConnection();

        var sql = "select * from customers where id=@Id";
        var cs  = await con.QuerySingleOrDefaultAsync<Customer>(sql, new {Id=id});

        return cs;
    }

    public async Task UpdateCustomer(Customer customer)
    {
        using var con = context.GetConnection();

        var sql = @"update customers 
                    set fullname = @FullName
                    where id = @Id";

        await con.ExecuteAsync(sql, customer);
    }


    public async Task<List<Order>> GetOrderCountCustomer()
{
    using var con = context.GetConnection();

    var sql = @" select c.fullname, count(o.id) as total_ord from customers c
        left join orders o on c.id = o.customer_id
        group by c.fullname";

    var cs =(await con.QueryAsync<Order>(sql)).ToList();
    return cs;
}




}



   

