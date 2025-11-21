using Microsoft.Extensions.DependencyInjection;
using TodoList.Domain.Exceptions;
using TodoList.Domain.Interfaces;
using TodoList.Domain.Repositories;
using TodoList.Infrastructure.Extensions.DependencyInjection;

#region Collections
var serviceCollection = new ServiceCollection();
serviceCollection.AddInfrastructureServices();
#endregion


#region Providers
var serviceProvider = serviceCollection.BuildServiceProvider();
var todoList = serviceProvider.GetRequiredService<ITodoList>();
var repository = serviceProvider.GetRequiredService<ITodoListRepository>();
#endregion


string option;
bool running = true;

while (running)
{
    option = Menu.ShowAndGetOption();

    try
    {
        switch (option)
        {
            case "1":
                Console.Clear();
                Console.WriteLine("--- ADD ITEM ---");

                int id = repository.GetNextId();
                Console.WriteLine($"Assigned ID: {id}");

                string title = Menu.ReadString("Title: ");
                string description = Menu.ReadString("Description: ");
                string category = Menu.ReadString($"Category (Ej: {string.Join(", ", repository.GetAllCategories())}): ");

                todoList.AddItem(id, title, description, category);
                Console.WriteLine("\n Item added successfully");
                break;

            case "2": 
                Console.Clear();
                Console.WriteLine("--- Update description ---");
                int updateId = Menu.ReadInt("Id of the item is going to be updated: ");

                string newDescription = Menu.ReadString("New description: ");

                todoList.UpdateItem(updateId, newDescription);
                Console.WriteLine("\n Description successfully updated.");
                break;

            case "3": 
                Console.Clear();
                Console.WriteLine("--- Register progress ---");
                int progressId = Menu.ReadInt("Item ID: ");
                decimal percent = Menu.ReadDecimal("Percentage to register (Ej: 25): ");

                if (percent > 0 && percent < 100)
                {
                    todoList.RegisterProgression(progressId, DateTime.Now, percent);
                    Console.WriteLine("\n Progress successfully registered.");
                }
                else
                {
                    Console.WriteLine("\n Error: The number of percentaje must be between 1 and 99");
                }
                break;

            case "4":
                Console.Clear();
                Console.WriteLine("--- Delete item ---");
                int removeId = Menu.ReadInt("Item ID: ");

                todoList.RemoveItem(removeId);
                Console.WriteLine("\n Item successfully deleted.");
                break;

            case "5": 
                todoList.PrintItems();
                break;

            case "0":
                running = false;
                Console.WriteLine("\n Exiting...");
                break;

            default:
                Console.WriteLine("\n Not valid option, please try again.");
                break;
        }
    }
    catch (DomainException ex)
    {
        Console.WriteLine($"\n Bussiness error: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n Unexpected error: {ex.Message}");
    }

    if (running)
    {
        Console.WriteLine("\n Press ENTER to continue..");
        Console.ReadLine();
    }
}


static class Menu
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static int ReadInt(string prompt)
    {
        string input = ReadString(prompt);
        if (int.TryParse(input, out int result))
        {
            return result;
        }
        return -1; // Devuelve un valor no válido para indicar error
    }

    public static decimal ReadDecimal(string prompt)
    {
        string input = ReadString(prompt);
        if (decimal.TryParse(input, out decimal result))
        {
            return result;
        }
        return -1M;
    }

    public static string ShowAndGetOption()
    {
        Console.Clear();
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("TODO ITEMS");
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("Select an option:");
        Console.WriteLine("1. Add new item");
        Console.WriteLine("2. Update Description");
        Console.WriteLine("3. Register progess");
        Console.WriteLine("4. Delete item");
        Console.WriteLine("5. Show all items");
        Console.WriteLine("0. Exit");
        Console.Write("\nOptions: ");
        return Console.ReadLine() ?? string.Empty;
    }
}
