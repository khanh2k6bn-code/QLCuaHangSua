# Phần Mềm Quản Lý Cửa Hàng Sữa Vinamilk (C# Windows Forms — Kiến Trúc 3 Tầng)

Đồ án học phần **Lập trình .NET** — Khoa Điện toán và Công nghệ số Năng lượng, **Trường Đại học Điện lực**.

- **Nhóm sinh viên thực hiện:** Nguyễn Thừa Khánh (`24810310458`), Vũ Đức Dương, Đinh Văn Quang — Lớp **D19CNPM5**
- **Giảng viên hướng dẫn:** ThS. Cấn Đức Hiệp
- **Ngôn ngữ lập trình:** **100% C# (.NET 8.0)**
- **Công nghệ sử dụng:** Windows Forms (WinForms), ADO.NET (`Microsoft.Data.SqlClient`), Microsoft SQL Server, kiến trúc phân lớp 3 tầng **GUI – BUS – DAL – DTO**.

---

## 1. Tính năng nổi bật của hệ thống

1. **Đăng nhập & Phân quyền 3 vai trò (`Admin`, `BanHang`, `Kho`):**
   - Mã hóa mật khẩu một chiều bằng thuật toán **SHA-256** (`TaiKhoanBUS.ComputeSha256`).
   - Tự động ẩn/khóa các phân hệ không thuộc quyền hạn trên `frmMain` (ví dụ `BanHang` không truy cập được Quản lý nhân viên, Nhập kho, Thống kê).
   - Hỗ trợ đổi mật khẩu, cấp tài khoản mới và khóa/mở khóa tài khoản nhân viên.
2. **Quản lý danh mục sản phẩm sữa Vinamilk (`frmSanPham`):**
   - Tìm kiếm nhanh theo mã/tên sản phẩm, lọc theo nhóm sữa (`LoaiSanPham`).
   - Kiểm tra chặt ràng buộc giá bán (`GiaBan > 0`), tự động tổng hợp tổng tồn kho khả dụng từ các lô còn hạn sử dụng.
3. **Quản lý nhập kho & Kiểm soát lô hạn sử dụng (`frmNhapKho`):**
   - Lập phiếu nhập nhiều dòng mặt hàng từ Tổng kho/Nhà cung cấp Vinamilk kèm **Số lô NSX (`SoLoNSX`)**, **Ngày sản xuất**, **Hạn sử dụng**.
   - Tự động chặn các lô vi phạm chính sách nhập kho: `HanSuDung <= NgaySanXuat` hoặc **hạn sử dụng còn dưới 30 ngày**.
   - Lưu dữ liệu đồng bộ trong **SQL Transaction** (`PhieuNhap` + `LoHang` + `ChiTietPhieuNhap`).
4. **Bán hàng POS xuất kho tự động theo nguyên tắc FEFO & Tích điểm (`frmBanHang`):**
   - **FEFO (First Expired, First Out):** Gọi `SP_LayLoHangFEFO` để ưu tiên trừ tồn kho ở lô có hạn sử dụng gần nhất trước; tự động tách trừ qua nhiều lô nếu lô đầu không đủ.
   - Trigger `TRG_TruTonKho_KhiBanHang` kiểm tra tồn kho và tự động rollback nếu vượt tồn.
   - Tra cứu khách hàng thành viên theo SĐT, quy đổi điểm giảm giá (`1 điểm = 1.000 VNĐ`), tự động cộng điểm thưởng (`10.000 VNĐ = 1 điểm`), hỗ trợ **Xem trước & In hóa đơn** (`PrintPreviewDialog`).
5. **Thống kê doanh thu & Cảnh báo lô cận date (`frmThongKe`):**
   - Dashboard tổng quan 4 chỉ số KPI (Doanh thu hôm nay, Số hóa đơn hôm nay, Số mã sản phẩm đang bán, Số lô cận hạn ≤ 30 ngày) kèm phím tắt nhanh `F2–F5`.
   - Biểu đồ cột doanh thu theo từng nhóm sữa và Top sản phẩm bán chạy theo khoảng thời gian.
   - Gọi `SP_CanhBaoLoCanHan` hiển thị bảng cảnh báo phân tầng màu: **tô đỏ nổi bật cho lô ≤ 10 ngày** và **tô vàng cho lô 11–30 ngày**.

---

## 2. Cấu trúc thư mục dự án (Kiến trúc 3 tầng chuẩn DTO – DAL – BUS – GUI)

