public class Program
{
    public static void Main()
    {
        CreateFibonacci(10);
    }

    public static void CreateFibonacci(int num)
    {
        int a = 1, b = 0, temp = 0;

        while (num > 0)
        {
            temp = a;
            a = a + b;
            b = temp;
            num--;
            Console.WriteLine(temp);
        }
    }
}