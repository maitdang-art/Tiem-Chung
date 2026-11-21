# Thêm địa bàn phường/xã + mời tiêm TCMR vào ERD StarUML (chạy 1 lần).
# Dùng: python erd_moi_tiem.py <file.mdj>
#  - Bảng mới: PhuongXa, DotTiemPhuongXa (phạm vi địa bàn của đợt), MoiTiem (lời mời tiêm của đợt cho từng hồ sơ)
#  - CoSoYTe: bỏ quanHuyen (Đà Nẵng không còn cấp quận từ 1/7/2025), thêm maPhuongXa
#  - HoSoBenhNhan: thêm maPhuongXa (địa bàn thường trú)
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

if any(o.get("_type") == "ERDEntity" and o["name"] == "PhuongXa" for o in idx.values()):
    sys.exit("ERD đã có bảng PhuongXa – bỏ qua.")

_n = itertools.count(1)
def nid():
    return "TCMOI%011d=" % next(_n)
def ref(o):
    return {"$ref": o["_id"]}
def of_type(t):
    return [o for o in idx.values() if o.get("_type") == t]
def entity(name):
    return next(e for e in of_type("ERDEntity") if e["name"] == name)
def col(e, name):
    return next(c for c in e["columns"] if c["name"] == name)
def pk(e):
    return next(c for c in e["columns"] if c.get("primaryKey"))
def entity_views(e):
    return [v for v in of_type("ERDEntityView") if v["model"]["$ref"] == e["_id"]]

def new_column(e, name, ty, ln, pk_=False, fk=False, nullable=False, ref_to=None):
    c = {"_type": "ERDColumn", "_id": nid(), "_parent": ref(e), "name": name, "type": ty, "length": ln}
    if pk_: c["primaryKey"] = True
    if fk: c["foreignKey"] = True
    if nullable: c["nullable"] = True
    if ref_to: c["referenceTo"] = ref(ref_to)
    idx[c["_id"]] = c
    return c

def layout_view(v, e):
    """Dựng lại tên + các dòng cột của 1 ERDEntityView theo cột hiện tại, giữ vị trí left/top/width."""
    label, cc = idx[v["nameLabel"]["$ref"]], idx[v["columnCompartment"]["$ref"]]
    label.update(left=v["left"], top=v["top"] + 5, width=v["width"], text=e["name"])
    cc.update(model=ref(e), left=v["left"], top=v["top"] + 23, width=v["width"], height=15 * len(e["columns"]) + 8)
    cc["subViews"] = []
    for i, c in enumerate(e["columns"]):
        cv = {"_type": "ERDColumnView", "_id": nid(), "_parent": ref(cc), "model": ref(c), "font": "Arial;13;0",
              "parentStyle": True, "left": v["left"] + 5, "top": cc["top"] + 5 + 15 * i, "width": v["width"] - 10, "height": 13}
        idx[cv["_id"]] = cv
        cc["subViews"].append(cv)
    v["height"] = cc["height"] + 29

def new_entity_view(diagram, e, left, top, width=300):
    v = {"_type": "ERDEntityView", "_id": nid(), "_parent": ref(diagram), "model": ref(e), "font": "Arial;13;0",
         "parentStyle": False, "left": left, "top": top, "width": width}
    label = {"_type": "LabelView", "_id": nid(), "_parent": ref(v), "font": "Arial;13;1", "parentStyle": True, "height": 13}
    cc = {"_type": "ERDColumnCompartmentView", "_id": nid(), "_parent": ref(v), "font": "Arial;13;0", "parentStyle": True}
    for o in (v, label, cc): idx[o["_id"]] = o
    v["subViews"] = [label, cc]
    v["nameLabel"], v["columnCompartment"] = ref(label), ref(cc)
    layout_view(v, e)
    diagram["ownedViews"].append(v)
    return v

def center(v):
    return v["left"] + v["width"] / 2, v["top"] + v["height"] / 2

def new_relationship(parent, child, one_to_one=False):
    r = {"_type": "ERDRelationship", "_id": nid(), "_parent": ref(parent)}
    r["end1"] = {"_type": "ERDRelationshipEnd", "_id": nid(), "_parent": ref(r), "reference": ref(parent)}
    r["end2"] = {"_type": "ERDRelationshipEnd", "_id": nid(), "_parent": ref(r), "reference": ref(child),
                 "cardinality": "0..1" if one_to_one else "0..*"}
    for o in (r, r["end1"], r["end2"]): idx[o["_id"]] = o
    parent.setdefault("ownedElements", []).append(r)
    return r

def new_relationship_view(diagram, r, tail_view, head_view):
    (x1, y1), (x2, y2) = center(tail_view), center(head_view)
    v = {"_type": "ERDRelationshipView", "_id": nid(), "_parent": ref(diagram), "model": ref(r), "font": "Arial;13;0",
         "parentStyle": False, "head": ref(head_view), "tail": ref(tail_view), "lineStyle": 1,
         "points": f"{int(x1)}:{int(y1)};{int(x2)}:{int(y2)}"}
    idx[v["_id"]] = v
    labels = []
    for i, pos in enumerate((None, 2, 0)):
        lb = {"_type": "EdgeLabelView", "_id": nid(), "_parent": ref(v), "font": "Arial;13;0", "parentStyle": False,
              "left": int((x1 + x2) / 2), "top": int((y1 + y2) / 2), "height": 13, "alpha": 0.5236, "distance": 30,
              "hostEdge": ref(v)}
        if i == 0: lb["visible"] = False
        if pos: lb["edgePosition"] = pos
        idx[lb["_id"]] = lb
        labels.append(lb)
    v["subViews"] = labels
    v["nameLabel"], v["tailNameLabel"], v["headNameLabel"] = (ref(x) for x in labels)
    diagram["ownedViews"].append(v)
    return v

