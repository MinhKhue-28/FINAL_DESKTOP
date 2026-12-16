using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Configuration;
using FINAL_DESKTOP.Data.EntityFramework;
using Phong = FINAL_DESKTOP.Data.EntityFramework.PhongHoc;

namespace FINAL_DESKTOP.Modules.PhongHoc.Data
{
    internal sealed class LichPhong
    {
        public string MaPhong { get; set; }
        public string MaLop { get; set; }
        public string GiaoVien { get; set; }
        public string TrangThai { get; set; }
        public TimeSpan BatDau { get; set; }
        public TimeSpan KetThuc { get; set; }

        public string KhungGio => HienGio(BatDau) + " – " + HienGio(KetThuc);

        private static string HienGio(TimeSpan gio)
        {
            return gio.ToString(@"hh\:mm");
        }
    }

    internal sealed class PhongHocService
    {
        public List<Phong> LayPhong(string tim)
        {
            using (var db = new QLTTEntities())
                return db.PhongHocs.AsNoTracking()
                    .Where(p => tim == "" || p.MaPhong.Contains(tim) || p.TenPhong.Contains(tim))
                    .OrderBy(p => p.MaPhong).ToList();
        }

        public List<LichPhong> LayLich(DateTime ngay)
        {
            ngay = ngay.Date;
            DateTime ngaySau = ngay.AddDays(1);
            using (var db = new QLTTEntities())
                return db.BuoiHocs.AsNoTracking()
                    .Where(b => b.NgayHoc >= ngay && b.NgayHoc < ngaySau && b.TrangThaiBuoiHoc != "Đã hủy")
                    .OrderBy(b => b.GioBatDau).ThenBy(b => b.GioKetThuc).ThenBy(b => b.MaBuoiHoc)
                    .Select(b => new LichPhong
                    {
                        MaPhong = b.MaPhong,
                        MaLop = b.MaLop,
                        GiaoVien = b.GiaoVien.HoTen,
                        TrangThai = b.TrangThaiBuoiHoc,
                        BatDau = b.GioBatDau,
                        KetThuc = b.GioKetThuc
                    }).ToList();
        }

        public void LuuPhong(Phong duLieu, string maTaiKhoan)
        {
            using (var db = new QLTTEntities())
            using (var giaoDich = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                KiemTraQuyenSua(db, maTaiKhoan);
                if (db.PhongHocs.Any(p => p.TenPhong == duLieu.TenPhong && p.MaPhong != duLieu.MaPhong))
                    throw new InvalidOperationException("Tên phòng đã tồn tại.");

                Phong phong;
                if (duLieu.MaPhong == null)
                {
                    int soLonNhat = 100;
                    foreach (string ma in db.PhongHocs.Select(p => p.MaPhong).ToList())
                        if (ma.StartsWith("P", StringComparison.OrdinalIgnoreCase) &&
                            int.TryParse(ma.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out int so))
                            soLonNhat = Math.Max(soLonNhat, so);
                    if (soLonNhat == int.MaxValue)
                        throw new InvalidOperationException("Không thể sinh thêm mã phòng.");
                    phong = new Phong { MaPhong = "P" + (soLonNhat + 1).ToString("D3", CultureInfo.InvariantCulture) };
                    if (phong.MaPhong.Length > 10)
                        throw new InvalidOperationException("Mã phòng tự sinh vượt giới hạn 10 ký tự.");
                    db.PhongHocs.Add(phong);
                }
                else
                {
                    phong = db.PhongHocs.Find(duLieu.MaPhong);
                    if (phong == null)
                        throw new InvalidOperationException("Phòng này không còn tồn tại.");
                }

                phong.TenPhong = duLieu.TenPhong;
                phong.SucChua = duLieu.SucChua;
                phong.TrangThaiPhong = duLieu.TrangThaiPhong;
                phong.GhiChu = duLieu.GhiChu;
                db.SaveChanges();
                giaoDich.Commit();
            }
        }

        public void GhiNhanBaoTri(BaoTriPhongHoc phieu)
        {
            using (var db = new QLTTEntities())
            {
                KiemTraQuyenSua(db, phieu.MaTaiKhoan);
                if (!db.PhongHocs.Any(p => p.MaPhong == phieu.MaPhong))
                    throw new InvalidOperationException("Phòng này không còn tồn tại.");
            }

            using (var db = new BaoTriContext())
            {
                try
                {
                    db.BaoTris.Add(phieu);
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
                {
                    var sql = ex.GetBaseException() as SqlException;
                    if (sql != null && (sql.Number == 208 || sql.Number == 207))
                        throw new InvalidOperationException("Hãy chạy Database/03_BaoTriPhongHoc.sql trong QLTT trước khi lưu bảo trì.", ex);
                    throw;
                }
            }
        }

        private static void KiemTraQuyenSua(QLTTEntities db, string maTaiKhoan)
        {
            if (!db.TaiKhoans.Any(t => t.MaTaiKhoan == maTaiKhoan && t.TrangThai == "Hoạt động" &&
                (t.MaVaiTro == "KT" || t.MaVaiTro == "AD")))
                throw new InvalidOperationException("Chức năng này dành cho Admin hoặc nhân viên kỹ thuật.");
        }
    }

    internal sealed class BaoTriPhongHoc
    {
        public int MaBaoTri { get; set; }
        public string MaPhong { get; set; }
        public string ThietBi { get; set; }
        public DateTime NgayGhiNhan { get; set; }
        public string MaTaiKhoan { get; set; }
        public string NoiDung { get; set; }
        public string TrangThaiXuLy { get; set; }
    }

    internal sealed class BaoTriContext : DbContext
    {
        static BaoTriContext()
        {
            System.Data.Entity.Database.SetInitializer<BaoTriContext>(null);
        }

        public BaoTriContext() : base(new SqlConnection(new EntityConnectionStringBuilder(
            ConfigurationManager.ConnectionStrings["QLTTEntities"].ConnectionString).ProviderConnectionString), true)
        {
        }

        public DbSet<BaoTriPhongHoc> BaoTris => Set<BaoTriPhongHoc>();

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var bang = modelBuilder.Entity<BaoTriPhongHoc>();
            bang.ToTable("BaoTriPhongHoc", "dbo").HasKey(x => x.MaBaoTri);
            bang.Property(x => x.MaPhong).IsRequired().IsUnicode(false).HasMaxLength(10);
            bang.Property(x => x.MaTaiKhoan).IsRequired().IsUnicode(false).HasMaxLength(10);
            bang.Property(x => x.NgayGhiNhan).HasColumnType("date");
            bang.Property(x => x.ThietBi).IsRequired().HasMaxLength(100);
            bang.Property(x => x.NoiDung).IsRequired().HasMaxLength(500);
            bang.Property(x => x.TrangThaiXuLy).IsRequired().HasMaxLength(30);
        }
    }
}
