string[] values = { "12.3", "45", "ABC", "11", "DEF" };
decimal total = 0m;
string message = "";

foreach (string value in values)
{
    if (decimal.TryParse(value, out decimal result))
    {
        total += (decimal)result;
    }

    else
    {
        message += value;
    }
    
}

Console.WriteLine($"Concatenated string: {message}");
Console.WriteLine($"Current total: {total}");
