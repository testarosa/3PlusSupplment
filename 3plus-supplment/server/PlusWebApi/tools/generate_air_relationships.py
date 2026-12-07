from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "docs" / "air-freight-relationships.png"

W, H = 5200, 3850
BG = "#f5f7fb"
INK = "#172033"
MUTED = "#60708a"
LINE = "#cfd7e6"
IMPORT = "#1769c2"
IMPORT_SOFT = "#e5f1ff"
EXPORT = "#087b65"
EXPORT_SOFT = "#e1f5ef"
AES = "#9a5a00"
AES_SOFT = "#fff0d6"
SHARED = "#6842a0"
SHARED_SOFT = "#eee7f8"
CARD = "#ffffff"


def font(size: int, bold: bool = False):
    filename = "segoeuib.ttf" if bold else "segoeui.ttf"
    return ImageFont.truetype(str(Path("C:/Windows/Fonts") / filename), size)


F_TITLE = font(72, True)
F_SUBTITLE = font(29)
F_LANE = font(39, True)
F_CARD = font(29, True)
F_ROLE = font(21)
F_FIELD = font(24)
F_BADGE = font(17, True)
F_EDGE = font(20, True)
F_NOTE = font(22)

CARD_W, CARD_H = 650, 380

CARDS = {
    "T_AIMMAIN": ("Import master air waybill", [("PK", "F_ID"), ("", "F_MawbNo / F_RefNo"), ("", "Flight / ETA / ETD"), ("", "Ports / weights")]),
    "T_AIMACCT": ("Master charges", [("PK", "F_ID"), ("LINK", "F_AIMBLID"), ("", "F_ChgCode"), ("", "Prepaid / collect")]),
    "T_AIHMAIN": ("Import house air waybill", [("PK", "F_ID"), ("LINK", "F_AIMBLID"), ("", "F_HawbNo"), ("", "Parties / weights")]),
    "T_AIHACCT": ("House charges", [("PK", "F_ID"), ("LINK", "F_AIHBLID"), ("", "F_ChgCode"), ("", "Cost / revenue")]),
    "T_AIHPONO": ("House purchase orders", [("PK", "F_ID"), ("LINK", "F_AIHBLID"), ("", "PO / SKU / item"), ("", "Quantity / weights")]),
    "T_AOMMAIN": ("Export master air waybill", [("PK", "F_ID"), ("", "F_MawbNo / F_RefNo"), ("", "Flight / ETA / ETD"), ("", "Ports / weights")]),
    "T_AOHMAIN": ("Export house air waybill", [("PK", "F_ID"), ("LINK", "F_AOMBLID"), ("", "F_HAWBNo"), ("", "Parties / charges")]),
    "T_AOHACCT": ("House accounting", [("PK", "F_ID"), ("LINK", "F_AOHBLID"), ("", "F_ChgCode"), ("", "Cost / revenue")]),
    "T_AOHCHG": ("Additional house charges", [("PK", "F_ID"), ("LINK", "F_AOHBLID"), ("", "Charge / currency"), ("", "Currently 0 rows")]),
    "T_AOHPONO": ("House purchase orders", [("PK", "F_ID"), ("LINK", "F_AOHBLID"), ("", "PO / SKU / item"), ("", "Quantity / weights")]),
    "T_AOHQUOTATION": ("Export quotation", [("PK", "F_ID"), ("", "F_QuoteNO"), ("", "Customer / route"), ("", "Currently unused")]),
    "T_AOHQUODETAIL": ("Quotation charges", [("PK", "F_ID"), ("LINK", "F_QuoteHDID"), ("", "Charge / unit"), ("", "Currently 0 rows")]),
    "T_AESMAIN": ("AES filing header", [("PK", "F_ID"), ("LINK", "F_TBNAME + F_TBID"), ("", "F_REFNO"), ("", "Export filing data")]),
    "T_AESCOMMODITY": ("AES commodities", [("PK", "F_ID"), ("LINK", "F_AESMAINID"), ("", "Commodity / value"), ("", "Schedule B data")]),
    "T_AESVEH": ("AES vehicles", [("PK", "F_ID"), ("LINK", "F_AESMAINID"), ("", "Vehicle ID / qualifier"), ("", "Vehicle details")]),
    "T_AESVID": ("AES parties / IDs", [("PK", "F_ID"), ("LINK", "F_AESMAINID"), ("", "ID information"), ("", "AES identity data")]),
    "T_AOTHERINFO": ("Shared extended fields", [("PK", "F_ID"), ("LINK", "F_TBNAME + F_TBID"), ("", "Air import/export data"), ("", "Polymorphic owner")]),
    "T_AOTHERLOCAL": ("Shared local fields", [("PK", "F_ID"), ("LINK", "F_TBNAME + F_TBID"), ("", "Local details"), ("", "Currently 0 rows")]),
    "T_AOINV": ("Invoice line details", [("PK", "F_ID"), ("LINK", "F_TBNAME + F_TBID"), ("", "Dimensions / pieces"), ("", "AOH / AOM owner codes")]),
    "T_AMEMO": ("Shared memos", [("PK", "F_ID"), ("LINK", "F_TBNAME + F_TBID"), ("", "Memo text"), ("", "Polymorphic owner")]),
}

