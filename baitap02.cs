// bài 1
// class Program
// {
//     static void Main()
//     {
//         Console.Write("Nhập số giây: ");
//         int tongGiay = int.Parse(Console.ReadLine());

//         int gio = tongGiay / 3600;
//         int phut = (tongGiay % 3600) / 60;
//         int giay = tongGiay % 60;

//         Console.WriteLine($"{gio} giờ {phut} phút {giay} giây");
//     }
// }

// bài 2
// class Program
// {
//     static void Main()
//     {
//         int a = 5;
//         int b = a++ + ++a;

//         Console.WriteLine("a = " + a);
//         Console.WriteLine("b = " + b);
//     }
// }

// bài 3
// class Program
// {
//     static void Main()
//     {
//         Console.Write("Nhập năm: ");
//         int nam = int.Parse(Console.ReadLine());

//         bool namNhuan =
//             (nam % 400 == 0) ||
//             (nam % 4 == 0 && nam % 100 != 0);

//         Console.WriteLine(namNhuan);
//     }
// }

//bài 4
class BT02
{
    static void Main()
    {
        Console.Write("Nhập x: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("Nhập y: ");
        int y = int.Parse(Console.ReadLine());

        Console.Write("Nhập z: ");
        int z = int.Parse(Console.ReadLine());

        int max = (x > y)
                    ? (x > z ? x : z)
                    : (y > z ? y : z);

        Console.WriteLine("Số lớn nhất là: " + max);
    }
}