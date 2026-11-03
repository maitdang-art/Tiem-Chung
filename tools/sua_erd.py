# Sửa 5 điểm trong ERD StarUML trước khi sinh code (chạy 1 lần).
# Dùng: python sua_erd.py <file.mdj>
import json, sys, itertools

PATH = sys.argv[1]
d = json.load(open(PATH, encoding="utf-8"))

idx = {}
def walk(o):
    if isinstance(o, dict):
        if "_id" in o: idx[o["_id"]] = o
        for v in o.values(): walk(v)
    elif isinstance(o, list):
        for v in o: walk(v)
walk(d)

_n = itertools.count(1)
def nid():
    return "TCFIX%011d=" % next(_n)
def ref(o):
    return {"$ref": o["_id"]}
def of_type(t):
    return [o for o in idx.values() if o.get("_type") == t]
def entity(name):
    return next(e for e in of_type("ERDEntity") if e["name"] == name)
def col(e, name):
    return next(c for c in e["columns"] if c["name"] == name)
def entity_views(e):
    return [v for v in of_type("ERDEntityView") if v["model"]["$ref"] == e["_id"]]
def compartment(v):
    return idx[v["columnCompartment"]["$ref"]]

def new_column(e, name, ty, ln, pk=False, fk=False, nullable=False, ref_to=None):
    c = {"_type": "ERDColumn", "_id": nid(), "_parent": ref(e), "name": name, "type": ty, "length": ln}
    if pk: c["primaryKey"] = True
    if fk: c["foreignKey"] = True
    if nullable: c["nullable"] = True
    if ref_to: c["referenceTo"] = ref(ref_to)
    idx[c["_id"]] = c
    return c

def column_view(cc, c, i):
    v = {"_type": "ERDColumnView", "_id": nid(), "_parent": ref(cc), "model": ref(c), "font": "Arial;13;0",
         "parentStyle": True, "left": cc["left"] + 5, "top": cc["top"] + 5 + 15 * i,
         "width": cc["width"] - 10, "height": 13}
    idx[v["_id"]] = v
    return v

def rebuild_views(e):
    """Dựng lại các ERDColumnView theo đúng thứ tự cột của bảng, ở mọi sơ đồ."""
    for v in entity_views(e):
        cc = compartment(v)
        cc["model"] = ref(e)
        cc["subViews"] = [column_view(cc, c, i) for i, c in enumerate(e["columns"])]
        idx[v["nameLabel"]["$ref"]]["text"] = e["name"]

log = []

# 1) Khôi phục KhamSangLoc; HoaDon bỏ ketLuan, camKetTiem
hd, phieu, tk = entity("HoaDon"), entity("PhieuDangKy"), entity("TaiKhoan")
dm = idx[hd["_parent"]["$ref"]]
ks = {"_type": "ERDEntity", "_id": nid(), "_parent": ref(dm), "name": "KhamSangLoc", "columns": [], "ownedElements": []}
idx[ks["_id"]] = ks
dm["ownedElements"].append(ks)
for name, ty, ln, kw in [
        ("maKham", "VARCHAR", 36, dict(pk=True)),
        ("maPhieu", "VARCHAR", 36, dict(fk=True, ref_to=col(phieu, "maPhieu"))),
        ("maBacSi", "VARCHAR", 36, dict(fk=True, ref_to=col(tk, "maTaiKhoan"))),
        ("canNang", "DECIMAL", "5,2", {}), ("nhietDo", "DECIMAL", "4,1", {}), ("huyetAp", "VARCHAR", 20, {}),
        ("nhipTim", "INT", 0, {}), ("ketQuaKham", "TEXT", 0, {}), ("ketLuan", "VARCHAR", 30, {}),
        ("camKetTiem", "BOOLEAN", 0, {}), ("thoiGianKham", "TIMESTAMP", 0, {})]:
    ks["columns"].append(new_column(ks, name, ty, ln, **kw))
hd["columns"] = [c for c in hd["columns"] if c["name"] not in ("ketLuan", "camKetTiem")]

# Quan hệ cũ của khám (do mình sinh, id TCDATN...) đang trỏ vào HoaDon -> trả về KhamSangLoc
rel_views = of_type("ERDRelationshipView")
old_rels = [r for r in of_type("ERDRelationship")
            if r["end2"]["reference"]["$ref"] == hd["_id"] and r["_id"].startswith("TCDATN")]
moved_views = set()
for r in old_rels:
    r["end2"]["reference"] = ref(ks)
    r["end2"]["cardinality"] = "0..*"
    for v in rel_views:
        if v["model"]["$ref"] == r["_id"]:
            moved_views.add(v["head"]["$ref"])
# Các view bảng mà quan hệ cũ nối vào chính là vị trí cũ của KhamSangLoc -> đổi sang KhamSangLoc
for vid in moved_views:
    v = idx[vid]
    v["model"] = ref(ks)
rebuild_views(ks)
rebuild_views(hd)
# Quan hệ PhieuDangKy - HoaDon: mỗi phiếu tối đa 1 hóa đơn
for r in of_type("ERDRelationship"):
    if r["end2"]["reference"]["$ref"] == hd["_id"] and r["end1"]["reference"]["$ref"] == phieu["_id"]:
        r["end2"]["cardinality"] = "0..1"
log.append(f"1. Khôi phục KhamSangLoc ({len(old_rels)} quan hệ, {len(moved_views)} view); HoaDon bỏ ketLuan, camKetTiem")

# 2) Bảng MaOtp trùng tên với khóa chính -> XacThucOtp
entity("MaOtp")["name"] = "XacThucOtp"
rebuild_views(entity("XacThucOtp"))
log.append("2. MaOtp -> XacThucOtp")

# 3) ThongBao.maDon -> maPhieu
col(entity("ThongBao"), "maDon")["name"] = "maPhieu"
log.append("3. ThongBao.maDon -> maPhieu")

# 4) Viết hoa chữ đầu tên bảng
for old, new in (("khungGio", "KhungGio"), ("cauHinhAi", "CauHinhAi")):
    entity(old)["name"] = new
    rebuild_views(entity(new))
log.append("4. khungGio -> KhungGio, cauHinhAi -> CauHinhAi")

# 5) LoVaccine.kichThuoc -> quyCachDongGoi + soLieuMoiLo
lo = entity("LoVaccine")
i = next(k for k, c in enumerate(lo["columns"]) if c["name"] == "kichThuoc")
lo["columns"][i:i + 1] = [new_column(lo, "quyCachDongGoi", "VARCHAR", 50), new_column(lo, "soLieuMoiLo", "INT", 0)]
rebuild_views(lo)
log.append("5. LoVaccine.kichThuoc -> quyCachDongGoi, soLieuMoiLo")

json.dump(d, open(PATH, "w", encoding="utf-8"), ensure_ascii=False, indent="\t")
print("\n".join(log))