```text
QLCuaHangSuaVinamilk/
├── BUS/                                # Tầng xử lý nghiệp vụ (Business Logic Layer - C#)
│   ├── BUS.csproj
│   ├── BanHangBUS.cs                   # Thuật toán phân bổ FEFO, tính tiền & tích điểm
│   ├── KhachHangBUS.cs
│   ├── LoaiSanPhamBUS.cs
│   ├── NhaCungCapBUS.cs
│   ├── NhanVienBUS.cs
│   ├── NhapKhoBUS.cs                   # Kiểm tra HSD > NSX, chặn lô cận hạn < 30 ngày
│   ├── SanPhamBUS.cs                   # Kiểm tra ràng buộc GiaBan > 0
│   ├── TaiKhoanBUS.cs                  # Băm SHA-256, xác thực đăng nhập, phân quyền
│   └── ThongKeBUS.cs                   # KPI Dashboard, doanh thu, cảnh báo cận date
├── DAL/                                # Tầng truy cập dữ liệu ADO.NET (Data Access Layer - C#)
│   ├── DAL.csproj
│   ├── DataProvider.cs                 # Microsoft.Data.SqlClient (ExecuteQuery/NonQuery/Scalar)
│   ├── HoaDonDAL.cs                    # Giao dịch lưu HoaDon & ChiTietHoaDon
│   ├── KhachHangDAL.cs
│   ├── LoaiSanPhamDAL.cs
│   ├── LoHangDAL.cs                    # Thực thi SP_LayLoHangFEFO & SP_CanhBaoLoCanHan
│   ├── NhaCungCapDAL.cs
│   ├── NhanVienDAL.cs
│   ├── PhieuNhapDAL.cs                 # Giao dịch lưu PhieuNhap, LoHang & ChiTietPhieuNhap
│   ├── SanPhamDAL.cs
│   ├── TaiKhoanDAL.cs
│   └── ThongKeDAL.cs
├── DTO/                                # Tầng đối tượng truyền dữ liệu (Data Transfer Object - C#)
│   ├── DTO.csproj
│   ├── ChiTietHoaDonDTO.cs
│   ├── ChiTietPhieuNhapDTO.cs
│   ├── HoaDonDTO.cs
│   ├── KhachHangDTO.cs
│   ├── LoaiSanPhamDTO.cs
│   ├── LoHangDTO.cs
│   ├── NhaCungCapDTO.cs
│   ├── NhanVienDTO.cs
│   ├── PhieuNhapDTO.cs
│   ├── SanPhamDTO.cs
│   └── TaiKhoanDTO.cs
├── GUI/                                # Tầng giao diện Windows Forms (.NET 8.0 - C#)
│   ├── GUI.csproj
│   ├── appsettings.json                # Chuỗi kết nối SQL Server
│   ├── Program.cs
│   ├── SessionManager.cs               # Lưu phiên nhân viên & phân quyền hiện tại
│   ├── UiTheme.cs                      # Bộ màu phẳng Vinamilk & tiện ích giao diện
│   ├── frmDangNhap.cs                  # Form Đăng nhập (Enter/Esc, SHA-256)
│   ├── frmMain.cs                      # Form Trang chủ tổng quan (4 KPI, phím tắt F2–F5)
│   ├── frmSanPham.cs                   # Form Quản lý sản phẩm sữa Vinamilk
│   ├── frmNhapKho.cs                   # Form Quản lý nhập kho & khai báo lô HSD
│   ├── frmBanHang.cs                   # Form Bán hàng POS FEFO & in hóa đơn
│   ├── frmThongKe.cs                   # Form Thống kê doanh thu & cảnh báo cận date
│   ├── frmKhachHang.cs                 # Form Quản lý khách hàng thành viên
│   ├── frmNhanVien.cs                  # Form Quản lý nhân viên & tài khoản (Admin)
│   └── frmDoiMatKhau.cs                # Form Đổi mật khẩu
├── Database/
│   └── QLCuaHangSuaVinamilk.sql        # 11 bảng 3NF, Seed Data, SP FEFO, SP Cận hạn & Trigger
├── Images/                             # 6 ảnh giao diện Windows Forms dùng cho README
│   ├── 01-frmDangNhap.png
│   ├── 02-frmMain.png
│   ├── 03-frmSanPham.png
│   ├── 04-frmNhapKho.png
│   ├── 05-frmBanHang.png
│   └── 06-frmThongKe.png
├── .gitattributes                      # Cấu hình GitHub nhận diện 100% ngôn ngữ C#
├── .gitignore
├── QLCuaHangSuaVinamilk.sln            # Tệp Solution mở bằng Visual Studio 2022
└── README.md
```

