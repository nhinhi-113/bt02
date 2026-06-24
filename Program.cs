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
}