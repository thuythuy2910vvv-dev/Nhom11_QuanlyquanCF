# ☕ HỆ THỐNG QUẢN LÝ QUÁN CÀ PHÊ – NHÓM 11

## 1. Giới thiệu dự án

Đề tài: **Xây dựng hệ thống quản lý quán cà phê**

Dự án được thực hiện nhằm xây dựng ứng dụng quản lý quán cà phê trên nền tảng Windows,
hỗ trợ quản lý tài khoản, danh mục đồ uống, bàn, gọi món, nguyên liệu, nhập kho, thanh toán và thống kê doanh thu.

Ứng dụng hướng đến việc hỗ trợ hoạt động quản lý quán cà phê hiệu quả, giảm sai sót trong quá trình vận hành
và đảm bảo dữ liệu được lưu trữ, xử lý thống nhất.

## 2. Công nghệ sử dụng

- Ngôn ngữ lập trình: C#
- Giao diện: Windows Forms (WinForms)
- Cơ sở dữ liệu: Microsoft SQL Server
- Công cụ phát triển: Visual Studio
- Công cụ quản lý mã nguồn: Git & GitHub

## 3. Các chức năng chính

### 3.1. Quản lý tài khoản và phân quyền
- Đăng nhập, đăng xuất.
- Quản lý tài khoản nhân viên.
- Phân quyền theo chức vụ.
- Khóa hoặc mở khóa tài khoản.

### 3.2. Quản lý danh mục
- Quản lý đồ uống.
- Quản lý nhóm đồ uống.
- Quản lý bàn.
- Thêm, sửa, tìm kiếm và cập nhật trạng thái.

### 3.3. Quản lý gọi món
- Hiển thị danh sách bàn và trạng thái bàn.
- Tạo phiếu gọi món.
- Thêm, sửa, xóa món trong phiếu.
- Xác nhận gọi món.
- Chuyển trạng thái bàn.

### 3.4. Quản lý kho
- Quản lý nguyên liệu.
- Quản lý công thức đồ uống.
- Nhập nguyên liệu.
- Theo dõi tồn kho.
- Cảnh báo nguyên liệu sắp hết.

### 3.5. Quản lý hóa đơn và thanh toán
- Tạo và quản lý hóa đơn.
- Tính tổng tiền.
- Xác nhận thanh toán.
- Quản lý trạng thái hóa đơn.

### 3.6. Thống kê
- Thống kê doanh thu theo ngày, ca.
- Thống kê đồ uống bán chạy.
- Thống kê hóa đơn.
- Theo dõi tình trạng nguyên liệu.

## 4. Cấu trúc dự án

```text
Nhom11_QuanlyquanCF/
│
├── QuanLyQuanCafe.sln
│
├── QuanLyQuanCafe/
│   ├── Forms/
│   │   ├── TaiKhoan/
│   │   ├── DanhMuc/
│   │   ├── GoiMon/
│   │   ├── Kho/
│   │   └── ThongKe/
│   │
│   ├── DAL/
│   ├── BLL/
│   ├── Models/
│   ├── Helpers/
│   └── Resources/
│       ├── Images/
│       └── Icons/
│
├── Database/
│   ├── QLQuanCafe.sql
│   ├── DuLieuMau.sql
│   └── README.txt
│
└── README.md
```

## 5. Phân công thành viên
 Thúy - Quản lý bàn, gọi món, tích hợp hệ thống 
 Linh - Quản lý tài khoản, đăng nhập, phân quyền 
 Trang - Quản lý đồ uống, nhóm đồ uống 
 Hiền - Quản lý nguyên liệu, công thức, nhập kho 
 Huệ - Hóa đơn, thanh toán, thống kê 

## 6. Quy định cấu trúc code

Namespace gốc:  Nhom11_QuanLyQuanCafe
Các namespace:

Nhom11_QuanLyQuanCafe.Forms
Nhom11_QuanLyQuanCafe.DAL
Nhom11_QuanLyQuanCafe.BLL
Nhom11_QuanLyQuanCafe.Models
Nhom11_QuanLyQuanCafe.Helpers

Quy tắc đặt tên:

- Form: Frm + tên chức năng (VD: FrmMon)
- DAL: TênChứcNăngDAL (VD: MonDAL)
- BLL: TênChứcNăngBLL (VD: MonBLL)
- Model: tên đối tượng (VD: Mon, Ban, HoaDon)
- Button: btn
- TextBox: txt
- ComboBox: cbo
- DataGridView: dgv

## 7. Hướng dẫn tải dự án

### Clone repository

```bash
git clone https://github.com/thuythuy2910vvv-dev/Nhom11_QuanlyquanCF.git
```

### Mở dự án

1. Clone repository về máy.
2. Mở thư mục dự án.
3. Mở file `QuanLyQuanCafe.sln` bằng Visual Studio.
4. Kiểm tra cấu hình SQL Server.
5. Chạy script tạo cơ sở dữ liệu trong thư mục `Database`.
6. Cấu hình chuỗi kết nối.
7. Build và chạy chương trình.

## 8. Quy định làm việc nhóm với Git

- Mỗi thành viên làm đúng chức năng được phân công.
- Không tự ý đổi tên project, namespace, file dùng chung hoặc cấu trúc thư mục.
- Trước khi code, pull phiên bản mới nhất.
- Commit thường xuyên, đặt tên commit rõ ràng.
- Không tự ý sửa code của thành viên khác khi chưa trao đổi.
- Các thay đổi ảnh hưởng đến database hoặc file dùng chung phải được thống nhất trước.

### Quy trình làm việc

```bash
git pull origin main
```

Sau khi hoàn thành công việc:

```bash
git add .
git commit -m "Mo ta cong viec"
git push origin main
```

## 9. Trạng thái dự án

Dự án đang trong giai đoạn phân tích, thiết kế và xây dựng hệ thống.

Các nội dung sẽ được cập nhật trong quá trình thực hiện:
- Thiết kế cơ sở dữ liệu.
- Giao diện ứng dụng.
- Các chức năng nghiệp vụ.
- Dữ liệu mẫu.
- Hướng dẫn cài đặt và sử dụng.
