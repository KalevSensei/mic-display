# Mic Stand Audio Display · CAD as code: the MI-1 joint kit and the checker that proves a stand-side part fits D03.
# Authors: Kalev Soininen, Eino Laakso
# LAB University of Applied Sciences · Engineering Curiosity · 2026
# SPDX-License-Identifier: MIT
# Engineering notes: docs/ENGINEERING.md
#
"""MI-1 interface kit: the one shared definition of the joint between the display holder (D03, Kalev) and any
stand-side piece (the clamp, Eino), plus a checker that proves a stand-side part fits D03 before anyone prints.

Design note (docs/ENGINEERING.md §7): once Eino redesigned the stand-side piece in SolidWorks while D03 stayed in
CadQuery, the joint existed in two tools. We made it one definition here, exported as STEP, with a checker both of
us run before printing, instead of comparing numbers by hand.

  md mi1                 writes cad/interface/ (reference rail, channel void, D03 in the MI-1 frame, two test coupons,
                         mi1_spec.json with every number)
  md mi1 check PART.step checks a stand-side part exported in the MI-1 frame against D03; writes
                         cad/checks/mi1_check_<PART>.json and exits 1 if anything fails

The MI-1 frame (mm) is the display frame used by md_model.py and md_display_b.py:
  origin   = centre of the screen, X to the right when looking at the glass, Y up (USB-C points to -Y),
             Z out of the glass towards the viewer
  back_z   = -15.90: the display's back face, the plane the rail's root sits on
  the rail rises from Z = back_z towards +Z into D03's channel; the display slides DOWN onto it (towards -Y)
  until the rail's top end (Y = 16.00) meets the channel stop.
A stand-side part passes when: (1) it contains the whole reference rail, (2) it touches D03 only where the reference
rail does (the snap bump's designed preload), (3) it puts no material into the 0.20 mm clearance round the rail,
(4) D03 can slide on from fully off to home without hitting anything the reference rail would not hit.
Numbers and geometry come from md_model.MI and md_model.rail_local(), never retyped here.
"""
from pathlib import Path
import json, math, sys

import cadquery as cq

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(Path(__file__).resolve().parent))
import md_model as M          # noqa: E402  (MI-1 numbers, rail, channel: the single source)
import md_display_b as DB     # noqa: E402  (D03 in the same frame)

V = cq.Vector
OUT = ROOT / "cad" / "interface"
CHK = ROOT / "cad" / "checks"
ZB = M.P["back_z"]
EPS_MM3 = 0.05                 # boolean noise allowed in any "should be zero" volume
SLIDE_STEP = 4.0               # mm between slide-on positions checked


def vol(s):
    try:
        return abs(s.Volume())
    except Exception:
        return 0.0


def inter(a, b):
    try:
        return vol(a.intersect(b))
    except Exception:
        return float("nan")


def load_step(p):
    w = cq.importers.importStep(str(p))
    solids = [s for o in w.vals() for s in (o.Solids() if hasattr(o, "Solids") else [o])]
    if not solids:
        raise SystemExit(f"No solid found in {p}")
    s = solids[0]
    for t in solids[1:]:
        s = s.fuse(t)
    return s.clean()


def spec_numbers():
    t = math.tan(math.radians(M.MI["angle"]))
    dn = M.MI["clear"] / math.sin(math.radians(M.MI["angle"]))
    w0 = M.MI["open_w"] / 2 - dn
    w1 = M.MI["open_w"] / 2 + M.MI["rail_h"] / t - dn
    return {
        "frame": "display frame: origin screen centre, X right, Y up (USB-C at -Y), Z towards the viewer; mm",
        "back_face_z": ZB,
        "channel_female_on_D03": {
            "width_at_floor": M.MI["floor_w"], "width_at_back_face": round(M.MI["open_w"], 3),
            "depth": M.MI["depth"], "flank_angle_to_face_deg": M.MI["angle"],
            "open_end_y": M.MI["y_open"], "stop_y": M.MI["y_stop"],
            "detent_groove": {"centre_y": M.MI["groove_y"], "radius": M.MI["groove_r"], "depth_into_floor": M.MI["groove_depth"]},
        },
        "rail_male_on_stand_piece": {
            "height": M.MI["rail_h"], "length": M.MI["rail_len"],
            "width_at_root": round(2 * w0, 3), "width_at_top": round(2 * w1, 3),
            "clearance_normal_to_flanks": M.MI["clear"],
            "top_end_y_when_home": M.MI["y_stop"], "bottom_end_y_when_home": M.MI["y_stop"] - M.MI["rail_len"],
            "snap_tongue": {"width": M.MI["tongue_w"], "thickness": M.MI["tongue_t"], "from_top": M.MI["tongue_from"],
                            "to_top": M.MI["tongue_to"], "slot": M.MI["slot"]},
            "snap_bump": {"height": M.MI["bump_h"], "radius": M.MI["bump_r"], "centre_from_top": M.MI["bump_at"]},
        },
        "slide": "display slides DOWN (towards -Y) onto the rail until the rail top meets the channel stop; lifts off upwards",
        "source": "cad/source/md_model.py (MI dict, rail_local, mi1_female_cut); never change once printed",
    }


