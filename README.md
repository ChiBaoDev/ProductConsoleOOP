* Class là bản thiết kế (khuôn mẫu) để tạo ra các đối tượng.
* Trong class sẽ định nghĩa các thuộc tính (property) và  hành động (method) .
* Object là một đối tượng được tạo ra từ class bằng từ khóa `new`.
* Object chứa dữ liệu cụ thể và có thể sử dụng các phương thức của class.

# Product Console OOP

Mini project quản lý sản phẩm bằng C# Console, áp dụng các kiến thức OOP và CRUD in-memory.

---

# Mục tiêu

- Làm quen với lập trình hướng đối tượng (OOP).
- Quản lý dữ liệu bằng List<Product></product>.
- Thực hiện CRUD trên bộ nhớ.
- Áp dụng Interface và Service Layer.
- Tổ chức project theo cấu trúc nhiều thư mục.
- Thực hành Git và README.

# Chức năng

- Thêm sản phẩm
- Hiển thị danh sách sản phẩm
- Tìm kiếm sản phẩm theo tên
- Cập nhật giá hoặc số lượng
- Xóa sản phẩm
- Lọc sản phẩm tồn kho thấp
- Thống kê tổng giá trị kho

# Kiến thức áp dụng

## OOP

- Class
- Object
- Constructor
- Property
- Encapsulation
- Method
- Override ToString()

## Collection

- List<T></t>

## OOP nâng cao

- Interface
- Service Layer
- Dependency
- Single Responsibility Principle

## Clean Code

- Validate Model
- Naming Convention
- Folder Structure
- Menu Helper

---

# Cấu trúc thư mục

```
OOP-Day01
│
├── Models
│   └── Product.cs
│
├── Interfaces
│   └── IProductService.cs
│
├── Services
│   └── ProductService.cs
│
├── Helpers
│   └── MenuHelper.cs
│
├── Program.cs
│
└── README.md
```

---

# Luồng chương trình

```
Program

↓

Menu

↓

IProductService

↓

ProductService

↓

List<Product>
```

Program chỉ hiển thị menu và nhận dữ liệu.

ProductService xử lý toàn bộ nghiệp vụ.

# Menu

```
===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
0. Exit
```

---

# Mô tả chức năng

## Add Product

- Nhập Id
- Nhập Name
- Nhập Price
- Nhập Quantity
- Validate dữ liệu
- Thêm vào danh sách

## View Products

Hiển thị toàn bộ sản phẩm trong hệ thống.

Ví dụ:

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. Exit
   Choose: 2
   Id: 1, Name: laptop, Price: 1000, Quantity: 5
   Id: 2, Name: Mouse, Price: 12, Quantity: 10

Press Enter to continue...

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. Exit
   Choose: 3
   Enter product name: laptop
   Id: 1, Name: laptop, Price: 1000, Quantity: 5

Press Enter to continue...

## Find Product

Tìm kiếm theo tên.

Không phân biệt chữ hoa chữ thường.

Ví dụ:

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. Exit
   Choose: 3
   Enter product name: laptop
   Id: 1, Name: laptop, Price: 1000, Quantity: 5

Press Enter to continue...

## Update Product

- Tìm theo Id
- Cập nhật Price hoặc Quantity
- 

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. ExitChoose: 4Enter Product Id: 1
9. Update Price
10. Update Quantity
    Choose: 1
    New Price: 2000
    Updated successfully.

## Delete Product

- Nhập Id
- Kiểm tra tồn tại
- Xóa khỏi danh sách
- 

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. Exit
   Choose: 5
   Enter Product Id: 1
   Deleted successfully.

## Low Stock

Hiển thị các sản phẩm có số lượng nhỏ hơn giá trị nhập vào.

Ví dụ

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. Exit
   Choose: 6
   Enter stock limit: 6
   Id: 1, Name: laptop, Price: 2000, Quantity: 5

Press Enter to continue...

## Inventory Statistics

Thống kê tổng giá trị kho.

Công thức

```
Price × Quantity
```

Ví dụ

===== PRODUCT MANAGEMENT =====

1. Add Product
2. View Products
3. Find Product By Name
4. Update Product
5. Delete Product
6. Low Stock Products
7. Total Inventory Value
8. ExitChoose: 7Total Inventory Value: $10,120.00
9. 

# Validate

Chương trình kiểm tra

- Id > 0
- Name không rỗng
- Price > 0
- Quantity >= 0
- Không trùng Id

---

# Công nghệ sử dụng

- C#
- .NET Console
- Visual Studio Code
- Git
- GitHub

---

# Cách chạy

Restore package

```bash
dotnet restore
```

Run project

```bash
dotnet run
```

---

# Demo Flow

```
Start Program

↓

Add Product

↓

View Products

↓

Search Product

↓

Update Product

↓

Delete Product

↓

Low Stock

↓

Inventory Statistics

↓

Exit
```

---

# Repository

ProductConsoleOOP
