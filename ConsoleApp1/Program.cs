//через return
class Program
{
    static float func(float x, float a, float b)
    {
        if (x > 0 && a > 0)
            return a;
        else if (x < 0 && b > 0)
            return b;
        else if (a < 0)
            return (a + b) / (float)Math.Cos(x);
        else
            return (float)Math.PI / 4;

    }
    static double func(double x, double a, double b)
    {
        if (x > 0 && a > 0)
            return a;
        else if (x < 0 && b > 0)
            return b;
        else if (a < 0)
            return (a + b) / Math.Cos(x);
        else
            return Math.PI / 4;

    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("---For float---");
        Console.WriteLine("Enter x: ");
        float x_float = float.Parse(Console.ReadLine());
        Console.WriteLine("Enter a: ");
        float a_float = float.Parse(Console.ReadLine());
        Console.WriteLine("Enter b: ");
        float b_float = float.Parse(Console.ReadLine());

        float result_float = func(x_float, a_float, b_float);
        Console.WriteLine($"f({x_float}) = {result_float}");

        Console.WriteLine("---For double---");
        Console.WriteLine("Enter x: ");
        double x_double = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter a: ");
        double a_double = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter b: ");
        double b_double = double.Parse(Console.ReadLine());

        double result_double = func(x_double, a_double, b_double);
        Console.WriteLine($"f({x_double}) = {result_double}");
    }
}

//через ref
//class Program
//{
//    static void func(float x, float a, float b, ref float result)
//    {
//        if (x > 0 && a > 0)
//            result = a;
//        else if (x < 0 && b > 0)
//            result = b;
//        else if (a < 0)
//            result = (a + b) / (float)Math.Cos(x);
//        else
//            result = (float)Math.PI / 4;

//    }
//    static void func(double x, double a, double b, ref double result)
//    {
//        if (x > 0 && a > 0)
//            result = a;
//        else if (x < 0 && b > 0)
//            result = b;
//        else if (a < 0)
//            result = (a + b) / Math.Cos(x);
//        else
//            result = Math.PI / 4;
//    }
//    static void Main()
//    {
//        Console.OutputEncoding = System.Text.Encoding.UTF8;

//        Console.WriteLine("---For float---");
//        Console.WriteLine("Enter x: ");
//        float x_float = float.Parse(Console.ReadLine());
//        Console.WriteLine("Enter a: ");
//        float a_float = float.Parse(Console.ReadLine());
//        Console.WriteLine("Enter b: ");
//        float b_float = float.Parse(Console.ReadLine());

//        float result_float = 0;
//        func(x_float, a_float, b_float, ref result_float);
//        Console.WriteLine($"f({x_float}) = {result_float}");

//        Console.WriteLine("---For double---");
//        Console.WriteLine("Enter x: ");
//        double x_double = double.Parse(Console.ReadLine());
//        Console.WriteLine("Enter a: ");
//        double a_double = double.Parse(Console.ReadLine());
//        Console.WriteLine("Enter b: ");
//        double b_double = double.Parse(Console.ReadLine());

//        double result_double = 0;
//        func(x_double, a_double, b_double, ref result_double);
//        Console.WriteLine($"f({x_double}) = {result_double}");
//    }
//}