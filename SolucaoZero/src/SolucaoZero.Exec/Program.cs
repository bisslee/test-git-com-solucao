using SolucaoZero.Domain;

namespace SolucaoZero.Exec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("UInicio");

            var customer = new Customer(1, "John Doe", "john.doe@example.com", "123-456-7890");

            var book = new Book(1, "C# Programming", "Jane Smith", "ISBN1234567890");

            Console.WriteLine($"Customer: {customer.Name}, Email: {customer.Email}, Phone: {customer.Phone}");
            Console.WriteLine($"Book: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}");

            Console.WriteLine("Fim");
        }
    }
}
