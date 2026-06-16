Console.WriteLine("\nBài 1: Do-while in số");
int i = 1;
do
{
    Console.WriteLine(i);
    i++;
} while (i <= 10);

Console.WriteLine("\nBài 2: Do-while nhập số dương");
int soDuong;
do
{
    Console.Write("Nhập số nguyên dương: ");
    soDuong = int.Parse(Console.ReadLine());
}
while (soDuong <= 0);
Console.WriteLine("Bạn đã nhập: " + soDuong);

Console.WriteLine("\nBài 3: Foreach mảng");
int[] numbers = { 5, 12, 8, 3, 19 };
foreach (int num in numbers)
{
    Console.WriteLine(num);
}

Console.WriteLine("\nBài 4: Do-while + break");
int n = 1;
do
{
    if (n % 7 == 0)
    {
        Console.WriteLine("Gặp số chia hết cho 7: " + n);
        break;
    }

    Console.WriteLine(n);
    n++;
}
while (n <= 100);

Console.WriteLine("\nBài 5: Foreach + continue");
int[] arr = { 2, 5, 8, 11, 14, 17, 20 };
foreach (int num in arr)
{
    if (num % 2 != 0)
    {
        continue;
    }

    Console.WriteLine(num);
}

Console.WriteLine("\nBài 6: Tính tổng với continue");
Console.Write("Nhập các số cách nhau bởi dấu cách: ");
string input = Console.ReadLine();
string[] mangSo = input.Split(' ');

int tong = 0;

foreach (string s in mangSo)
{
    int value = int.Parse(s);

    if (value < 0)
    {
        continue;
    }

    tong += value;
}

Console.WriteLine("Tổng các số dương = " + tong);

Console.WriteLine("\nBài 7: Menu lặp lại với do-while");
int choice;
do
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("1. In bảng cửu chương");
    Console.WriteLine("2. Tính tổng từ 1 đến n");
    Console.WriteLine("3. Thoát");

    Console.Write("Chọn: ");
    choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.Write("Nhập số cần in bảng cửu chương: ");
            int bang = int.Parse(Console.ReadLine());

            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine($"{bang} x {j} = {bang * j}");
            }
            break;

        case 2:
            Console.Write("Nhập n: ");
            int soN = int.Parse(Console.ReadLine());

            int tongN = 0;

            for (int j = 1; j <= soN; j++)
            {
                tongN += j;
            }

            Console.WriteLine("Tổng = " + tongN);
            break;

        case 3:
            Console.WriteLine("Thoát chương trình.");
            break;

        default:
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
    }

} while (choice != 3);

Console.WriteLine("\nBài 9: In 10 số nguyên tố đầu tiên");
int dem = 0;
int so = 2;

do
{
    bool laSoNguyenTo = true;

    for (int j = 2; j <= so / 2; j++)
    {
        if (so % j == 0)
        {
            laSoNguyenTo = false;
            break;
        }
    }

    if (laSoNguyenTo)
    {
        Console.WriteLine(so);
        dem++;

        if (dem == 10)
        {
            break;
        }
    }

    so++;

} while (true);

Console.WriteLine("\nBài 10: Foreach tìm và thoát");
string[] students =
{
            "An",
            "Bình",
            "Cường",
            "Dương",
            "Hào",
            "Phương",
            "Giang"
        };

Console.Write("Nhập tên cần tìm: ");
string ten = Console.ReadLine();

bool timThay = false;
int viTri = 0;

foreach (string student in students)
{
    if (student == ten)
    {
        Console.WriteLine("Tìm thấy tại vị trí " + viTri);
        timThay = true;
        break;
    }

    viTri++;
}

if (!timThay)
{
    Console.WriteLine("Không tìm thấy");
}

Console.WriteLine("\nBài 11: Game đoán số với goto");
ChoiLai:
Random rd = new Random();
int secret = rd.Next(1, 101);

int guess;

do
{
    Console.Write("Đoán số từ 1 đến 100: ");
    guess = int.Parse(Console.ReadLine());

    if (guess < secret)
    {
        Console.WriteLine("Số bí mật lớn hơn.");
    }
    else if (guess > secret)
    {
        Console.WriteLine("Số bí mật nhỏ hơn.");
    }
    else
    {
        goto ChucMung;
    }

} while (true);

ChucMung:

Console.WriteLine("Chúc mừng! Bạn đoán đúng.");

Console.Write("Chơi lại? (y/n): ");
string replay = Console.ReadLine();

if (replay == "y" || replay == "Y")
{
    goto ChoiLai;
}

Console.WriteLine("\nBài 12: In tam giác với goto");
Console.Write("Nhập chiều cao n: ");
int height = int.Parse(Console.ReadLine());

int row = 1;
int col = 1;

InSao:

Console.Write("*");

if (col < row)
{
    col++;
    goto InSao;
}

Console.WriteLine();

row++;

if (row <= height)
{
    col = 1;
    goto InSao;
}

Console.WriteLine("\nBài 13: Xử lý mảng phức tạp");
int[] data =
{
            10, -5, 20, 0, 15,
            -8, 25, 30, -3, 40
        };

int tongHopLe = 0;

foreach (int item in data)
{
    if (item < 0)
    {
        continue;
    }

    tongHopLe += item;

    if (item == 25)
    {
        Console.WriteLine("Đã tìm thấy mục tiêu");
        break;
    }

    if (tongHopLe > 100)
    {
        goto KetThuc;
    }
}

KetThuc:
Console.WriteLine("Tổng các số hợp lệ = " + tongHopLe);