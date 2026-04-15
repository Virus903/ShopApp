using ShopApp;

Console.WriteLine("=== Тестирование модуля расчёта заказа ===\n");

var orderService = new OrderService();

try
{
    decimal result = orderService.CalculateTotal(1000, 2, 10, 300);
    Console.WriteLine($"Стоимость заказа: {result} руб.");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();