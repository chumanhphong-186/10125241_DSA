
````markdown
# Buổi 02 – Danh Sách

Họ tên: Chu Mạnh Phong · MSV: 10125241

## Bài đã làm
Bài 1, 2, 3, 4 , 5

## Cách chạy
```
dotnet run --project Buoi02_DanhSach
```

## Kết quả chạy
```
=== Bài 1 ===
Nhap so nguyen duong n: 4
a[0] = 10
a[1] = 20
a[2] = 30
a[3] = 40
Day ban dau: 10 20 30 40
Nhap so nguyen duong x can chen: 99
Nhap vi tri k (0..4): 2
Day sau khi chen: 10 20 99 30 40

=== Bài 2 ===
Nhap so luong nhan vien n: 3

--- Nhap nhan vien thu 1 ---
Ma nhan vien: NV01
Ho va ten: Nguyen Van A
Nam sinh: 2000
Phong ban: IT
Luong co ban: 10000000
Thuong: 1500000

--- Nhap nhan vien thu 2 ---
Ma nhan vien: NV02
Ho va ten: Tran Thi B
Nam sinh: 1999
Phong ban: Ke toan
Luong co ban: 8000000
Thuong: 1000000

--- Nhap nhan vien thu 3 ---
Ma nhan vien: NV03
Ho va ten: Le Van C
Nam sinh: 2001
Phong ban: IT
Luong co ban: 8000000
Thuong: 2000000

a. Tong thuc linh thang cua cong ty: 30500000

b. Nhan vien co luong co ban thap nhat (8000000):
NV02     | Tran Thi B           | 1999  | Ke toan      | LCB: 8000000   | Thuong: 1000000   | Thuc linh: 9000000
NV03     | Le Van C             | 2001  | IT           | LCB: 8000000   | Thuong: 2000000   | Thuc linh: 10000000

c. So nhan vien co muc thuong >= 1.200.000: 2

d. Danh sach tang dan theo phong ban (trung giam dan theo MaNV):
NV03     | Le Van C             | 2001  | IT           | LCB: 8000000   | Thuong: 2000000   | Thuc linh: 10000000
NV01     | Nguyen Van A         | 2000  | IT           | LCB: 10000000  | Thuong: 1500000   | Thuc linh: 11500000
NV02     | Tran Thi B           | 1999  | Ke toan      | LCB: 8000000   | Thuong: 1000000   | Thuc linh: 9000000

e. Danh sach sau khi tang 5% luong co ban:
NV03     | Le Van C             | 2001  | IT           | LCB: 8400000   | Thuong: 2000000   | Thuc linh: 10400000
NV01     | Nguyen Van A         | 2000  | IT           | LCB: 10500000  | Thuong: 1500000   | Thuc linh: 12000000
NV02     | Tran Thi B           | 1999  | Ke toan      | LCB: 8400000   | Thuong: 1000000   | Thuc linh: 9400000

=== Bài 3 ===
Nhap cap ma tran vuong n (0 < n < 100): 3
a[0,0] = 1
a[0,1] = -5
a[0,2] = 4
a[1,0] = 7
a[1,1] = 3
a[1,2] = 2
a[2,0] = 6
a[2,1] = 0
a[2,2] = 8

Ma tran vua nhap:
1       -5      4
7       3       2
6       0       8

a. Tong tat ca cac phan tu cua ma tran: 26
b. Gia tri duong nho nhat cua ma tran: 1
c. Tong cac phan tu nam tren duong cheo phu: 13
d. Cac phan tu tren duong cheo chinh CO tang dan.

=== Bài 4 ===
Nhap so luong phan tu n: 5
Nhap phan tu nguyen duong thu 1: 15
Nhap phan tu nguyen duong thu 2: 8
Nhap phan tu nguyen duong thu 3: 20
Nhap phan tu nguyen duong thu 4: 8
Nhap phan tu nguyen duong thu 5: 12
Danh sach ban dau: 15 8 20 8 12

a. Nhap gia tri x can dem: 8
So luong phan tu bang 8: 2
b. Phan tu duong nho nhat trong danh sach: 8
c. Nhap gia tri x can xoa dau tien: 8
Danh sach sau khi xoa 8 dau tien: 15 20 8 12

=== Bài 5 ===
Nhap so luong phan tu n: 6
Nhap so nguyen thu 1: -4
Nhap so nguyen thu 2: 7
Nhap so nguyen thu 3: 0
Nhap so nguyen thu 4: 11
Nhap so nguyen thu 5: -2
Nhap so nguyen thu 6: 5
Danh sach l: -4 7 0 11 -2 5

a. Phan tu lon nhat danh sach l: 11
b. Tong cac phan tu cua danh sach l: 17
c. So luong so nguyen to trong danh sach l: 3
d. So am: 2 | So bang 0: 1 | So duong: 3
e. Nhap gia tri x can dem: 7
So luong phan tu bang 7: 1
f. Phan tu duong nho nhat trong danh sach: 5

```
