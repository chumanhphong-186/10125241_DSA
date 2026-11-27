using System;
using System.Collections.Generic;

class Chuong5
{
    public static void Bai1()
    {
        Console.Write("Nhap bieu thuc toan hoc: ");
        string expr = Console.ReadLine();

        Stack<char> st = new Stack<char>();
        bool hopLe = true;

        for (int i = 0; i < expr.Length; i++)
        {
            char c = expr[i];
            if (c == '(' || c == '[' || c == '{')
            {
                st.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (st.Count == 0)
                {
                    hopLe = false;
                    break;
                }

                char top = st.Pop();
                if ((c == ')' && top != '(') ||
                    (c == ']' && top != '[') ||
                    (c == '}' && top != '{'))
                {
                    hopLe = false;
                    break;
                }
            }
        }

        if (hopLe && st.Count == 0)
            Console.WriteLine("Bieu thuc HOP LE.");
        else
            Console.WriteLine("Bieu thuc KHONG HOP LE.");
    }

    public static void Bai2()
    {
        Stack<string> backStack = new Stack<string>();
        Stack<string> forwardStack = new Stack<string>();
        string currentPage = "Trang chu";
        int chon;

        do
        {
            Console.WriteLine($"\nTrang hien tai: {currentPage}");
            Console.WriteLine("1. Truy cap trang moi");
            Console.WriteLine("2. Quay lai (Back)");
            Console.WriteLine("3. Chuyen tiep (Forward)");
            Console.WriteLine("0. Thoat Bai 2");
            Console.Write("Chon thao tac: ");
            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    Console.Write("Nhap dia chi trang web: ");
                    string url = Console.ReadLine();
                    backStack.Push(currentPage);
                    currentPage = url;
                    forwardStack.Clear();
                    break;
                case 2:
                    if (backStack.Count == 0)
                        Console.WriteLine("Khong co trang truoc do de Back!");
                    else
                    {
                        forwardStack.Push(currentPage);
                        currentPage = backStack.Pop();
                    }
                    break;
                case 3:
                    if (forwardStack.Count == 0)
                        Console.WriteLine("Khong co trang tiep theo de Forward!");
                    else
                    {
                        backStack.Push(currentPage);
                        currentPage = forwardStack.Pop();
                    }
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        } while (chon != 0);
    }

    public static void Bai3()
    {
        Stack<string> callStack = new Stack<string>();
        callStack.Push("Main()");
        int chon;

        do
        {
            Console.Write("\nCall Stack (dinh -> day): ");
            if (callStack.Count == 0)
                Console.Write("Rong");
            else
            {
                foreach (string frame in callStack)
                    Console.Write(frame + " ");
            }
            Console.WriteLine();

            Console.WriteLine("1. Goi ham moi (Call)");
            Console.WriteLine("2. Ket thuc ham hien tai (Return)");
            Console.WriteLine("0. Thoat Bai 3");
            Console.Write("Chon thao tac: ");
            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    Console.Write("Nhap ten ham va tham so (vd: TinhTong(3, 5)): ");
                    string func = Console.ReadLine();
                    callStack.Push(func);
                    Console.WriteLine($"Da day khung ngan xep {func} vao Stack.");
                    break;
                case 2:
                    if (callStack.Count == 0)
                        Console.WriteLine("Call Stack dang rong!");
                    else
                    {
                        string finished = callStack.Pop();
                        Console.WriteLine($"Ham {finished} da thuc thi xong va tra ve.");
                    }
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        } while (chon != 0);
    }

    public static void Bai4()
    {
        Queue<string> printQueue = new Queue<string>();
        int chon;

        do
        {
            Console.WriteLine("\n1. Them yeu cau in (Enqueue)");
            Console.WriteLine("2. Xu ly in tai lieu dau hang doi (Dequeue)");
            Console.WriteLine("3. Xem danh sach cho in");
            Console.WriteLine("0. Thoat Bai 4");
            Console.Write("Chon thao tac: ");
            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    Console.Write("Nhap ten tai lieu can in: ");
                    string doc = Console.ReadLine();
                    printQueue.Enqueue(doc);
                    Console.WriteLine($"Da them '{doc}' vao hang doi in.");
                    break;
                case 2:
                    if (printQueue.Count == 0)
                        Console.WriteLine("Hang doi in dang trong!");
                    else
                        Console.WriteLine($"Dang in tai lieu: {printQueue.Dequeue()}");
                    break;
                case 3:
                    Console.Write("Hang doi in (dau -> cuoi): ");
                    if (printQueue.Count == 0)
                        Console.Write("Trong");
                    else
                    {
                        foreach (string item in printQueue)
                            Console.Write(item + " ");
                    }
                    Console.WriteLine();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        } while (chon != 0);
    }

    public static void Bai5()
    {
        Queue<string> packetQueue = new Queue<string>();
        int chon;

        do
        {
            Console.WriteLine("\n1. Gui goi tin vao mang (Enqueue)");
            Console.WriteLine("2. Xu ly goi tin theo thu tu den (Dequeue)");
            Console.WriteLine("3. Xem cac goi tin dang cho");
            Console.WriteLine("0. Thoat Bai 5");
            Console.Write("Chon thao tac: ");
            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    Console.Write("Nhap noi dung goi tin (Data Packet): ");
                    string packet = Console.ReadLine();
                    packetQueue.Enqueue(packet);
                    Console.WriteLine($"Da dua goi tin '{packet}' vao hang doi truyen.");
                    break;
                case 2:
                    if (packetQueue.Count == 0)
                        Console.WriteLine("Duong truyen khong co goi tin nao!");
                    else
                    {
                        string received = packetQueue.Dequeue();
                        Console.WriteLine($"Da xu ly goi tin: '{received}' (Do tre: 12ms - Trang thai: Thanh cong)");
                    }
                    break;
                case 3:
                    Console.Write("Cac goi tin trong hang doi (dau -> cuoi): ");
                    if (packetQueue.Count == 0)
                        Console.Write("Trong");
                    else
                    {
                        foreach (string p in packetQueue)
                            Console.Write($"[{p}] ");
                    }
                    Console.WriteLine();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        } while (chon != 0);
    }
}

class Program
{
    static void Main()
    {
        Chuong5.Bai1();
        Chuong5.Bai2();
        Chuong5.Bai3();
        Chuong5.Bai4();
        Chuong5.Bai5();
        Console.ReadKey();
    }
}