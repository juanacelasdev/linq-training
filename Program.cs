using LinqTraining.Data;
using LinqTraining.Models;

List <Product> products = SampleData.GetProducts(); 
List <Book> books = SampleData.GetBooks();
List<Order> orders = SampleData.GetOrders();
List<Employee> employees = SampleData.GetEmployees();


//Pedidos del último mes agrupados por estado
var pedidosUltimoMes = orders
    .Where(o => o.Date >= DateTime.Today.AddDays(-30))
    .GroupBy(o => o.Status)
    .Select(g => new
    {
        Estado = g.Key,
        Cantidad = g.Count(),
        Total = g.Sum(o => o.Amount)
    });

foreach (var item in pedidosUltimoMes)
{
    Console.WriteLine($"{item.Estado}: {item.Cantidad} pedidos - ${item.Total}");
}

//Top 5 libros más vendidos por género

var topLibrosPorGenero = books
    .GroupBy(b => b.Genre)
    .Select(g => new
    {
        Genero = g.Key,
        TopLibros = g
            .OrderByDescending(b => b.UnitsSold)
            .Take(5)
    });

foreach (var genero in topLibrosPorGenero)
{
    Console.WriteLine($"\nGénero: {genero.Genero}");

    foreach (var libro in genero.TopLibros)
    {
        Console.WriteLine($"- {libro.Title} ({libro.UnitsSold} vendidos)");
    }
}

//Búsqueda de libro por nombre parcial
string busqueda = "code"; // lo que quieras buscar

var resultados = books
    .Where(b => b.Title.Contains(busqueda, StringComparison.OrdinalIgnoreCase));

foreach (var libro in resultados)
{
    Console.WriteLine(libro.Title);
}

// Top 3 clientes que más compraron
var topClientes = orders
    .GroupBy(o => o.CustomerName)
    .Select(g => new
    {
        Cliente = g.Key,
        TotalComprado = g.Sum(o => o.Amount)
    })
    .OrderByDescending(x => x.TotalComprado)
    .Take(3);

foreach (var c in topClientes)
{
    Console.WriteLine($"{c.Cliente} - ${c.TotalComprado}");
}

//Clientes sin ningún pedido completado
var clientesSinCompletados = orders
    .GroupBy(o => o.CustomerName)
    .Where(g => !g.Any(o => o.Status == "Completed"))
    .Select(g => g.Key);

foreach (var cliente in clientesSinCompletados)
{
    Console.WriteLine(cliente);
}