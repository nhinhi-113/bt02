// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

class Program
{
    static void Main()
    {
        Console.Write("Nhập tháng: ");
        int thang = int.Parse(Console.ReadLine()!);

        Console.Write("Nhập năm: ");
        int nam = int.Parse(Console.ReadLine()!);

        switch (thang)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                Console.WriteLine("Tháng " + thang + " có 31 ngày.");
                break;

            case 4:
            case 6:
            case 9:
            case 11:
                Console.WriteLine("Tháng " + thang + " có 30 ngày.");
                break;

            case 2:
                // Kiểm tra năm nhuận
                if ((nam % 400 == 0) || (nam % 4 == 0 && nam % 100 != 0))
                {
                    Console.WriteLine("Tháng 2 năm " + nam + " có 29 ngày.");
                }
                else
                {
                    Console.WriteLine("Tháng 2 năm " + nam + " có 28 ngày.");
                }
                break;

            default:
                Console.WriteLine("Tháng không hợp lệ!");
                break;
        }
    }

    

    static void Main()
    {
        Console.Write("Nhập một số từ 1 đến 10: ");
        int n = int.Parse(Console.ReadLine());

        if (n >= 1 && n <= 10)
        {
            Console.WriteLine("Bảng cửu chương của " + n + ":");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(n + " x " + i + " = " + (n * i));
            }
        }
        else
        {
            Console.WriteLine("Vui lòng nhập số từ 1 đến 10!");
        }
    }


    

    static void Main()
    {
        Console.Write("Nhập chiều cao h: ");
        int h = int.Parse(Console.ReadLine());

        // Vòng lặp ngoài: số dòng
        for (int i = 1; i <= h; i++)
        {
            // Vòng lặp trong: in dấu * trên mỗi dòng
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }

            // Xuống dòng sau khi in xong một hàng
            Console.WriteLine();
        }
    }
}
