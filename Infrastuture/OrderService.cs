using Domain;
using Npgsql;
using Dapper;
using Infrastuture.Interfacee;
using Infrastructure.Date;
namespace Infrastuture;

public class OrderService : IOrderService
{
    public readonly DateContext context = new DateContext();

    public async Task CreateOrder(Order order)
    {
           using var con = context.GetConnection();

        var sql = @"insert into orders(customer_id, amount)
                 values(@CustomerId, @Amount)";

        await con.ExecuteAsync(sql, order);
    }

    public async Task DeleteOrder(int id)
    {
            using var con = context.GetConnection();

        var sql = @"delete from orders where id = @Id";

           await con.ExecuteAsync(sql, new {Id = id});
    }


    public async Task<Order> GetOrderById(int id)
    {
          using var con = context.GetConnection();

        var sql = "select * from orders where id=@Id";

        var or =await con.QuerySingleOrDefaultAsync<Order>(sql, new { Id = id });
        return or;
    }

    public async Task<List<Order>> GetOrdersByCustomer(int customerId)
    {
      using var con = context.GetConnection();

        var sql = "select * from orders where customer_id=@CustomerId";

        var or = (await con.QueryAsync<Order>(sql, new {CustomerId = customerId})).ToList();
        return or;
    }

    public async Task UpdateOrder(Order order)
    {
         using var con = context.GetConnection();

        var sql = @"update orders
                    set customer_id = @CustomerId,
                   amount = @Amount
                    where id = @Id";

        await con.ExecuteAsync(sql, order);
    }


    public async Task<decimal> GetTotalAmount()
{
    using var con = context.GetConnection();

    var sql = "select sum(amount) from orders";

    var or = await con.ExecuteScalarAsync<decimal>(sql);

    return or;
}

   public async Task<List<dynamic>> GetTopCustomers()
{
    using var con = context.GetConnection();

    var sql = @"select c.fullname, sum(o.amount) as total_amnt from customers c
        join orders o on c.id = o.customer_id
        group by c.fullname
        order by total_amnt desc
        limit 3";

   var cs =(await con.QueryAsync(sql)).ToList();
    return cs;

}

}