POSITIONS = {
    "T_AIMMAIN": (790, 470),
    "T_AIMACCT": (350, 1080),
    "T_AIHMAIN": (1470, 1080),
    "T_AIHACCT": (1050, 1700),
    "T_AIHPONO": (1800, 1700),
    "T_AOMMAIN": (2980, 470),
    "T_AOHQUOTATION": (4250, 470),
    "T_AOHMAIN": (3350, 1080),
    "T_AOHQUODETAIL": (4300, 1080),
    "T_AOHACCT": (2630, 1700),
    "T_AOHCHG": (3380, 1700),
    "T_AOHPONO": (4130, 1700),
    "T_AESMAIN": (850, 2580),
    "T_AESCOMMODITY": (120, 3220),
    "T_AESVEH": (850, 3220),
    "T_AESVID": (1580, 3220),
    "T_AOTHERINFO": (2660, 2580),
    "T_AOTHERLOCAL": (3390, 2580),
    "T_AOINV": (4120, 2580),
    "T_AMEMO": (3390, 3220),
}


def center(name: str):
    x, y = POSITIONS[name]
    return x + CARD_W // 2, y + CARD_H // 2


def edge(draw, parent: str, child: str, label: str, color: str, dashed: bool = False):
    x1, y1 = center(parent)
    x2, y2 = center(child)
    start_y = y1 + CARD_H // 2
    end_y = y2 - CARD_H // 2
    mid_y = (start_y + end_y) // 2
    points = [(x1, start_y), (x1, mid_y), (x2, mid_y), (x2, end_y)]
    for a, b in zip(points, points[1:]):
        if dashed:
            length = abs(b[0] - a[0]) + abs(b[1] - a[1])
            for offset in range(0, length, 24):
                segment_end = min(offset + 13, length)
                if a[0] == b[0]:
                    direction = 1 if b[1] >= a[1] else -1
                    draw.line((a[0], a[1] + direction * offset, a[0], a[1] + direction * segment_end), fill=color, width=4)
                else:
                    direction = 1 if b[0] >= a[0] else -1
                    draw.line((a[0] + direction * offset, a[1], a[0] + direction * segment_end, a[1]), fill=color, width=4)
        else:
            draw.line((a[0], a[1], b[0], b[1]), fill=color, width=5)
    draw.polygon([(x2, end_y), (x2 - 12, end_y - 18), (x2 + 12, end_y - 18)], fill=color)
    bounds = draw.textbbox((0, 0), label, font=F_EDGE)
    tx = (x1 + x2) // 2 - (bounds[2] - bounds[0]) // 2
    ty = mid_y - 18
    draw.rounded_rectangle((tx - 9, ty - 4, tx + bounds[2] - bounds[0] + 9, ty + 30), 8, fill=BG)
    draw.text((tx, ty), label, font=F_EDGE, fill=color)


def draw_card(draw, name: str, color: str, soft: str):
    x, y = POSITIONS[name]
    role, fields = CARDS[name]
    draw.rounded_rectangle((x, y, x + CARD_W, y + CARD_H), 23, fill=CARD, outline=LINE, width=3)
    draw.rounded_rectangle((x + 3, y + 3, x + CARD_W - 3, y + 100), 20, fill=soft)
    draw.rectangle((x + 3, y + 75, x + CARD_W - 3, y + 100), fill=soft)
    draw.text((x + 26, y + 15), name, font=F_CARD, fill=INK)
    draw.text((x + 26, y + 57), role, font=F_ROLE, fill=MUTED)

    field_y = y + 119
    for badge, field in fields:
        if badge:
            badge_width = 62 if badge == "LINK" else 38
            badge_color = color if badge == "PK" else MUTED
            draw.rounded_rectangle((x + 26, field_y + 3, x + 26 + badge_width, field_y + 30), 7, fill=badge_color)
            draw.text((x + 32, field_y + 5), badge, font=F_BADGE, fill="#ffffff")
            text_x = x + 40 + badge_width
        else:
            draw.ellipse((x + 33, field_y + 12, x + 41, field_y + 20), fill=LINE)
            text_x = x + 56
        draw.text((text_x, field_y), field, font=F_FIELD, fill=INK)
        field_y += 58