---

## 3. Thiết kế Cơ sở dữ liệu (11 bảng chuẩn 3NF)

Cơ sở dữ liệu **`QLCuaHangSuaVinamilk`** được chuẩn hóa đạt chuẩn **3NF**, gồm 11 bảng liên kết chặt chẽ:

| STT | Tên bảng | Vai trò & Ràng buộc chính |
| :---: | :--- | :--- |
| 1 | `LoaiSanPham` | Nhóm sản phẩm sữa (`LSP01`–`LSP06`), `TenLoai UNIQUE`. |
| 2 | `SanPham` | Danh mục sản phẩm sữa Vinamilk, `CHECK (GiaBan > 0)`. |
| 3 | `NhaCungCap` | Tổng kho / Chi nhánh phân phối Vinamilk. |
| 4 | `LoHang` | Quản lý từng lô NSX, `CHECK (HanSuDung > NgaySanXuat)`, `CHECK (SoLuongTon >= 0)`. |
| 5 | `NhanVien` | Hồ sơ nhân viên cửa hàng. |
| 6 | `TaiKhoan` | Tài khoản đăng nhập (`MatKhauHash` SHA-256), `Quyen IN ('Admin','BanHang','Kho')`. |
| 7 | `KhachHang` | Khách hàng thành viên tích điểm, `DienThoai UNIQUE`, `DiemTichLuy >= 0`. |
| 8 | `PhieuNhap` | Phiếu nhập kho gắn với nhân viên kho và nhà cung cấp. |
| 9 | `ChiTietPhieuNhap` | Khóa chính kết hợp `(MaPN, MaLo)`, `SoLuongNhap > 0`, `DonGiaNhap > 0`. |
| 10 | `HoaDon` | Hóa đơn bán hàng, hỗ trợ khách lẻ (`MaKH NULL`) và giảm giá đổi điểm. |
| 11 | `ChiTietHoaDon` | Khóa chính kết hợp `(MaHD, MaLo)`, gắn Trigger `TRG_TruTonKho_KhiBanHang`. |

**Stored Procedures & Trigger tích hợp trong `Database/QLCuaHangSuaVinamilk.sql`:**
- `SP_LayLoHangFEFO`: Lấy các lô còn tồn (`SoLuongTon > 0`) và còn hạn sử dụng, sắp xếp tăng dần theo `HanSuDung ASC`.
- `SP_CanhBaoLoCanHan`: Liệt kê các lô còn tồn có số ngày còn lại `<= @SoNgayCanhBao` (mặc định 30 ngày).
- `TRG_TruTonKho_KhiBanHang`: Tự động kiểm tra và trừ `LoHang.SoLuongTon` khi thêm `ChiTietHoaDon`, tự động `ROLLBACK` nếu không đủ tồn kho.

---

## 4. Hướng dẫn cài đặt và chạy dự án

### 4.1. Yêu cầu môi trường
- **Hệ điều hành:** Windows 10 / Windows 11 (64-bit)
- **Visual Studio 2022** (đã cài workload *.NET desktop development*)
- **.NET 8.0 SDK**
- **Microsoft SQL Server 2019 / 2022** (hoặc SQL Server Express / Visual Studio LocalDB) và **SSMS**

### 4.2. Các bước cài đặt và khởi chạy

**Bước 1: Clone hoặc giải nén mã nguồn**
```bash
git clone https://github.com/<ten-tai-khoan>/<ten-repo>.git
cd QLCuaHangSuaVinamilk
```
Sau đó mở tệp **`QLCuaHangSuaVinamilk.sln`** bằng **Visual Studio 2022** và đặt project **`GUI`** làm Startup Project (*chuột phải vào `GUI` → Set as Startup Project*).

**Bước 2: Cấu hình chuỗi kết nối SQL Server**
Mở file **`GUI/appsettings.json`** và cập nhật `Server` cho khớp với máy của bạn:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=QLCuaHangSuaVinamilk;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

- Nếu dùng **SQL Server Express**: đổi `Server=.` thành `Server=.\SQLEXPRESS`
- Nếu dùng **Visual Studio LocalDB**: đổi `Server=.` thành `Server=(localdb)\mssqllocaldb`