def coupons():
    """Two quick test prints: a male coupon (rail on a plate) and a female coupon (plate with D03's exact channel)."""
    y0 = M.MI["y_stop"] - M.MI["rail_len"] - 2
    male = cq.Solid.makeBox(32, M.MI["rail_len"] + 4, 3, V(-16, y0, ZB - 3)).fuse(M.rail_local()).clean()
    fy0, fy1 = M.MI["y_open"], M.MI["y_stop"] + 3
    female = cq.Solid.makeBox(32, fy1 - fy0, 5, V(-16, fy0, ZB)).cut(M.mi1_female_cut()).clean()
    return male, female


def export(shape, name, exts=("step", "stl")):
    OUT.mkdir(parents=True, exist_ok=True)
    w = cq.Workplane().add(shape)
    for e in exts:
        kw = {"tolerance": 0.01, "angularTolerance": 0.1} if e == "stl" else {}
        cq.exporters.export(w, str(OUT / f"{name}.{e}"), **kw)


def build_kit():
    rail = M.rail_local()
    export(rail, "MI1_male_rail_reference", ("step",))
    export(M.mi1_female_cut(), "MI1_female_channel_void", ("step",))
    export(DB.d03(), "D03_in_MI1_frame", ("step",))
    male, female = coupons()
    # coupons are exported lying on the bed (plate down), the way they print
    export(male.translate(V(0, 0, -(ZB - 3))), "MI1_test_coupon_male")
    export(female.translate(V(0, 0, -ZB)), "MI1_test_coupon_female")
    (OUT / "mi1_spec.json").write_text(json.dumps(spec_numbers(), indent=2), encoding="utf-8")
    print("Wrote", OUT)


def check(part_path):
    part = load_step(part_path)
    ref = M.rail_local()
    d03 = DB.d03()
    void = M.mi1_female_cut()
    # the void's cutter reaches 0.01 behind the back face; only the part in front of it is the clearance
    gap = void.cut(ref).intersect(cq.Solid.makeBox(200, 200, 50, V(-100, -100, ZB + 0.02)))
    res = {"part": str(Path(part_path).name), "frame": "MI-1 (see cad/interface/mi1_spec.json)", "checks": []}

    def add(name, ok, value, limit, note):
        res["checks"].append({"name": name, "pass": bool(ok), "value_mm3": round(value, 3), "limit_mm3": round(limit, 3), "note": note})

    rail_v = vol(ref)
    missing = vol(ref.cut(part))
    add("contains the whole reference rail", missing <= max(EPS_MM3, 0.002 * rail_v), missing, max(EPS_MM3, 0.002 * rail_v),
        "volume of the reference rail not covered by the part; > 0 means the rail is missing, moved or not in the MI-1 frame")
    base = inter(ref, d03)
    clash = inter(part, d03)
    add("touches D03 only where the reference rail does (home)", clash <= base + EPS_MM3, clash, base + EPS_MM3,
        f"reference rail overlap with D03 at home = {base:.3f} mm3 (snap bump preload, by design)")
    in_gap = inter(part, gap)
    add("no material in the rail's clearance", in_gap <= EPS_MM3, in_gap, EPS_MM3,
        "material inside D03's channel beyond the reference rail would remove the 0.20 mm clearance")
    worst = None
    dy = SLIDE_STEP
    travel = M.MI["rail_len"] + 4
    ref_nb = M.rail_local(with_bump=False)
    part_nb = part.cut(ref).fuse(ref_nb)          # bump flexes on the way in: judge the rest of the part
    while dy <= travel + 1e-6:
        moved = d03.translate(V(0, dy, 0))
        b = inter(ref_nb, moved)
        c = inter(part_nb, moved)
        if c > b + EPS_MM3 and (worst is None or c - b > worst[1]):
            worst = (dy, c - b)
        dy += SLIDE_STEP
    add("D03 slides on from fully off to home", worst is None, 0.0 if worst is None else worst[1], EPS_MM3,
        "checked every %.0f mm of the slide" % SLIDE_STEP + ("" if worst is None else f"; first hit {worst[0]:.0f} mm before home"))
    res["all_pass"] = all(c["pass"] for c in res["checks"])
    CHK.mkdir(parents=True, exist_ok=True)
    out = CHK / f"mi1_check_{Path(part_path).stem}.json"
    out.write_text(json.dumps(res, indent=2), encoding="utf-8")
    for c in res["checks"]:
        print(("PASS " if c["pass"] else "FAIL ") + c["name"] + f"  ({c['value_mm3']} mm3, limit {c['limit_mm3']})")
    print(("ALL PASS" if res["all_pass"] else "FAILED") + f" -> {out.relative_to(ROOT)}")
    return 0 if res["all_pass"] else 1


if __name__ == "__main__":
    a = sys.argv[1:]
    if a and a[0] == "check":
        if len(a) < 2:
            raise SystemExit("usage: md mi1 check PART.step")
        sys.exit(check(a[1]))
    build_kit()
