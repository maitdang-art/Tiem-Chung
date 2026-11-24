# Thêm bảng NhatKyEmail (hàng đợi + nhật ký email, mẫu outbox) vào ERD StarUML (chạy 1 lần).
# Dùng: python erd_nhat_ky_email.py <file.mdj>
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

def of_type(t): return [o for o in idx.values() if o.get("_type") == t]
def entity(name): return next(e for e in of_type("ERDEntity") if e["name"] == name)
if any(e["name"] == "NhatKyEmail" for e in of_type("ERDEntity")):
    sys.exit("ERD đã có bảng NhatKyEmail – bỏ qua.")

_n = itertools.count(1)
def nid(): return "TCEML%011d=" % next(_n)
def ref(o): return {"$ref": o["_id"]}
def pk(e): return next(c for c in e["columns"] if c.get("primaryKey"))

def new_column(e, name, ty, ln, pk_=False, fk=False, nullable=False, ref_to=None):
    c = {"_type": "ERDColumn", "_id": nid(), "_parent": ref(e), "name": name, "type": ty, "length": ln}
    if pk_: c["primaryKey"] = True
    if fk: c["foreignKey"] = True
    if nullable: c["nullable"] = True
    if ref_to: c["referenceTo"] = ref(ref_to)
    idx[c["_id"]] = c
    return c

def new_entity_view(diagram, e, left, top, width=300):
    v = {"_type": "ERDEntityView", "_id": nid(), "_parent": ref(diagram), "model": ref(e), "font": "Arial;13;0",
         "parentStyle": False, "left": left, "top": top, "width": width}
    label = {"_type": "LabelView", "_id": nid(), "_parent": ref(v), "font": "Arial;13;1", "parentStyle": True, "height": 13,
             "left": left, "top": top + 5, "width": width, "text": e["name"]}
    cc = {"_type": "ERDColumnCompartmentView", "_id": nid(), "_parent": ref(v), "model": ref(e), "font": "Arial;13;0",
          "parentStyle": True, "left": left, "top": top + 23, "width": width, "height": 15 * len(e["columns"]) + 8}
    cc["subViews"] = [{"_type": "ERDColumnView", "_id": nid(), "_parent": ref(cc), "model": ref(c), "font": "Arial;13;0",
                       "parentStyle": True, "left": left + 5, "top": top + 28 + 15 * i, "width": width - 10, "height": 13}
                      for i, c in enumerate(e["columns"])]
    v["subViews"] = [label, cc]
    v["nameLabel"], v["columnCompartment"] = ref(label), ref(cc)
    v["height"] = cc["height"] + 29
    diagram["ownedViews"].append(v)
    return v

def new_relationship_view(diagram, r, tail_view, head_view):
    x1, y1 = tail_view["left"] + tail_view["width"] / 2, tail_view["top"] + tail_view["height"] / 2
    x2, y2 = head_view["left"] + head_view["width"] / 2, head_view["top"] + head_view["height"] / 2
    v = {"_type": "ERDRelationshipView", "_id": nid(), "_parent": ref(diagram), "model": ref(r), "font": "Arial;13;0",
         "parentStyle": False, "head": ref(head_view), "tail": ref(tail_view), "lineStyle": 1,
         "points": f"{int(x1)}:{int(y1)};{int(x2)}:{int(y2)}"}
    labels = []
    for i, pos in enumerate((None, 2, 0)):
        lb = {"_type": "EdgeLabelView", "_id": nid(), "_parent": ref(v), "font": "Arial;13;0", "parentStyle": False,
              "left": int((x1 + x2) / 2), "top": int((y1 + y2) / 2), "height": 13, "alpha": 0.5236, "distance": 30,
              "hostEdge": ref(v)}
        if i == 0: lb["visible"] = False
        if pos: lb["edgePosition"] = pos
        labels.append(lb)
    v["subViews"] = labels
    v["nameLabel"], v["tailNameLabel"], v["headNameLabel"] = (ref(x) for x in labels)
    diagram["ownedViews"].append(v)

model = of_type("ERDDataModel")[0]
thong_bao = entity("ThongBao")

e = {"_type": "ERDEntity", "_id": nid(), "_parent": ref(model), "name": "NhatKyEmail", "columns": []}
model["ownedElements"].append(e)
e["columns"] = [
    new_column(e, "maEmail", "VARCHAR", 50, pk_=True),
    new_column(e, "maThongBao", "VARCHAR", 50, fk=True, nullable=True, ref_to=pk(thong_bao)),
    new_column(e, "nguoiNhan", "VARCHAR", 100),
    new_column(e, "tieuDe", "VARCHAR", 200),
    new_column(e, "noiDung", "TEXT", 0),
    new_column(e, "loaiEmail", "VARCHAR", 30),
    new_column(e, "uuTien", "INT", 0),
    new_column(e, "trangThai", "VARCHAR", 20),
    new_column(e, "soLanThu", "INT", 0),
    new_column(e, "loiGanNhat", "TEXT", 0),
    new_column(e, "ngayTao", "TIMESTAMP", 0),
    new_column(e, "lanThuCuoi", "TIMESTAMP", 0),
    new_column(e, "ngayGui", "TIMESTAMP", 0),
]

r = {"_type": "ERDRelationship", "_id": nid(), "_parent": ref(thong_bao)}
r["end1"] = {"_type": "ERDRelationshipEnd", "_id": nid(), "_parent": ref(r), "reference": ref(thong_bao)}
r["end2"] = {"_type": "ERDRelationshipEnd", "_id": nid(), "_parent": ref(r), "reference": ref(e), "cardinality": "0..*"}
thong_bao.setdefault("ownedElements", []).append(r)

diagrams = of_type("ERDDiagram")
for g in diagrams:
    if g["name"].startswith("0."): g["name"] = "0. Tong the (35 bang)"
for g, pos in [(next(g for g in diagrams if g["name"].startswith("0.")), (1260, 1960)),
               (next(g for g in diagrams if g["name"].startswith("5.")), (60, 760))]:
    tb_view = next((v for v in g["ownedViews"] if v["_type"] == "ERDEntityView" and v["model"]["$ref"] == thong_bao["_id"]), None)
    ev = new_entity_view(g, e, *pos)
    if tb_view: new_relationship_view(g, r, tb_view, ev)

json.dump(d, open(PATH, "w", encoding="utf-8"), ensure_ascii=False, indent="\t")
print("Them bang NhatKyEmail (13 cot) + quan he ThongBao 1-N NhatKyEmail")
