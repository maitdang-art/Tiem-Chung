using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiemChung.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BoDemMa",
                columns: table => new
                {
                    tienTo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    giaTri = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoDemMa", x => x.tienTo);
                });

            migrationBuilder.CreateTable(
                name: "ChuongTrinhTiemChung",
                columns: table => new
                {
                    maChuongTrinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenChuongTrinh = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    loaiChuongTrinh = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mienPhi = table.Column<bool>(type: "boolean", nullable: false),
                    doTuoiTuThang = table.Column<int>(type: "integer", nullable: true),
                    doTuoiDenThang = table.Column<int>(type: "integer", nullable: true),
                    coQuanBanHanh = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    moTa = table.Column<string>(type: "text", nullable: true),
                    trangThai = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuongTrinhTiemChung", x => x.maChuongTrinh);
                });

            migrationBuilder.CreateTable(
                name: "HangSanXuat",
                columns: table => new
                {
                    maHang = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenHang = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    quocGia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangSanXuat", x => x.maHang);
                });

            migrationBuilder.CreateTable(
                name: "NhomBenh",
                columns: table => new
                {
                    maNhomBenh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenNhomBenh = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    moTa = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhomBenh", x => x.maNhomBenh);
                });

            migrationBuilder.CreateTable(
                name: "PhuongXa",
                columns: table => new
                {
                    maPhuongXa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    tenPhuongXa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuongXa", x => x.maPhuongXa);
                });

            migrationBuilder.CreateTable(
                name: "VaiTro",
                columns: table => new
                {
                    maVaiTro = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenVaiTro = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    moTa = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTro", x => x.maVaiTro);
                });

            migrationBuilder.CreateTable(
                name: "Vaccine",
                columns: table => new
                {
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maHang = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maChuongTrinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenVaccine = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    nguonGoc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    doTuoiTu = table.Column<int>(type: "integer", nullable: true),
                    doTuoiDen = table.Column<int>(type: "integer", nullable: true),
                    soMui = table.Column<int>(type: "integer", nullable: false),
                    donViTinh = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    soLieuMoiDonVi = table.Column<int>(type: "integer", nullable: false),
                    lieuLuong = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    duongDung = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    gia = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    chongChiDinh = table.Column<string>(type: "text", nullable: true),
                    moTa = table.Column<string>(type: "text", nullable: true),
                    hinhAnh = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    trangThai = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vaccine", x => x.maVaccine);
                    table.ForeignKey(
                        name: "FK_Vaccine_ChuongTrinhTiemChung_maChuongTrinh",
                        column: x => x.maChuongTrinh,
                        principalTable: "ChuongTrinhTiemChung",
                        principalColumn: "maChuongTrinh",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vaccine_HangSanXuat_maHang",
                        column: x => x.maHang,
                        principalTable: "HangSanXuat",
                        principalColumn: "maHang",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CoSoYTe",
                columns: table => new
                {
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenCoSo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    diaChi = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    maPhuongXa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    soDienThoai = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    gioLamViec = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    trangThai = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoSoYTe", x => x.maCoSo);
                    table.ForeignKey(
                        name: "FK_CoSoYTe_PhuongXa_maPhuongXa",
                        column: x => x.maPhuongXa,
                        principalTable: "PhuongXa",
                        principalColumn: "maPhuongXa",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichTiemChuongTrinh",
                columns: table => new
                {
                    maLichCt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maChuongTrinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    muiThu = table.Column<int>(type: "integer", nullable: false),
                    doTuoiThang = table.Column<int>(type: "integer", nullable: false),
                    batBuoc = table.Column<bool>(type: "boolean", nullable: false),
                    ghiChu = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichTiemChuongTrinh", x => x.maLichCt);
                    table.ForeignKey(
                        name: "FK_LichTiemChuongTrinh_ChuongTrinhTiemChung_maChuongTrinh",
                        column: x => x.maChuongTrinh,
                        principalTable: "ChuongTrinhTiemChung",
                        principalColumn: "maChuongTrinh",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichTiemChuongTrinh_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhacDoTiem",
                columns: table => new
                {
                    maPhacDo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    muiThu = table.Column<int>(type: "integer", nullable: false),
                    khoangCachNgay = table.Column<int>(type: "integer", nullable: false),
                    doTuoiToiThieu = table.Column<int>(type: "integer", nullable: true),
                    ghiChu = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhacDoTiem", x => x.maPhacDo);
                    table.ForeignKey(
                        name: "FK_PhacDoTiem_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VaccineNhomBenh",
                columns: table => new
                {
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNhomBenh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaccineNhomBenh", x => new { x.maVaccine, x.maNhomBenh });
                    table.ForeignKey(
                        name: "FK_VaccineNhomBenh_NhomBenh_maNhomBenh",
                        column: x => x.maNhomBenh,
                        principalTable: "NhomBenh",
                        principalColumn: "maNhomBenh",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VaccineNhomBenh_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KhungGio",
                columns: table => new
                {
                    maKhungGio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ngay = table.Column<DateOnly>(type: "date", nullable: false),
                    gioBatDau = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    gioKetThuc = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    soLuongToiDa = table.Column<int>(type: "integer", nullable: false),
                    soLuongDaDat = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhungGio", x => x.maKhungGio);
                    table.ForeignKey(
                        name: "FK_KhungGio_CoSoYTe_maCoSo",
                        column: x => x.maCoSo,
                        principalTable: "CoSoYTe",
                        principalColumn: "maCoSo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LoVaccine",
                columns: table => new
                {
                    maLo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    soLo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ngaySanXuat = table.Column<DateOnly>(type: "date", nullable: true),
                    hanSuDung = table.Column<DateOnly>(type: "date", nullable: false),
                    ngayNhap = table.Column<DateOnly>(type: "date", nullable: false),
                    nguonCap = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    soLuongNhap = table.Column<int>(type: "integer", nullable: false),
                    soLuongTon = table.Column<int>(type: "integer", nullable: false),
                    donViTinh = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    soLieuMoiDonVi = table.Column<int>(type: "integer", nullable: false),
                    soLieuHuy = table.Column<int>(type: "integer", nullable: false),
                    lyDoHuy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoVaccine", x => x.maLo);
                    table.ForeignKey(
                        name: "FK_LoVaccine_CoSoYTe_maCoSo",
                        column: x => x.maCoSo,
                        principalTable: "CoSoYTe",
                        principalColumn: "maCoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoVaccine_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaiTro = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    hoTen = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    soDienThoai = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    cccd = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    matKhau = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    anhDaiDien = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    trangThai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.maTaiKhoan);
                    table.ForeignKey(
                        name: "FK_TaiKhoan_CoSoYTe_maCoSo",
                        column: x => x.maCoSo,
                        principalTable: "CoSoYTe",
                        principalColumn: "maCoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaiKhoan_VaiTro_maVaiTro",
                        column: x => x.maVaiTro,
                        principalTable: "VaiTro",
                        principalColumn: "maVaiTro",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CauHinhAi",
                columns: table => new
                {
                    maCauHinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiCapNhat = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenCauHinh = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    moHinhAi = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    promptHeThong = table.Column<string>(type: "text", nullable: false),
                    nhietDo = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false),
                    dangSuDung = table.Column<bool>(type: "boolean", nullable: false),
                    ngayCapNhat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHinhAi", x => x.maCauHinh);
                    table.ForeignKey(
                        name: "FK_CauHinhAi_TaiKhoan_maNguoiCapNhat",
                        column: x => x.maNguoiCapNhat,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DotTiemChung",
                columns: table => new
                {
                    maDot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maChuongTrinh = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiTao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenDot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ngayBatDau = table.Column<DateOnly>(type: "date", nullable: false),
                    ngayKetThuc = table.Column<DateOnly>(type: "date", nullable: false),
                    gioBatDau = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    gioKetThuc = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    doTuoiTuThang = table.Column<int>(type: "integer", nullable: true),
                    doTuoiDenThang = table.Column<int>(type: "integer", nullable: true),
                    soLuongToiDa = table.Column<int>(type: "integer", nullable: false),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DotTiemChung", x => x.maDot);
                    table.ForeignKey(
                        name: "FK_DotTiemChung_ChuongTrinhTiemChung_maChuongTrinh",
                        column: x => x.maChuongTrinh,
                        principalTable: "ChuongTrinhTiemChung",
                        principalColumn: "maChuongTrinh",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DotTiemChung_CoSoYTe_maCoSo",
                        column: x => x.maCoSo,
                        principalTable: "CoSoYTe",
                        principalColumn: "maCoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DotTiemChung_TaiKhoan_maNguoiTao",
                        column: x => x.maNguoiTao,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoSoBenhNhan",
                columns: table => new
                {
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    hoTen = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ngaySinh = table.Column<DateOnly>(type: "date", nullable: false),
                    gioiTinh = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    soDinhDanh = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    hoTenNguoiLienHe = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    sdtNguoiLienHe = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    quanHe = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhuongXa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    diaChi = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    tienSuBenh = table.Column<string>(type: "text", nullable: true),
                    diUng = table.Column<string>(type: "text", nullable: true),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    maLienKet = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoBenhNhan", x => x.maHoSo);
                    table.ForeignKey(
                        name: "FK_HoSoBenhNhan_PhuongXa_maPhuongXa",
                        column: x => x.maPhuongXa,
                        principalTable: "PhuongXa",
                        principalColumn: "maPhuongXa",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoBenhNhan_TaiKhoan_maTaiKhoan",
                        column: x => x.maTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                columns: table => new
                {
                    maRefreshToken = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    token = table.Column<string>(type: "text", nullable: false),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ngayHetHan = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    hetHanKhongHoatDong = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.maRefreshToken);
                    table.ForeignKey(
                        name: "FK_RefreshToken_TaiKhoan_maTaiKhoan",
                        column: x => x.maTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaiLieuAi",
                columns: table => new
                {
                    maTaiLieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiTao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tenTaiLieu = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    loaiTaiLieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    duongDanFile = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    trangThai = table.Column<bool>(type: "boolean", nullable: false),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiLieuAi", x => x.maTaiLieu);
                    table.ForeignKey(
                        name: "FK_TaiLieuAi_TaiKhoan_maNguoiTao",
                        column: x => x.maNguoiTao,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "XacThucOtp",
                columns: table => new
                {
                    maOtp = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    loaiOtp = table.Column<int>(type: "integer", nullable: false),
                    daSuDung = table.Column<bool>(type: "boolean", nullable: false),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ngayHetHan = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XacThucOtp", x => x.maOtp);
                    table.ForeignKey(
                        name: "FK_XacThucOtp_TaiKhoan_maTaiKhoan",
                        column: x => x.maTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DotTiemPhuongXa",
                columns: table => new
                {
                    maDot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhuongXa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DotTiemPhuongXa", x => new { x.maDot, x.maPhuongXa });
                    table.ForeignKey(
                        name: "FK_DotTiemPhuongXa_DotTiemChung_maDot",
                        column: x => x.maDot,
                        principalTable: "DotTiemChung",
                        principalColumn: "maDot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DotTiemPhuongXa_PhuongXa_maPhuongXa",
                        column: x => x.maPhuongXa,
                        principalTable: "PhuongXa",
                        principalColumn: "maPhuongXa",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DotTiemVaccine",
                columns: table => new
                {
                    maDot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    soLuongCap = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DotTiemVaccine", x => new { x.maDot, x.maVaccine });
                    table.ForeignKey(
                        name: "FK_DotTiemVaccine_DotTiemChung_maDot",
                        column: x => x.maDot,
                        principalTable: "DotTiemChung",
                        principalColumn: "maDot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DotTiemVaccine_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CuocTroChuyen",
                columns: table => new
                {
                    maCuocTroChuyen = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maNhanVien = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maPhienKhach = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    cheDo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    thoiGianChuyenNhanVien = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ngayCapNhat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuocTroChuyen", x => x.maCuocTroChuyen);
                    table.ForeignKey(
                        name: "FK_CuocTroChuyen_HoSoBenhNhan_maHoSo",
                        column: x => x.maHoSo,
                        principalTable: "HoSoBenhNhan",
                        principalColumn: "maHoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuocTroChuyen_TaiKhoan_maNhanVien",
                        column: x => x.maNhanVien,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuocTroChuyen_TaiKhoan_maTaiKhoan",
                        column: x => x.maTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DanhSachDangKy",
                columns: table => new
                {
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ngayThem = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhSachDangKy", x => new { x.maHoSo, x.maVaccine });
                    table.ForeignKey(
                        name: "FK_DanhSachDangKy_HoSoBenhNhan_maHoSo",
                        column: x => x.maHoSo,
                        principalTable: "HoSoBenhNhan",
                        principalColumn: "maHoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhSachDangKy_TaiKhoan_maTaiKhoan",
                        column: x => x.maTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhSachDangKy_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MoiTiem",
                columns: table => new
                {
                    maMoiTiem = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maDot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiThucHien = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    kenh = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tuDong = table.Column<bool>(type: "boolean", nullable: false),
                    thoiGian = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ghiChu = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MoiTiem", x => x.maMoiTiem);
                    table.ForeignKey(
                        name: "FK_MoiTiem_DotTiemChung_maDot",
                        column: x => x.maDot,
                        principalTable: "DotTiemChung",
                        principalColumn: "maDot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MoiTiem_HoSoBenhNhan_maHoSo",
                        column: x => x.maHoSo,
                        principalTable: "HoSoBenhNhan",
                        principalColumn: "maHoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MoiTiem_TaiKhoan_maNguoiThucHien",
                        column: x => x.maNguoiThucHien,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuDangKy",
                columns: table => new
                {
                    maPhieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maTaiKhoan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maKhungGio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maDot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maNguoiTiepNhan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    soDon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tongTien = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    trangThaiThanhToan = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    lyDo = table.Column<string>(type: "text", nullable: true),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ngayCapNhat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuDangKy", x => x.maPhieu);
                    table.CheckConstraint("CK_PhieuDangKy_KhungGio_Dot", "(\"maKhungGio\" IS NULL) <> (\"maDot\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_PhieuDangKy_CoSoYTe_maCoSo",
                        column: x => x.maCoSo,
                        principalTable: "CoSoYTe",
                        principalColumn: "maCoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuDangKy_DotTiemChung_maDot",
                        column: x => x.maDot,
                        principalTable: "DotTiemChung",
                        principalColumn: "maDot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuDangKy_HoSoBenhNhan_maHoSo",
                        column: x => x.maHoSo,
                        principalTable: "HoSoBenhNhan",
                        principalColumn: "maHoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuDangKy_KhungGio_maKhungGio",
                        column: x => x.maKhungGio,
                        principalTable: "KhungGio",
                        principalColumn: "maKhungGio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuDangKy_TaiKhoan_maNguoiTiepNhan",
                        column: x => x.maNguoiTiepNhan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuDangKy_TaiKhoan_maTaiKhoan",
                        column: x => x.maTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KetQuaGoiYLich",
                columns: table => new
                {
                    maGoiY = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCuocTroChuyen = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    muiThu = table.Column<int>(type: "integer", nullable: false),
                    ngayGoiY = table.Column<DateOnly>(type: "date", nullable: false),
                    giaiThichAi = table.Column<string>(type: "text", nullable: true),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaGoiYLich", x => x.maGoiY);
                    table.ForeignKey(
                        name: "FK_KetQuaGoiYLich_CuocTroChuyen_maCuocTroChuyen",
                        column: x => x.maCuocTroChuyen,
                        principalTable: "CuocTroChuyen",
                        principalColumn: "maCuocTroChuyen",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KetQuaGoiYLich_HoSoBenhNhan_maHoSo",
                        column: x => x.maHoSo,
                        principalTable: "HoSoBenhNhan",
                        principalColumn: "maHoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KetQuaGoiYLich_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TinNhan",
                columns: table => new
                {
                    maTinNhan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maCuocTroChuyen = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiGui = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    loaiNguoiGui = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    noiDung = table.Column<string>(type: "text", nullable: false),
                    daDoc = table.Column<bool>(type: "boolean", nullable: false),
                    thoiGianGui = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinNhan", x => x.maTinNhan);
                    table.ForeignKey(
                        name: "FK_TinNhan_CuocTroChuyen_maCuocTroChuyen",
                        column: x => x.maCuocTroChuyen,
                        principalTable: "CuocTroChuyen",
                        principalColumn: "maCuocTroChuyen",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TinNhan_TaiKhoan_maNguoiGui",
                        column: x => x.maNguoiGui,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietPhieuDangKy",
                columns: table => new
                {
                    maChiTiet = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    muiThu = table.Column<int>(type: "integer", nullable: false),
                    donGia = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietPhieuDangKy", x => x.maChiTiet);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuDangKy_PhieuDangKy_maPhieu",
                        column: x => x.maPhieu,
                        principalTable: "PhieuDangKy",
                        principalColumn: "maPhieu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuDangKy_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoaDon",
                columns: table => new
                {
                    maHoaDon = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiLap = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    soHoaDon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tongTienTruocThue = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    thueSuat = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    tienThue = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    tongThanhToan = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ngayLap = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDon", x => x.maHoaDon);
                    table.ForeignKey(
                        name: "FK_HoaDon_PhieuDangKy_maPhieu",
                        column: x => x.maPhieu,
                        principalTable: "PhieuDangKy",
                        principalColumn: "maPhieu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoaDon_TaiKhoan_maNguoiLap",
                        column: x => x.maNguoiLap,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KhamSangLoc",
                columns: table => new
                {
                    maKham = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maBacSi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    canNang = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    nhietDo = table.Column<decimal>(type: "numeric(4,1)", precision: 4, scale: 1, nullable: false),
                    huyetAp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nhipTim = table.Column<int>(type: "integer", nullable: true),
                    ketQuaKham = table.Column<string>(type: "text", nullable: true),
                    ketLuan = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    camKetTiem = table.Column<bool>(type: "boolean", nullable: false),
                    thoiGianKham = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhamSangLoc", x => x.maKham);
                    table.ForeignKey(
                        name: "FK_KhamSangLoc_PhieuDangKy_maPhieu",
                        column: x => x.maPhieu,
                        principalTable: "PhieuDangKy",
                        principalColumn: "maPhieu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KhamSangLoc_TaiKhoan_maBacSi",
                        column: x => x.maBacSi,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThanhToan",
                columns: table => new
                {
                    maThanhToan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiThu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    phuongThuc = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    soTien = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    maGiaoDich = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    soTienHoan = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    ngayThanhToan = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhToan", x => x.maThanhToan);
                    table.ForeignKey(
                        name: "FK_ThanhToan_PhieuDangKy_maPhieu",
                        column: x => x.maPhieu,
                        principalTable: "PhieuDangKy",
                        principalColumn: "maPhieu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThanhToan_TaiKhoan_maNguoiThu",
                        column: x => x.maNguoiThu,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThongBao",
                columns: table => new
                {
                    maThongBao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiNhan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maPhieu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maDot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    tieuDe = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    noiDung = table.Column<string>(type: "text", nullable: false),
                    loaiThongBao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    kenhGui = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    daDoc = table.Column<bool>(type: "boolean", nullable: false),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongBao", x => x.maThongBao);
                    table.ForeignKey(
                        name: "FK_ThongBao_DotTiemChung_maDot",
                        column: x => x.maDot,
                        principalTable: "DotTiemChung",
                        principalColumn: "maDot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThongBao_PhieuDangKy_maPhieu",
                        column: x => x.maPhieu,
                        principalTable: "PhieuDangKy",
                        principalColumn: "maPhieu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThongBao_TaiKhoan_maNguoiNhan",
                        column: x => x.maNguoiNhan,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuTiem",
                columns: table => new
                {
                    maLichSu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maHoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maChiTiet = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maVaccine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maLo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maDieuDuong = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maCoSo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    muiThu = table.Column<int>(type: "integer", nullable: false),
                    ngayTiem = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    viTriTiem = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ngayHenMuiTiep = table.Column<DateOnly>(type: "date", nullable: true),
                    trangThai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuTiem", x => x.maLichSu);
                    table.ForeignKey(
                        name: "FK_LichSuTiem_ChiTietPhieuDangKy_maChiTiet",
                        column: x => x.maChiTiet,
                        principalTable: "ChiTietPhieuDangKy",
                        principalColumn: "maChiTiet",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuTiem_CoSoYTe_maCoSo",
                        column: x => x.maCoSo,
                        principalTable: "CoSoYTe",
                        principalColumn: "maCoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuTiem_HoSoBenhNhan_maHoSo",
                        column: x => x.maHoSo,
                        principalTable: "HoSoBenhNhan",
                        principalColumn: "maHoSo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuTiem_LoVaccine_maLo",
                        column: x => x.maLo,
                        principalTable: "LoVaccine",
                        principalColumn: "maLo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuTiem_TaiKhoan_maDieuDuong",
                        column: x => x.maDieuDuong,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LichSuTiem_Vaccine_maVaccine",
                        column: x => x.maVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "maVaccine",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhatKyEmail",
                columns: table => new
                {
                    maEmail = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maThongBao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    nguoiNhan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tieuDe = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    noiDung = table.Column<string>(type: "text", nullable: false),
                    loaiEmail = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    uuTien = table.Column<int>(type: "integer", nullable: false),
                    trangThai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    soLanThu = table.Column<int>(type: "integer", nullable: false),
                    loiGanNhat = table.Column<string>(type: "text", nullable: true),
                    ngayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    lanThuCuoi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ngayGui = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKyEmail", x => x.maEmail);
                    table.ForeignKey(
                        name: "FK_NhatKyEmail_ThongBao_maThongBao",
                        column: x => x.maThongBao,
                        principalTable: "ThongBao",
                        principalColumn: "maThongBao",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TheoDoiSauTiem",
                columns: table => new
                {
                    maTheoDoi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maLichSu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    maNguoiTheoDoi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    thoiGianBatDau = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    thoiGianKetThuc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    coPhanUng = table.Column<bool>(type: "boolean", nullable: false),
                    mucDo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    moTaPhanUng = table.Column<string>(type: "text", nullable: true),
                    xuLy = table.Column<string>(type: "text", nullable: true),
                    ketLuan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TheoDoiSauTiem", x => x.maTheoDoi);
                    table.ForeignKey(
                        name: "FK_TheoDoiSauTiem_LichSuTiem_maLichSu",
                        column: x => x.maLichSu,
                        principalTable: "LichSuTiem",
                        principalColumn: "maLichSu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TheoDoiSauTiem_TaiKhoan_maNguoiTheoDoi",
                        column: x => x.maNguoiTheoDoi,
                        principalTable: "TaiKhoan",
                        principalColumn: "maTaiKhoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CauHinhAi_maNguoiCapNhat",
                table: "CauHinhAi",
                column: "maNguoiCapNhat");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuDangKy_maPhieu",
                table: "ChiTietPhieuDangKy",
                column: "maPhieu");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuDangKy_maVaccine",
                table: "ChiTietPhieuDangKy",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_CoSoYTe_maPhuongXa",
                table: "CoSoYTe",
                column: "maPhuongXa");

            migrationBuilder.CreateIndex(
                name: "IX_CuocTroChuyen_maHoSo",
                table: "CuocTroChuyen",
                column: "maHoSo");

            migrationBuilder.CreateIndex(
                name: "IX_CuocTroChuyen_maNhanVien",
                table: "CuocTroChuyen",
                column: "maNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_CuocTroChuyen_maTaiKhoan",
                table: "CuocTroChuyen",
                column: "maTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_DanhSachDangKy_maTaiKhoan",
                table: "DanhSachDangKy",
                column: "maTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_DanhSachDangKy_maVaccine",
                table: "DanhSachDangKy",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_DotTiemChung_maChuongTrinh",
                table: "DotTiemChung",
                column: "maChuongTrinh");

            migrationBuilder.CreateIndex(
                name: "IX_DotTiemChung_maCoSo",
                table: "DotTiemChung",
                column: "maCoSo");

            migrationBuilder.CreateIndex(
                name: "IX_DotTiemChung_maNguoiTao",
                table: "DotTiemChung",
                column: "maNguoiTao");

            migrationBuilder.CreateIndex(
                name: "IX_DotTiemPhuongXa_maPhuongXa",
                table: "DotTiemPhuongXa",
                column: "maPhuongXa");

            migrationBuilder.CreateIndex(
                name: "IX_DotTiemVaccine_maVaccine",
                table: "DotTiemVaccine",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_maNguoiLap",
                table: "HoaDon",
                column: "maNguoiLap");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_maPhieu",
                table: "HoaDon",
                column: "maPhieu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_soHoaDon",
                table: "HoaDon",
                column: "soHoaDon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HoSoBenhNhan_maLienKet",
                table: "HoSoBenhNhan",
                column: "maLienKet",
                unique: true,
                filter: "\"maLienKet\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoBenhNhan_maPhuongXa",
                table: "HoSoBenhNhan",
                column: "maPhuongXa");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoBenhNhan_maTaiKhoan",
                table: "HoSoBenhNhan",
                column: "maTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoBenhNhan_soDinhDanh",
                table: "HoSoBenhNhan",
                column: "soDinhDanh",
                unique: true,
                filter: "\"soDinhDanh\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaGoiYLich_maCuocTroChuyen",
                table: "KetQuaGoiYLich",
                column: "maCuocTroChuyen");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaGoiYLich_maHoSo",
                table: "KetQuaGoiYLich",
                column: "maHoSo");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaGoiYLich_maVaccine",
                table: "KetQuaGoiYLich",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_KhamSangLoc_maBacSi",
                table: "KhamSangLoc",
                column: "maBacSi");

            migrationBuilder.CreateIndex(
                name: "IX_KhamSangLoc_maPhieu",
                table: "KhamSangLoc",
                column: "maPhieu");

            migrationBuilder.CreateIndex(
                name: "IX_KhungGio_maCoSo_ngay",
                table: "KhungGio",
                columns: new[] { "maCoSo", "ngay" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuTiem_maChiTiet",
                table: "LichSuTiem",
                column: "maChiTiet",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LichSuTiem_maCoSo",
                table: "LichSuTiem",
                column: "maCoSo");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuTiem_maDieuDuong",
                table: "LichSuTiem",
                column: "maDieuDuong");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuTiem_maHoSo_maVaccine",
                table: "LichSuTiem",
                columns: new[] { "maHoSo", "maVaccine" });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuTiem_maLo",
                table: "LichSuTiem",
                column: "maLo");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuTiem_maVaccine",
                table: "LichSuTiem",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_LichTiemChuongTrinh_maChuongTrinh",
                table: "LichTiemChuongTrinh",
                column: "maChuongTrinh");

            migrationBuilder.CreateIndex(
                name: "IX_LichTiemChuongTrinh_maVaccine",
                table: "LichTiemChuongTrinh",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_LoVaccine_maCoSo",
                table: "LoVaccine",
                column: "maCoSo");

            migrationBuilder.CreateIndex(
                name: "IX_LoVaccine_maVaccine_soLo",
                table: "LoVaccine",
                columns: new[] { "maVaccine", "soLo" });

            migrationBuilder.CreateIndex(
                name: "IX_MoiTiem_maDot_maHoSo",
                table: "MoiTiem",
                columns: new[] { "maDot", "maHoSo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MoiTiem_maHoSo",
                table: "MoiTiem",
                column: "maHoSo");

            migrationBuilder.CreateIndex(
                name: "IX_MoiTiem_maNguoiThucHien",
                table: "MoiTiem",
                column: "maNguoiThucHien");

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyEmail_maThongBao",
                table: "NhatKyEmail",
                column: "maThongBao");

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyEmail_trangThai_uuTien",
                table: "NhatKyEmail",
                columns: new[] { "trangThai", "uuTien" });

            migrationBuilder.CreateIndex(
                name: "IX_PhacDoTiem_maVaccine",
                table: "PhacDoTiem",
                column: "maVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_maCoSo",
                table: "PhieuDangKy",
                column: "maCoSo");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_maDot",
                table: "PhieuDangKy",
                column: "maDot");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_maHoSo",
                table: "PhieuDangKy",
                column: "maHoSo");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_maKhungGio",
                table: "PhieuDangKy",
                column: "maKhungGio");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_maNguoiTiepNhan",
                table: "PhieuDangKy",
                column: "maNguoiTiepNhan");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_maTaiKhoan",
                table: "PhieuDangKy",
                column: "maTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDangKy_soDon",
                table: "PhieuDangKy",
                column: "soDon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_maTaiKhoan",
                table: "RefreshToken",
                column: "maTaiKhoan");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_token",
                table: "RefreshToken",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_email",
                table: "TaiKhoan",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_maCoSo",
                table: "TaiKhoan",
                column: "maCoSo");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_maVaiTro",
                table: "TaiKhoan",
                column: "maVaiTro");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_soDienThoai",
                table: "TaiKhoan",
                column: "soDienThoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiLieuAi_maNguoiTao",
                table: "TaiLieuAi",
                column: "maNguoiTao");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToan_maNguoiThu",
                table: "ThanhToan",
                column: "maNguoiThu");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhToan_maPhieu",
                table: "ThanhToan",
                column: "maPhieu");

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiSauTiem_maLichSu",
                table: "TheoDoiSauTiem",
                column: "maLichSu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TheoDoiSauTiem_maNguoiTheoDoi",
                table: "TheoDoiSauTiem",
                column: "maNguoiTheoDoi");

            migrationBuilder.CreateIndex(
                name: "IX_ThongBao_maDot",
                table: "ThongBao",
                column: "maDot");

            migrationBuilder.CreateIndex(
                name: "IX_ThongBao_maNguoiNhan_daDoc",
                table: "ThongBao",
                columns: new[] { "maNguoiNhan", "daDoc" });

            migrationBuilder.CreateIndex(
                name: "IX_ThongBao_maPhieu",
                table: "ThongBao",
                column: "maPhieu");

            migrationBuilder.CreateIndex(
                name: "IX_TinNhan_maCuocTroChuyen_thoiGianGui",
                table: "TinNhan",
                columns: new[] { "maCuocTroChuyen", "thoiGianGui" });

            migrationBuilder.CreateIndex(
                name: "IX_TinNhan_maNguoiGui",
                table: "TinNhan",
                column: "maNguoiGui");

            migrationBuilder.CreateIndex(
                name: "IX_Vaccine_maChuongTrinh",
                table: "Vaccine",
                column: "maChuongTrinh");

            migrationBuilder.CreateIndex(
                name: "IX_Vaccine_maHang",
                table: "Vaccine",
                column: "maHang");

            migrationBuilder.CreateIndex(
                name: "IX_VaccineNhomBenh_maNhomBenh",
                table: "VaccineNhomBenh",
                column: "maNhomBenh");

            migrationBuilder.CreateIndex(
                name: "IX_VaiTro_tenVaiTro",
                table: "VaiTro",
                column: "tenVaiTro",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XacThucOtp_maTaiKhoan",
                table: "XacThucOtp",
                column: "maTaiKhoan");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BoDemMa");

            migrationBuilder.DropTable(
                name: "CauHinhAi");

            migrationBuilder.DropTable(
                name: "DanhSachDangKy");

            migrationBuilder.DropTable(
                name: "DotTiemPhuongXa");

            migrationBuilder.DropTable(
                name: "DotTiemVaccine");

            migrationBuilder.DropTable(
                name: "HoaDon");

            migrationBuilder.DropTable(
                name: "KetQuaGoiYLich");

            migrationBuilder.DropTable(
                name: "KhamSangLoc");

            migrationBuilder.DropTable(
                name: "LichTiemChuongTrinh");

            migrationBuilder.DropTable(
                name: "MoiTiem");

            migrationBuilder.DropTable(
                name: "NhatKyEmail");

            migrationBuilder.DropTable(
                name: "PhacDoTiem");

            migrationBuilder.DropTable(
                name: "RefreshToken");

            migrationBuilder.DropTable(
                name: "TaiLieuAi");

            migrationBuilder.DropTable(
                name: "ThanhToan");

            migrationBuilder.DropTable(
                name: "TheoDoiSauTiem");

            migrationBuilder.DropTable(
                name: "TinNhan");

            migrationBuilder.DropTable(
                name: "VaccineNhomBenh");

            migrationBuilder.DropTable(
                name: "XacThucOtp");

            migrationBuilder.DropTable(
                name: "ThongBao");

            migrationBuilder.DropTable(
                name: "LichSuTiem");

            migrationBuilder.DropTable(
                name: "CuocTroChuyen");

            migrationBuilder.DropTable(
                name: "NhomBenh");

            migrationBuilder.DropTable(
                name: "ChiTietPhieuDangKy");

            migrationBuilder.DropTable(
                name: "LoVaccine");

            migrationBuilder.DropTable(
                name: "PhieuDangKy");

            migrationBuilder.DropTable(
                name: "Vaccine");

            migrationBuilder.DropTable(
                name: "DotTiemChung");

            migrationBuilder.DropTable(
                name: "HoSoBenhNhan");

            migrationBuilder.DropTable(
                name: "KhungGio");

            migrationBuilder.DropTable(
                name: "HangSanXuat");

            migrationBuilder.DropTable(
                name: "ChuongTrinhTiemChung");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "CoSoYTe");

            migrationBuilder.DropTable(
                name: "VaiTro");

            migrationBuilder.DropTable(
                name: "PhuongXa");
        }
    }
}
