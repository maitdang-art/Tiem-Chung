# Sinh entity C# + cấu hình EF Core từ ERD StarUML (.mdj).
# Dùng: python sinh_entity.py <erd.mdj> <mo_ta_co_so_du_lieu.md> <thư mục backend>  (project nằm trong <backend>/src)
# Chạy lại mỗi khi sửa ERD, rồi tạo migration mới.
import json, os, re, sys

MDJ, MD, BACKEND = sys.argv[1:4]
SRC = os.path.join(BACKEND, "src")
NS = "TiemChung"
NL = chr(10)  # luôn ghi xuống dòng LF (repo chuẩn hóa LF), kể cả trên Windows
d = json.load(open(MDJ, encoding="utf-8"))

idx = {}
def walk(o):
    if isinstance(o, dict):
        if "_id" in o: idx[o["_id"]] = o
        for v in o.values(): walk(v)
    elif isinstance(o, list):
        for v in o: walk(v)
walk(d)
entities = sorted((o for o in idx.values() if o.get("_type") == "ERDEntity"), key=lambda e: e["name"])
rels = [o for o in idx.values() if o.get("_type") == "ERDRelationship"]

def pascal(s):
    return s[:1].upper() + s[1:]

# ---- cột bắt buộc lấy từ file mô tả (cột "Bắt buộc": Có/Không) ----
MD_TABLE = {"hoSoNguoiTiem": "HoSoBenhNhan", "donDangKy": "PhieuDangKy",
            "chiTietDon": "ChiTietPhieuDangKy", "maOtp": "XacThucOtp"}
MD_COL = {"maDon": "maPhieu"}
required = {}
table = None
for line in open(MD, encoding="utf-8"):
    m = re.match(r"### \d+\.\d+\. Bảng `(\w+)`", line)
    if m:
        table = MD_TABLE.get(m.group(1), pascal(m.group(1)))
        continue
    m = re.match(r"\| `(\w+)` \| [^|]+\| [^|]*\| \**(Có|Không)\**", line)
    if m and table:
        required[(table, MD_COL.get(m.group(1), m.group(1)))] = m.group(2) == "Có"
# Bảng/cột mới chưa có trong file mô tả
for c in ("maHoaDon", "maPhieu", "maNguoiLap", "soHoaDon", "tongTienTruocThue", "thueSuat", "tienThue", "tongThanhToan", "ngayLap"):
    required[("HoaDon", c)] = True

CS = {"VARCHAR": "string", "TEXT": "string", "INT": "int", "DECIMAL": "decimal", "BOOLEAN": "bool",
      "DATE": "DateOnly", "TIME": "TimeOnly", "TIMESTAMP": "DateTime"}

def is_required(e, c):
    if c.get("primaryKey"): return True
    if c.get("foreignKey"): return not c.get("nullable")
    return required.get((e["name"], c["name"]), c["type"] not in ("VARCHAR", "TEXT"))

def cs_type(e, c):
    # Khóa chính/khóa ngoại là mã có ý nghĩa (VARCHAR) -> string, do QuyTacMaKhoaChinh sinh khi thêm mới
    return CS[c["type"]] + ("" if is_required(e, c) else "?")

def nav_name(col_name):
    # maNguoiDuyet -> NguoiDuyet ; maTaiKhoan -> TaiKhoan
    return pascal(col_name[2:]) if col_name.startswith("ma") else pascal(col_name) + "Ref"

def parent_of(c):
    pk = idx[c["referenceTo"]["$ref"]]
    return idx[pk["_parent"]["$ref"]]

# FK -> quan hệ (để biết 1-1 hay 1-N)
one_to_one = set()
for r in rels:
    if r["end2"].get("cardinality") == "0..1":
        one_to_one.add((idx[r["end2"]["reference"]["$ref"]]["name"], idx[r["end1"]["reference"]["$ref"]]["name"]))

ent_dir = os.path.join(SRC, f"{NS}.Domain", "Entities")
os.makedirs(ent_dir, exist_ok=True)
for f in os.listdir(ent_dir):
    if f.endswith(".cs"): os.remove(os.path.join(ent_dir, f))

# Tập hợp ngược (collection) chỉ sinh khi bảng con có đúng 1 FK tới bảng cha
fks = {e["name"]: [c for c in e["columns"] if c.get("foreignKey") and c.get("referenceTo")] for e in entities}
inverse = {}
for e in entities:
    for c in fks[e["name"]]:
        p = parent_of(c)["name"]
        same = [x for x in fks[e["name"]] if parent_of(x)["name"] == p]
        if len(same) == 1 and (e["name"], p) not in one_to_one and p != e["name"]:
            inverse.setdefault(p, []).append((e["name"], c["name"]))

