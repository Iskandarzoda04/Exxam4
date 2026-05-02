using Domain;
using Infrastructure;
using Infrastuture;


var customerService = new CustomerService();
var orderService = new OrderService();


//await customerService.AddCustomer(new Customer
//
//   FullName = "Ahmad Ahmadzoda"
//);
//
//var c = await customerService.GetCustomerById(1);
//Console.WriteLine(c.FullName);

//-----------------------------------------//
await orderService.CreateOrder(new Order
{
  CustomerId = 1,
  Amount = 100
});

var or = await orderService.GetOrderById(1);
Console.WriteLine(or.Amount);

////-----------------------------------//
//var orders = await orderService.GetOrdersByCustomer(1);
//
//foreach (var o in orders)
//{
//    Console.WriteLine($"{o.Id} - {o.Amount}");
//}

////----------------------------------------------
//var total = await orderService.GetTotalAmount();
//Console.WriteLine($"Total: {total}");
//var top = await orderService.GetTopCustomers();
//
//foreach (var t in top)
//{
//    Console.WriteLine($"{t.fullname} - {t.TotalAmount}{t.total_amnt}");
//}
