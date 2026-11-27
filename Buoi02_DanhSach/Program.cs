using System;

class Chuong4
{
    public static void Bai1()
    {
        // a.
        int n;
        do
        {
            Console.Write("Nhap so nguyen duong n: ");
            n = int.Parse(Console.ReadLine());
        } while (n <= 0);

        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            do
            {
                Console.Write($"a[{i}] = ");
                a[i] = int.Parse(Console.ReadLine());
            } while (a[i] <= 0);
        }

        // b. 
        Console.Write("Day ban dau: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write(a[i] + " ");
        }
        Console.WriteLine();

        // c. 
        int x;
        do
        {
            Console.Write("Nhap so nguyen duong x can chen: ");
            x = int.Parse(Console.ReadLine());
        } while (x <= 0);

        Console.Write($"Nhap vi tri k (0..{a.Length}): ");
        int k = int.Parse(Console.ReadLine());

        if (k < 0 || k > a.Length)
        {
            Console.WriteLine("Vi tri k khong hop le!");
        }
        else
        {
            int[] tmp = new int[a.Length + 1];

            for (int i = 0; i < k; i++)
                tmp[i] = a[i];

            tmp[k] = x;

            for (int i = k; i < a.Length; i++)
                tmp[i + 1] = a[i];

            a = tmp;

            Console.Write("Day sau khi chen: ");
            for (int i = 0; i < a.Length; i++)
                Console.Write(a[i] + " ");
            Console.WriteLine();
        }
    }

    //struct
    struct NhanVien
    {
        public string MaNV;
        public string HoTen;
        public int NamSinh;
        public string PhongBan;
        public int LuongCoBan;
        public int Thuong;
        public int ThucLinh;
    }

    public static void Bai2()
    {
        int n;
        do
        {
            Console.Write("Nhap so luong nhan vien n: ");
            n = int.Parse(Console.ReadLine());
        } while (n <= 0);

        NhanVien[] ds = new NhanVien[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\n--- Nhap nhan vien thu {i + 1} ---");
            Console.Write("Ma nhan vien: ");
            ds[i].MaNV = Console.ReadLine();

            Console.Write("Ho va ten: ");
            ds[i].HoTen = Console.ReadLine();

            Console.Write("Nam sinh: ");
            ds[i].NamSinh = int.Parse(Console.ReadLine());

            Console.Write("Phong ban: ");
            ds[i].PhongBan = Console.ReadLine();

            Console.Write("Luong co ban: ");
            ds[i].LuongCoBan = int.Parse(Console.ReadLine());

            Console.Write("Thuong: ");
            ds[i].Thuong = int.Parse(Console.ReadLine());

            ds[i].ThucLinh = ds[i].LuongCoBan + ds[i].Thuong;
        }

        long tongThucLinh = 0;
        for (int i = 0; i < n; i++)
        {
            tongThucLinh += ds[i].ThucLinh;
        }
        Console.WriteLine($"\na. Tong thuc linh thang cua cong ty: {tongThucLinh}");

        int minLuong = ds[0].LuongCoBan;
        for (int i = 1; i < n; i++)
        {
            if (ds[i].LuongCoBan < minLuong)
                minLuong = ds[i].LuongCoBan;
        }
        Console.WriteLine($"\nb. Nhan vien co luong co ban thap nhat ({minLuong}):");
        for (int i = 0; i < n; i++)
        {
            if (ds[i].LuongCoBan == minLuong)
                Console.WriteLine($"{ds[i].MaNV,-8} | {ds[i].HoTen,-20} | {ds[i].NamSinh,-5} | {ds[i].PhongBan,-12} | LCB: {ds[i].LuongCoBan,-9} | Thuong: {ds[i].Thuong,-9} | Thuc linh: {ds[i].ThucLinh}");
        }

        int demThuong = 0;
        for (int i = 0; i < n; i++)
        {
            if (ds[i].Thuong >= 1200000)
                demThuong++;
        }
        Console.WriteLine($"\nc. So nhan vien co muc thuong >= 1.200.000: {demThuong}");

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int cmpPhong = string.Compare(ds[i].PhongBan, ds[j].PhongBan, StringComparison.OrdinalIgnoreCase);
                bool canDoiCho = (cmpPhong > 0) ||
                                 (cmpPhong == 0 && string.Compare(ds[i].MaNV, ds[j].MaNV, StringComparison.OrdinalIgnoreCase) < 0);

                if (canDoiCho)
                {
                    NhanVien temp = ds[i];
                    ds[i] = ds[j];
                    ds[j] = temp;
                }
            }
        }
        Console.WriteLine("\nd. Danh sach tang dan theo phong ban (trung giam dan theo MaNV):");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{ds[i].MaNV,-8} | {ds[i].HoTen,-20} | {ds[i].NamSinh,-5} | {ds[i].PhongBan,-12} | LCB: {ds[i].LuongCoBan,-9} | Thuong: {ds[i].Thuong,-9} | Thuc linh: {ds[i].ThucLinh}");
        }

        for (int i = 0; i < n; i++)
        {
            ds[i].LuongCoBan = (int)(ds[i].LuongCoBan * 1.05);
            ds[i].ThucLinh = ds[i].LuongCoBan + ds[i].Thuong;
        }
        Console.WriteLine("\ne. Danh sach sau khi tang 5% luong co ban:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{ds[i].MaNV,-8} | {ds[i].HoTen,-20} | {ds[i].NamSinh,-5} | {ds[i].PhongBan,-12} | LCB: {ds[i].LuongCoBan,-9} | Thuong: {ds[i].Thuong,-9} | Thuc linh: {ds[i].ThucLinh}");
        }
    }

    public static void Bai3()
    {
        int n;
        do
        {
            Console.Write("Nhap cap ma tran vuong n (0 < n < 100): ");
            n = int.Parse(Console.ReadLine());
        } while (n <= 0 || n >= 100);

        int[,] a = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"a[{i},{j}] = ");
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\nMa tran vua nhap:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(a[i, j] + "\t");
            }
            Console.WriteLine();
        }

        // a.
        int tong = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                tong += a[i, j];
            }
        }
        Console.WriteLine($"\na. Tong tat ca cac phan tu cua ma tran: {tong}");

        // b.
        int minDuong = -1;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (a[i, j] > 0 && (minDuong == -1 || a[i, j] < minDuong))
                {
                    minDuong = a[i, j];
                }
            }
        }
        if (minDuong == -1)
            Console.WriteLine("b. Ma tran khong co gia tri duong!");
        else
            Console.WriteLine($"b. Gia tri duong nho nhat cua ma tran: {minDuong}");

        // c.
        int tongCheoPhu = 0;
        for (int i = 0; i < n; i++)
        {
            tongCheoPhu += a[i, n - 1 - i];
        }
        Console.WriteLine($"c. Tong cac phan tu nam tren duong cheo phu: {tongCheoPhu}");

        // d.
        bool tangDan = true;
        for (int i = 0; i < n - 1; i++)
        {
            if (a[i, i] >= a[i + 1, i + 1])
            {
                tangDan = false;
                break;
            }
        }
        if (tangDan)
            Console.WriteLine("d. Cac phan tu tren duong cheo chinh CO tang dan.");
        else
            Console.WriteLine("d. Cac phan tu tren duong cheo chinh KHONG tang dan.");
    }

    // Node cho danh sach lien ket don (Bai 4 & Bai 5)
    class Node
    {
        public int info;
        public Node link;

        public Node(int x)
        {
            info = x;
            link = null;
        }
    }

    static Node pHead = null;

    public static void Bai4()
    {
        pHead = null;
        int n;
        do
        {
            Console.Write("Nhap so luong phan tu n: ");
            n = int.Parse(Console.ReadLine());
        } while (n <= 0);

        Node pTail = null;
        for (int i = 0; i < n; i++)
        {
            int val;
            do
            {
                Console.Write($"Nhap phan tu nguyen duong thu {i + 1}: ");
                val = int.Parse(Console.ReadLine());
            } while (val <= 0);

            Node newNode = new Node(val);
            if (pHead == null)
            {
                pHead = pTail = newNode;
            }
            else
            {
                pTail.link = newNode;
                pTail = newNode;
            }
        }

        Console.Write("Danh sach ban dau: ");
        for (Node k = pHead; k != null; k = k.link)
        {
            Console.Write(k.info + " ");
        }
        Console.WriteLine();

        // a.
        Console.Write("\na. Nhap gia tri x can dem: ");
        int x = int.Parse(Console.ReadLine());
        int d = 0;
        for (Node k = pHead; k != null; k = k.link)
        {
            if (k.info == x)
                d++;
        }
        Console.WriteLine($"So luong phan tu bang {x}: {d}");

        // b.
        int minduong = int.MaxValue;
        for (Node k = pHead; k != null; k = k.link)
        {
            if (k.info > 0 && k.info < minduong)
                minduong = k.info;
        }
        Console.WriteLine($"b. Phan tu duong nho nhat trong danh sach: {minduong}");

        // c.
        Console.Write("c. Nhap gia tri x can xoa dau tien: ");
        int xXoa = int.Parse(Console.ReadLine());

        Node p = pHead;
        Node t = null;
        while (p != null && p.info != xXoa)
        {
            t = p;
            p = p.link;
        }

        if (p == null)
        {
            Console.WriteLine($"Khong tim thay {xXoa} trong danh sach!");
        }
        else
        {
            if (p == pHead)
                pHead = pHead.link;
            else
                t.link = p.link;

            Console.Write($"Danh sach sau khi xoa {xXoa} dau tien: ");
            for (Node k = pHead; k != null; k = k.link)
            {
                Console.Write(k.info + " ");
            }
            Console.WriteLine();
        }
    }

    static Node l = null;

    static bool KTNT(int x)
    {
        if (x < 2) return false;
        for (int i = 2; i <= Math.Sqrt(x); i++)
        {
            if (x % i == 0) return false;
        }
        return true;
    }

    public static void Bai5()
    {
        l = null;
        int n;
        do
        {
            Console.Write("Nhap so luong phan tu n: ");
            n = int.Parse(Console.ReadLine());
        } while (n <= 0);

        Node pTail = null;
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhap so nguyen thu {i + 1}: ");
            int val = int.Parse(Console.ReadLine());

            Node newNode = new Node(val);
            if (l == null)
            {
                l = pTail = newNode;
            }
            else
            {
                pTail.link = newNode;
                pTail = newNode;
            }
        }

        Console.Write("Danh sach l: ");
        for (Node k = l; k != null; k = k.link)
        {
            Console.Write(k.info + " ");
        }
        Console.WriteLine();

        // a.
        int max = int.MinValue;
        for (Node k = l; k != null; k = k.link)
        {
            if (k.info > max)
                max = k.info;
        }
        Console.WriteLine($"\na. Phan tu lon nhat danh sach l: {max}");

        // b.
        int t = 0;
        for (Node k = l; k != null; k = k.link)
        {
            t += k.info;
        }
        Console.WriteLine($"b. Tong cac phan tu cua danh sach l: {t}");

        // c.
        int demNT = 0;
        for (Node k = l; k != null; k = k.link)
        {
            if (KTNT(k.info))
                demNT++;
        }
        Console.WriteLine($"c. So luong so nguyen to trong danh sach l: {demNT}");

        // d.
        int demAm = 0, demKhong = 0, demDuong = 0;
        for (Node k = l; k != null; k = k.link)
        {
            if (k.info < 0) demAm++;
            else if (k.info == 0) demKhong++;
            else demDuong++;
        }
        Console.WriteLine($"d. So am: {demAm} | So bang 0: {demKhong} | So duong: {demDuong}");

        // e.
        Console.Write("e. Nhap gia tri x can dem: ");
        int x = int.Parse(Console.ReadLine());
        int demX = 0;
        for (Node k = l; k != null; k = k.link)
        {
            if (k.info == x)
                demX++;
        }
        Console.WriteLine($"So luong phan tu bang {x}: {demX}");

        // f.
        int minduong = int.MaxValue;
        for (Node k = l; k != null; k = k.link)
        {
            if (k.info > 0 && k.info < minduong)
                minduong = k.info;
        }
        if (minduong == int.MaxValue)
            Console.WriteLine("f. Danh sach khong co phan tu duong!");
        else
            Console.WriteLine($"f. Phan tu duong nho nhat trong danh sach: {minduong}");
    }
}

class Program
{
    static void Main()
    {
        Chuong4.Bai1();
        Chuong4.Bai2();
        Chuong4.Bai3();
        Chuong4.Bai4();
        Chuong4.Bai5();
        Console.ReadKey();
    }
}