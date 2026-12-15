using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Add("/Views/adminView/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/adminView/{0}.cshtml");
    
    options.ViewLocationFormats.Add("/Views/userView/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/userView/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/userView/taikhoan/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/userView/giohang/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/userView/donhang/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/userView/tintuc/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/userView/lienhe/{0}.cshtml"); 
    
    options.ViewLocationFormats.Add("/Views/adminView/donhang/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/khachhang/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/thongke/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/nhomsanpham/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/sanpham/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/nhanvien/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/tintuc/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/slider/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/lienhe/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/taikhoan/{0}.cshtml"); 
    options.ViewLocationFormats.Add("/Views/adminView/chat/{0}.cshtml"); 
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseResponseCompression();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        var path = ctx.Context.Request.Path.Value ?? "";
        if (path.StartsWith("/images/", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=604800");
        }
        else
        {
            ctx.Context.Response.Headers.Append("Cache-Control", "no-cache");
        }
    }
});
app.UseRouting();

app.UseSession();
app.UseAuthorization();

// ================= USER ROUTES =================
app.MapControllerRoute(
    name: "user_home",
    pattern: "",
    defaults: new { controller = "trangChuUser", action = "Index" });

app.MapControllerRoute(
    name: "dang-nhap",
    pattern: "dang-nhap",
    defaults: new { controller = "taiKhoanUser", action = "DangNhap" });

app.MapControllerRoute(
    name: "dang-ky",
    pattern: "dang-ky",
    defaults: new { controller = "taiKhoanUser", action = "DangKy" });

app.MapControllerRoute(
    name: "dang-xuat",
    pattern: "dang-xuat",
    defaults: new { controller = "taiKhoanUser", action = "DangXuat" });

app.MapControllerRoute(
    name: "tai-khoan",
    pattern: "tai-khoan",
    defaults: new { controller = "capNhapThongTinUser", action = "Index" });


app.MapControllerRoute(
    name: "chi-tiet-don-hang",
    pattern: "tai-khoan/chi-tiet-don-hang/{id}",
    defaults: new { controller = "chiTietDonHang", action = "Index" });

app.MapControllerRoute(
    name: "gio-hang",
    pattern: "gio-hang",
    defaults: new { controller = "gioHangUser", action = "Index" });

app.MapControllerRoute(
    name: "them-gio-hang",
    pattern: "gio-hang/them",
    defaults: new { controller = "gioHangUser", action = "Them" });

app.MapControllerRoute(
    name: "cap-nhat-so-luong",
    pattern: "gio-hang/capnhatsoluong",
    defaults: new { controller = "gioHangUser", action = "CapNhatSoLuong" });

app.MapControllerRoute(
    name: "xoa-gio-hang",
    pattern: "gio-hang/xoa",
    defaults: new { controller = "gioHangUser", action = "Xoa" });

app.MapControllerRoute(
    name: "xoa-tat-ca-gio-hang",
    pattern: "gio-hang/xoatatca",
    defaults: new { controller = "gioHangUser", action = "XoaTatCa" });

app.MapControllerRoute(
    name: "thanh-toan",
    pattern: "thanh-toan",
    defaults: new { controller = "thanhToanUser", action = "Index" });

app.MapControllerRoute(
    name: "dat-hang",
    pattern: "thanh-toan/dat-hang",
    defaults: new { controller = "thanhToanUser", action = "DatHang" });

app.MapControllerRoute(
    name: "don-hang",
    pattern: "don-hang",
    defaults: new { controller = "donHangUser", action = "Index" });

app.MapControllerRoute(
    name: "huy-don-hang",
    pattern: "don-hang/huydonhang",
    defaults: new { controller = "donHangUser", action = "HuyDonHang" });

app.MapControllerRoute(
    name: "tin-tuc",
    pattern: "tin-tuc",
    defaults: new { controller = "tinTucUser", action = "Index" });

