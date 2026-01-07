using SolucaoZero.Domain;

namespace SolucaoZero.Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Iniciio");

            var customer = new Customer(1, "John Doe", "john.doe@example.com", "123-456-7890");
            var book = new Book(1, "C# Programming", "Jane Smith", "978-3-16-148410-0");

            Console.WriteLine($"Customer: {customer.Name}, Email: {customer.Email}, Phone: {customer.Phone}");
            Console.WriteLine($"Book: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}");

            Console.WriteLine("Fim");
        }
    }
}