**Bước 3: Khởi tạo Cơ sở dữ liệu & Seed Data**
- **Cách 1 (Tự động — Khuyên dùng):** Nhấn **F5** (hoặc nút `▶ Start`) trong Visual Studio 2022. Hệ thống đã tích hợp bộ nạp tự động trong `Program.cs` (thông qua `BUS → DAL`) để tự động kiểm tra và chạy kịch bản `Database/QLCuaHangSuaVinamilk.sql`, tạo cơ sở dữ liệu `QLCuaHangSuaVinamilk`, toàn bộ 11 bảng, Stored Procedures, Trigger và nạp sẵn dữ liệu mẫu Vinamilk.
- **Cách 2 (Thủ công bằng SSMS):** Mở **SQL Server Management Studio (SSMS)**, mở tệp `Database/QLCuaHangSuaVinamilk.sql` và nhấn **Execute (F5)** để khởi tạo cơ sở dữ liệu trước khi chạy phần mềm.

**Bước 4: Chạy ứng dụng Windows Forms**
- Chạy bằng **Visual Studio 2022**: chọn **Build → Rebuild Solution**, sau đó nhấn **F5** để mở màn hình đăng nhập `frmDangNhap`.
- Hoặc chạy bằng **.NET CLI**:
  ```bash
  dotnet run --project GUI
  ```

---

## 5. Tài khoản đăng nhập mặc định (Seed Data)

Tất cả tài khoản mẫu đều có mật khẩu mặc định là **`123456`** (đã băm SHA-256 trong CSDL):

| Vai trò | Họ tên nhân viên | Tên đăng nhập | Mật khẩu | Phân hệ sau đăng nhập |
| :--- | :--- | :--- | :--- | :--- |
| **Quản lý (`Admin`)** | Nguyễn Thừa Khánh | `admin` | `123456` | `frmMain` (Toàn quyền: Dashboard, Sản phẩm, Nhập kho, Bán hàng, Nhân viên, Thống kê) |
| **Bán hàng (`BanHang`)** | Vũ Đức Dương | `banhang` | `123456` | `frmMain` → `frmBanHang` (POS FEFO, Hóa đơn, Tra cứu SP, Khách hàng) |
| **Kho (`Kho`)** | Đinh Văn Quang | `kho` | `123456` | `frmMain` → `frmNhapKho` (Nhập hàng, Quản lý lô & HSD, Cảnh báo cận date) |

---

## 6. Giao diện chạy thực tế của hệ thống

### 6.1. Màn hình Đăng nhập hệ thống (`frmDangNhap`)
Xác thực tài khoản qua SHA-256, kiểm tra trạng thái hoạt động, hỗ trợ phím tắt `Enter` / `Esc` và điều hướng tự động đúng phân quyền theo vai trò (`Admin`, `BanHang`, `Kho`).

![Giao diện Form Đăng nhập hệ thống](Images/01-frmDangNhap.png)

### 6.2. Trang chủ Tổng quan Quản trị (`frmMain`)
Hiển thị thanh điều hướng Sidebar xanh đậm Vinamilk bên trái, 4 chỉ số KPI theo thời gian thực (Doanh thu hôm nay, Số hóa đơn, Số mã sữa đang bán, Số lô hàng cận hạn ≤ 30 ngày), lối tắt tác vụ nhanh (`F2–F5`) và danh sách hóa đơn gần nhất.

![Giao diện Form Trang chủ tổng quan](Images/02-frmMain.png)

### 6.3. Quản lý Sản phẩm sữa Vinamilk (`frmSanPham`)
Hỗ trợ tìm kiếm theo mã/tên sản phẩm, lọc theo nhóm sữa (`LSP01`–`LSP06`), hiển thị quy cách đóng gói, giá bán (`> 0`), tổng tồn kho khả dụng từ các lô còn hạn và trạng thái kinh doanh.

![Giao diện Form Quản lý sản phẩm sữa Vinamilk](Images/03-frmSanPham.png)

### 6.4. Lập phiếu Nhập kho & Khai báo lô Hạn sử dụng (`frmNhapKho`)
Cho phép nhập nhiều dòng sản phẩm từ Tổng kho Vinamilk, khai báo Số lô NSX, Ngày SX, HSD, số lượng, đơn giá nhập và tự động chặn lô cận hạn dưới 30 ngày.

![Giao diện Form Quản lý nhập kho và lô hạn sử dụng](Images/04-frmNhapKho.png)