for e in entities:
    n = e["name"]
    out = [f"namespace {NS}.Domain.Entities;", "", f"/// <summary>Bảng {n} (sinh tự động từ ERD – không sửa tay).</summary>",
           f"public partial class {n}", "{"]
    for c in e["columns"]:
        t = cs_type(e, c)
        init = " = null!;" if t == "string" else ""
        out.append(f"    public {t} {pascal(c['name'])} {{ get; set; }}{init}")
    if fks[n]:
        out.append("")
    for c in fks[n]:
        p = parent_of(c)["name"]
        q = "" if is_required(e, c) else "?"
        init = " = null!;" if not q else ""
        out.append(f"    public {p}{q} {nav_name(c['name'])} {{ get; set; }}{init}")
    if inverse.get(n):
        out.append("")
    for child, _ in sorted(inverse.get(n, [])):
        out.append(f"    public ICollection<{child}> Ds{child} {{ get; set; }} = new List<{child}>();")
    out.append("}")
    open(os.path.join(ent_dir, f"{n}.cs"), "w", encoding="utf-8", newline=NL).write("\n".join(out) + "\n")

# ---- DbContext (phần sinh tự động) ----
lines = [
    "using Microsoft.EntityFrameworkCore;",
    f"using {NS}.Application.Common.Interfaces;",
    f"using {NS}.Domain.Entities;",
    "",
    f"namespace {NS}.Infrastructure.Data;",
    "",
    "// Sinh tự động từ ERD – không sửa tay. Cấu hình thêm viết ở AppDbContext.cs",
    "public partial class AppDbContext : IAppDbContext",
    "{",
]
for e in entities:
    lines.append(f"    public DbSet<{e['name']}> {e['name']} => Set<{e['name']}>();")
lines += ["", "    private static void CauHinhTuErd(ModelBuilder mb)", "    {"]
for e in entities:
    n = e["name"]
    pks = [c for c in e["columns"] if c.get("primaryKey")]
    lines.append(f"        mb.Entity<{n}>(b =>")
    lines.append("        {")
    lines.append(f"            b.ToTable(\"{n}\");")
    if len(pks) == 1:
        lines.append(f"            b.HasKey(x => x.{pascal(pks[0]['name'])});")
    else:
        lines.append("            b.HasKey(x => new { " + ", ".join(f"x.{pascal(c['name'])}" for c in pks) + " });")
    for c in e["columns"]:
        p = pascal(c["name"])
        cfg = f"b.Property(x => x.{p}).HasColumnName(\"{c['name']}\")"
        if c["type"] == "VARCHAR":
            cfg += f".HasMaxLength({c['length']})"
        if c["type"] == "DECIMAL":
            pr, sc = str(c["length"]).split(",")
            cfg += f".HasPrecision({pr}, {sc})"
        if c["type"] == "TEXT":
            cfg += ".HasColumnType(\"text\")"
        lines.append(f"            {cfg};")
    for c in fks[n]:
        par = parent_of(c)["name"]
        nav, p = nav_name(c["name"]), pascal(c["name"])
        if (n, par) in one_to_one:
            lines.append(f"            b.HasOne(x => x.{nav}).WithOne().HasForeignKey<{n}>(x => x.{p}).OnDelete(DeleteBehavior.Restrict);")
        else:
            inv = f"p => p.Ds{n}" if (n, c["name"]) in inverse.get(par, []) else ""
            lines.append(f"            b.HasOne(x => x.{nav}).WithMany({inv}).HasForeignKey(x => x.{p}).OnDelete(DeleteBehavior.Restrict);")
    lines.append("        });")
lines += ["    }", "}"]
data_dir = os.path.join(SRC, f"{NS}.Infrastructure", "Data")
os.makedirs(data_dir, exist_ok=True)
open(os.path.join(data_dir, "AppDbContext.Generated.cs"), "w", encoding="utf-8", newline=NL).write("\n".join(lines) + "\n")

# ---- Interface cho tầng Application (không phụ thuộc Infrastructure) ----
iface = ["using Microsoft.EntityFrameworkCore;", f"using {NS}.Domain.Entities;", "",
         f"namespace {NS}.Application.Common.Interfaces;", "",
         "// Sinh tự động từ ERD – không sửa tay.", "public partial interface IAppDbContext", "{"]
iface += [f"    DbSet<{e['name']}> {e['name']} {{ get; }}" for e in entities]
iface += ["}"]
common_dir = os.path.join(SRC, f"{NS}.Application", "Common", "Interfaces")
os.makedirs(common_dir, exist_ok=True)
open(os.path.join(common_dir, "IAppDbContext.Generated.cs"), "w", encoding="utf-8", newline=NL).write("\n".join(iface) + "\n")

missing = [(e["name"], c["name"]) for e in entities for c in e["columns"]
           if not (c.get("primaryKey") or c.get("foreignKey")) and (e["name"], c["name"]) not in required]
print(f"{len(entities)} bảng, {sum(len(v) for v in fks.values())} khóa ngoại, {len(one_to_one)} quan hệ 1-1")
print("Cột không có trong file mô tả (đã đoán bắt buộc theo kiểu):", missing)