def main():
    image = Image.new("RGB", (W, H), BG)
    draw = ImageDraw.Draw(image)

    draw.text((140, 70), "Air Freight Logical Relationships", font=F_TITLE, fill=INK)
    draw.text((140, 170), "PLUS database  •  import/export master and house AWBs, charges, POs, AES filings and shared details", font=F_SUBTITLE, fill=MUTED)

    draw.rounded_rectangle((90, 300, 2485, 2260), 32, fill="#f7fbff", outline="#bed8f3", width=4)
    draw.rounded_rectangle((2530, 300, 5110, 2260), 32, fill="#f6fcfa", outline="#b7dfd5", width=4)
    draw.rounded_rectangle((90, 2370, 2485, 3760), 32, fill="#fffaf0", outline="#efd7a8", width=4)
    draw.rounded_rectangle((2530, 2370, 5110, 3760), 32, fill="#fbf9fe", outline="#d8c8eb", width=4)
    draw.text((140, 332), "AIR IMPORT / INBOUND", font=F_LANE, fill=IMPORT)
    draw.text((2580, 332), "AIR EXPORT / OUTBOUND", font=F_LANE, fill=EXPORT)
    draw.text((140, 2405), "AES EXPORT COMPLIANCE", font=F_LANE, fill=AES)
    draw.text((2580, 2405), "SHARED POLYMORPHIC DETAILS", font=F_LANE, fill=SHARED)

    edge(draw, "T_AIMMAIN", "T_AIMACCT", "F_AIMBLID", IMPORT)
    edge(draw, "T_AIMMAIN", "T_AIHMAIN", "F_AIMBLID", IMPORT)
    edge(draw, "T_AIHMAIN", "T_AIHACCT", "F_AIHBLID", IMPORT)
    edge(draw, "T_AIHMAIN", "T_AIHPONO", "F_AIHBLID", IMPORT)

    edge(draw, "T_AOMMAIN", "T_AOHMAIN", "F_AOMBLID", EXPORT)
    edge(draw, "T_AOHMAIN", "T_AOHACCT", "F_AOHBLID", EXPORT)
    edge(draw, "T_AOHMAIN", "T_AOHCHG", "F_AOHBLID", EXPORT, dashed=True)
    edge(draw, "T_AOHMAIN", "T_AOHPONO", "F_AOHBLID", EXPORT)
    edge(draw, "T_AOHQUOTATION", "T_AOHMAIN", "F_QuoteID · unused", AES, dashed=True)
    edge(draw, "T_AOHQUOTATION", "T_AOHQUODETAIL", "F_QuoteHDID", AES, dashed=True)

    edge(draw, "T_AESMAIN", "T_AESCOMMODITY", "F_AESMAINID", AES)
    edge(draw, "T_AESMAIN", "T_AESVEH", "F_AESMAINID", AES)
    edge(draw, "T_AESMAIN", "T_AESVID", "F_AESMAINID", AES)

    for name in ["T_AIMMAIN", "T_AIMACCT", "T_AIHMAIN", "T_AIHACCT", "T_AIHPONO"]:
        draw_card(draw, name, IMPORT, IMPORT_SOFT)
    for name in ["T_AOMMAIN", "T_AOHMAIN", "T_AOHACCT", "T_AOHCHG", "T_AOHPONO"]:
        draw_card(draw, name, EXPORT, EXPORT_SOFT)
    for name in ["T_AOHQUOTATION", "T_AOHQUODETAIL", "T_AESMAIN", "T_AESCOMMODITY", "T_AESVEH", "T_AESVID"]:
        draw_card(draw, name, AES, AES_SOFT)
    for name in ["T_AOTHERINFO", "T_AOTHERLOCAL", "T_AOINV", "T_AMEMO"]:
        draw_card(draw, name, SHARED, SHARED_SOFT)

    draw.text((2600, 3650), "Shared records use F_TBNAME + F_TBID to identify their owner.", font=F_NOTE, fill=MUTED)
    draw.text((140, 3785), "Solid = active ID pattern   •   Dashed = unused, empty, or polymorphic path   •   PK = database primary key   •   LINK = relationship column", font=F_NOTE, fill=INK)
    draw.text((3150, 3785), "Relationships are logical: SQL Server declares no business foreign keys.", font=F_NOTE, fill=MUTED)

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(OUTPUT, "PNG", optimize=True)
    print(f"Created {OUTPUT} ({W}x{H})")


if __name__ == "__main__":
    main()
