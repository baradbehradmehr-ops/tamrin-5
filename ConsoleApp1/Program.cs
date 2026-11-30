try
{
    var shomarande = 0;
    Console.Write("number(1/3): ");
    var n1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("number(2/3): ");
    var n2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("number(3/3): ");
    var n3 = Convert.ToInt32(Console.ReadLine());
    if (n1 >= n2)
    {
        if (n1 <= n3)
        {
            Console.WriteLine(n3);
            shomarande = shomarande + 1;
        }
        if (n1 >= n3)
        {
            if (shomarande == 0)
            {
                Console.WriteLine(n1);
            }
        }
        shomarande = shomarande + 1;
    }
    if (n2 >= n1)
    {
        if (shomarande == 0)
        {
            if (n2 >= n3)
                Console.WriteLine(n2);
            if (n2 <= n3)
            {
                System.Console.WriteLine(n3);
            }
        }
        shomarande = shomarande + 1;
    }
}
catch(FormatException)
{
    Console.WriteLine("adad vared nakardi");
}
catch(OverflowException)
{
    Console.WriteLine("adad bozorg ast");
}
finally
{
    Console.WriteLine("✅");
}