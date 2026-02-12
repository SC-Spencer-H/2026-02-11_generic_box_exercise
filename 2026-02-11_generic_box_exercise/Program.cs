
using App.Classes;

internal class Program
{
    static void Main()
    {
        StorageBox<int> intBox = new StorageBox<int>();

        intBox.Store(42);
        Console.WriteLine(intBox.Retrieve());

        StorageBox<string> stringBox = new StorageBox<string>();

        stringBox.Store("Potion");
        Console.WriteLine(stringBox.Retrieve());
    }
}