model = next(o for o in of_type("ERDDataModel"))
co_so, ho_so, dot, tk = entity("CoSoYTe"), entity("HoSoBenhNhan"), entity("DotTiemChung"), entity("TaiKhoan")

# ---- Bảng mới ----
def add_entity(name):
    e = {"_type": "ERDEntity", "_id": nid(), "_parent": ref(model), "name": name, "columns": []}
    idx[e["_id"]] = e
    model["ownedElements"].append(e)
    return e

px = add_entity("PhuongXa")
px["columns"] = [new_column(px, "maPhuongXa", "VARCHAR", 10, pk_=True),
                 new_column(px, "tenPhuongXa", "VARCHAR", 100),
                 new_column(px, "loai", "VARCHAR", 20)]

dpx = add_entity("DotTiemPhuongXa")
dpx["columns"] = [new_column(dpx, "maDot", "VARCHAR", 50, pk_=True, fk=True, ref_to=pk(dot)),
                  new_column(dpx, "maPhuongXa", "VARCHAR", 10, pk_=True, fk=True, ref_to=pk(px))]

mt = add_entity("MoiTiem")
mt["columns"] = [new_column(mt, "maMoiTiem", "VARCHAR", 50, pk_=True),
                 new_column(mt, "maDot", "VARCHAR", 50, fk=True, ref_to=pk(dot)),
                 new_column(mt, "maHoSo", "VARCHAR", 50, fk=True, ref_to=pk(ho_so)),
                 new_column(mt, "maNguoiThucHien", "VARCHAR", 50, fk=True, nullable=True, ref_to=pk(tk)),
                 new_column(mt, "kenh", "VARCHAR", 20),
                 new_column(mt, "trangThai", "VARCHAR", 30),
                 new_column(mt, "tuDong", "BOOLEAN", 0),
                 new_column(mt, "thoiGian", "TIMESTAMP", 0),
                 new_column(mt, "ghiChu", "VARCHAR", 255)]

# ---- Sửa bảng cũ ----
cols = co_so["columns"]
q = col(co_so, "quanHuyen")
i = cols.index(q)
cols.remove(q)
idx.pop(q["_id"], None)
cols.insert(i, new_column(co_so, "maPhuongXa", "VARCHAR", 10, fk=True, ref_to=pk(px)))

cols = ho_so["columns"]
cols.insert(cols.index(col(ho_so, "diaChi")), new_column(ho_so, "maPhuongXa", "VARCHAR", 10, fk=True, nullable=True, ref_to=pk(px)))

for e in (co_so, ho_so):
    for v in entity_views(e):
        layout_view(v, e)
# Xóa ERDColumnView còn trỏ tới cột quanHuyen đã bỏ (nếu sơ đồ nào còn giữ)
for cc in of_type("ERDColumnCompartmentView"):
    cc["subViews"] = [cv for cv in cc.get("subViews", []) if cv["model"]["$ref"] in idx]

# ---- Quan hệ ----
rels = [(px, co_so), (px, ho_so), (dot, dpx), (px, dpx), (dot, mt), (ho_so, mt), (tk, mt)]
rel_objs = [(new_relationship(p, c), p, c) for p, c in rels]

# ---- Hình vẽ: thêm vào sơ đồ tổng thể + sơ đồ mới "6. Moi tiem TCMR theo dia ban" ----
diagrams = of_type("ERDDiagram")
tong_the = next(g for g in diagrams if g["name"].startswith("0."))
tong_the["name"] = "0. Tong the (34 bang)"

def draw(diagram, pos):
    views = {}
    for e in (px, dpx, mt):
        views[e["name"]] = new_entity_view(diagram, e, *pos[e["name"]])
    for e in (co_so, ho_so, dot, tk):
        old = [v for v in diagram["ownedViews"] if v["_type"] == "ERDEntityView" and v["model"]["$ref"] == e["_id"]]
        views[e["name"]] = old[0] if old else new_entity_view(diagram, e, *pos[e["name"]])
    for r, p, c in rel_objs:
        new_relationship_view(diagram, r, views[p["name"]], views[c["name"]])

draw(tong_the, {"PhuongXa": (60, 1960), "DotTiemPhuongXa": (460, 1960), "MoiTiem": (860, 1960)})

g6 = {"_type": "ERDDiagram", "_id": nid(), "_parent": ref(model), "name": "6. Moi tiem TCMR theo dia ban", "ownedViews": []}
idx[g6["_id"]] = g6
model["ownedElements"].append(g6)
draw(g6, {"PhuongXa": (420, 40), "CoSoYTe": (40, 40), "HoSoBenhNhan": (40, 300),
          "DotTiemChung": (820, 40), "DotTiemPhuongXa": (420, 330), "MoiTiem": (820, 420), "TaiKhoan": (420, 560)})

json.dump(d, open(PATH, "w", encoding="utf-8"), ensure_ascii=False, indent="\t")
print("Đã thêm PhuongXa, DotTiemPhuongXa, MoiTiem; CoSoYTe bỏ quanHuyen + maPhuongXa; HoSoBenhNhan + maPhuongXa; 7 quan hệ; sơ đồ 6.")