### 6.5. Bán hàng POS xuất kho tự động theo FEFO & Tích điểm (`frmBanHang`)
Tự động ưu tiên trừ lô có hạn sử dụng gần nhất (FEFO), tra cứu khách hàng thành viên theo SĐT (ví dụ `0912345678`), quy đổi điểm giảm giá và xem trước/in hóa đơn trực tiếp (`PrintPreviewDialog`).

![Giao diện Form Bán hàng và lập hóa đơn](Images/05-frmBanHang.png)

### 6.6. Thống kê Doanh thu & Cảnh báo lô hàng Cận date (`frmThongKe`)
Lọc doanh thu theo khoảng thời gian, hiển thị biểu đồ cột doanh thu theo nhóm sữa, Top sản phẩm bán chạy và bảng cảnh báo lô hàng sắp hết hạn phân tầng màu đỏ (`≤ 10 ngày`) và màu vàng (`11–30 ngày`).

![Giao diện Form Thống kê doanh thu và cảnh báo cận date](Images/06-frmThongKe.png)

---

## 7. Bảng kịch bản kiểm thử chức năng (12 Test Cases)

| Mã TC | Chức năng kiểm thử | Dữ liệu đầu vào / Thao tác | Kết quả mong đợi | Trạng thái |
| :---: | :--- | :--- | :--- | :---: |
| **TC01** | Đăng nhập thành công (`Admin`) | Tài khoản `admin`, mật khẩu `123456` | Mở `frmMain` hiển thị đầy đủ toàn bộ menu | Đạt |
| **TC02** | Đăng nhập sai mật khẩu | Tài khoản `admin`, nhập sai mật khẩu | Báo lỗi sai thông tin, giữ nguyên tại `frmDangNhap` | Đạt |
| **TC03** | Phân quyền nhân viên thu ngân | Đăng nhập tài khoản `banhang` | Mở `frmMain`, tự động ẩn Nhân viên, Nhập kho, Thống kê | Đạt |
| **TC04** | Thêm sản phẩm sữa mới | Nhập đầy đủ mã, tên, loại, ĐVT, `GiaBan > 0` | Lưu vào bảng `SanPham`, hiển thị ngay trên lưới | Đạt |
| **TC05** | Kiểm tra ràng buộc giá bán | Nhập `GiaBan <= 0` khi thêm sản phẩm | Cảnh báo giá bán phải lớn hơn 0, không lưu CSDL | Đạt |
| **TC06** | Nhập kho lô hàng hợp lệ | Lập phiếu với lô có HSD còn 6 tháng, SL = 50 | Lưu `PhieuNhap`, tạo `LoHang`, tồn kho tăng 50 | Đạt |
| **TC07** | Chặn nhập lô sữa cận hạn | Nhập lô mới có HSD chỉ còn 10 ngày (`< 30 ngày`) | Cảnh báo vi phạm chính sách hạn dùng và từ chối lưu | Đạt |
| **TC08** | Bán hàng xuất kho theo FEFO | Bán 2 thùng `SP001` (tồn lô `LO-GF-01` & `LO-GF-02`) | Tự động chọn và trừ tồn lô có HSD sớm hơn trước | Đạt |
| **TC09** | Bán vượt số lượng tồn kho | Nhập số lượng mua lớn hơn tổng tồn các lô còn hạn | Chặn giao dịch / rollback và thông báo hết hàng | Đạt |
| **TC10** | Tích điểm khách thành viên | Lập hóa đơn 550.000đ gắn SĐT `0912345678` | Lưu hóa đơn và tự động cộng thêm 55 điểm tích lũy | Đạt |
| **TC11** | Thống kê doanh thu theo kỳ | Chọn kỳ báo cáo trên `frmThongKe` | Hiển thị đúng tổng doanh thu, số HĐ và biểu đồ cột | Đạt |
| **TC12** | Cảnh báo lô sữa cận hạn | Mở `frmThongKe` khi lô `LO-SC-01` còn ≤ 10 ngày | Lô hàng hiển thị đầu danh sách và được tô đỏ cảnh báo | Đạt |

---

## 8. Hướng dẫn đẩy mã nguồn lên GitHub

Giải nén tệp `.zip`, mở **PowerShell / Git Bash** ngay tại thư mục gốc chứa file `QLCuaHangSuaVinamilk.sln` và chạy:

```bash
git init
git add .
git commit -m "Cap nhat README muc 4 va giao dien phang Vinamilk cho WinForms 3 tang"
git branch -M main
git remote add origin https://github.com/<ten-tai-khoan>/<ten-repo>.git
git push -u origin main
```