app.MapControllerRoute(
    name: "chi-tiet-tin-tuc",
    pattern: "tin-tuc/chi-tiet/{id}",
    defaults: new { controller = "tinTucUser", action = "ChiTiet" });

app.MapControllerRoute(
    name: "san-pham",
    pattern: "san-pham",
    defaults: new { controller = "sanPhamUser", action = "Index" });

app.MapControllerRoute(
    name: "chi-tiet-san-pham",
    pattern: "chi-tiet-san-pham/{id}",
    defaults: new { controller = "chiTietSanPham", action = "Index" });

app.MapControllerRoute(
    name: "api-chi-tiet-san-pham",
    pattern: "chi-tiet-san-pham/api/{id}",
    defaults: new { controller = "chiTietSanPham", action = "GetThongTinSanPham" });

app.MapControllerRoute(
    name: "lien-he",
    pattern: "lien-he",
    defaults: new { controller = "lienHeUser", action = "Index" });

app.MapControllerRoute(
    name: "chat-user",
    pattern: "chat",
    defaults: new { controller = "chatUser", action = "Index" });

app.MapControllerRoute(
    name: "chat-user-send",
    pattern: "chat/Send",
    defaults: new { controller = "chatUser", action = "Send" });


// ================= ADMIN ROUTES =================
app.MapControllerRoute(
    name: "admin_login",
    pattern: "admin/dang-nhap-admin",
    defaults: new { controller = "taiKhoanAdmin", action = "DangNhapAdmin" });

app.MapControllerRoute(
    name: "admin_logout",
    pattern: "admin/dang-xuat",
    defaults: new { controller = "taiKhoanAdmin", action = "DangXuat" });

app.MapControllerRoute(
    name: "admin_tai_khoan",
    pattern: "admin/taiKhoanAdmin",
    defaults: new { controller = "taiKhoanAdmin", action = "Index" });

app.MapControllerRoute(
    name: "admin_home",
    pattern: "admin",
    defaults: new { controller = "trangChuAdmin", action = "Index" });

app.MapControllerRoute(
    name: "admin_thong_ke",
    pattern: "admin/thongKeAdmin",
    defaults: new { controller = "thongKeAdmin", action = "Index" });

app.MapControllerRoute(
    name: "admin_don_hang",
    pattern: "admin/donHangAdmin",
    defaults: new { controller = "donHangAdmin", action = "Index" });

app.MapControllerRoute(
    name: "admin_cap_nhat_trang_thai",
    pattern: "admin/donHangAdmin/CapNhatTrangThai",
    defaults: new { controller = "donHangAdmin", action = "CapNhatTrangThai" });

app.MapControllerRoute(
    name: "admin_khach_hang",
    pattern: "admin/khachhang",
    defaults: new { controller = "khachHangAdmin", action = "Index" });

app.MapControllerRoute(
    name: "admin_get_don_hangs",
    pattern: "admin/khachHangAdmin/GetDonHangsByUser",
    defaults: new { controller = "khachHangAdmin", action = "GetDonHangsByUser" });

app.MapControllerRoute(
    name: "admin_tin_tuc",
    pattern: "admin/tinTucAdmin",
    defaults: new { controller = "tinTucAdmin", action = "Index" });

app.MapControllerRoute(
    name: "admin_lien_he",
    pattern: "admin/lienHeAdmin",
    defaults: new { controller = "lienHeAdmin", action = "Index" });

app.MapControllerRoute(
    name: "chat-admin",
    pattern: "admin/chat",
    defaults: new { controller = "chatAdmin", action = "Index" });

app.MapControllerRoute(
    name: "chat-admin-send",
    pattern: "admin/chat/Send",
    defaults: new { controller = "chatAdmin", action = "Send" });

app.MapControllerRoute(
    name: "admin_area",
    pattern: "admin/{controller}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=trangChuUser}/{action=Index}/{id?}");

app.Run();