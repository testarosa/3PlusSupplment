from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "docs" / "ocean-freight-relationships.png"

W, H = 5200, 3500
BG = "#f5f7fb"
INK = "#172033"
MUTED = "#60708a"
LINE = "#cfd7e6"
IMPORT = "#0b6bcb"
IMPORT_SOFT = "#e5f1ff"
EXPORT = "#087b65"
EXPORT_SOFT = "#e1f5ef"
QUOTE = "#9a5a00"
QUOTE_SOFT = "#fff0d6"
GENERIC = "#6842a0"
GENERIC_SOFT = "#eee7f8"
CARD = "#ffffff"


def font(size: int, bold: bool = False):
    filename = "segoeuib.ttf" if bold else "segoeui.ttf"
    return ImageFont.truetype(str(Path("C:/Windows/Fonts") / filename), size)


F_TITLE = font(72, True)
F_SUBTITLE = font(29)
F_LANE = font(40, True)
F_CARD = font(31, True)
F_ROLE = font(22)
F_FIELD = font(25)
F_BADGE = font(18, True)
F_EDGE = font(21, True)
F_NOTE = font(23)


CARDS = {
    "T_OIMMAIN": ("Import master shipment", [("PK", "F_ID"), ("", "F_MBLNo"), ("", "F_RefNo"), ("", "F_ETA / F_ETD")]),
    "T_OIMACCT": ("Master charges", [("PK", "F_ID"), ("LINK", "F_OIMBLID"), ("", "F_ChgCode"), ("", "F_Prepaid / F_Collect")]),
    "T_OIMCONTAINER": ("Master containers", [("PK", "F_ID"), ("LINK", "F_OIMBLID"), ("", "F_ContainerNo"), ("", "F_ConType / F_SealNo")]),
    "T_OIHMAIN": ("Import house shipment", [("PK", "F_ID"), ("LINK", "F_OIMBLID"), ("", "F_HBLNo"), ("", "F_Customer / F_Shipper")]),
    "T_OIHACCT": ("House charges", [("PK", "F_ID"), ("LINK", "F_OIHBLID"), ("", "F_ChgCode"), ("", "Cost / revenue")]),
    "T_OIHCONTAINER": ("House container allocation", [("PK", "F_ID"), ("LINK", "F_OIHBLID"), ("LINK", "F_OIMCntID"), ("", "F_PKGS / weights")]),
    "T_OIHPONO": ("House purchase orders", [("PK", "F_ID"), ("LINK", "F_OIHBLID"), ("", "F_PONO / F_SKUNO"), ("", "Quantity / weights")]),
    "T_OOMMAIN": ("Export master shipment", [("PK", "F_ID"), ("", "F_MBLNo"), ("", "F_RefNo"), ("", "F_BookingNo")]),
    "T_OOMACCT": ("Master charges", [("PK", "F_ID"), ("LINK", "F_OOMBLID"), ("", "F_ChgCode"), ("", "F_Prepaid / F_Collect")]),
    "T_OOMCONTAINER": ("Master containers", [("PK", "F_ID"), ("LINK", "F_OOMBLID"), ("", "F_ContainerNo"), ("", "F_ConType / F_SealNo")]),
    "T_OOHMAIN": ("Export house shipment", [("PK", "F_ID"), ("LINK", "F_OOMBLID"), ("LINK", "F_QuoteID (optional)"), ("", "F_HBLNo / parties")]),
    "T_OOHACCT": ("House charges", [("PK", "F_ID"), ("LINK", "F_OOHBLID"), ("", "F_ChgCode"), ("", "Cost / revenue")]),
    "T_OOHCONTAINER": ("House container allocation", [("PK", "F_ID"), ("LINK", "F_OOHBLID"), ("LINK", "F_OOMCNTID"), ("", "F_Pkgs")]),
    "T_OOHPONO": ("House purchase orders", [("PK", "F_ID"), ("LINK", "F_OOHBLID"), ("", "F_PONO / F_SKUNO"), ("", "Quantity / weights")]),
    "T_OOHQUOTATION": ("Export quotation", [("PK", "F_ID"), ("", "F_QuoteNO"), ("", "F_Customer"), ("", "Route / validity")]),
    "T_OOHQUODETAIL": ("Quotation charges", [("PK", "F_ID"), ("LINK", "F_QuoteHDID"), ("", "F_ChargeDesc"), ("", "Buying / selling")]),
    "T_OTHERINFO": ("Polymorphic document details", [("PK", "F_ID"), ("LINK", "F_TBNAME"), ("LINK", "F_TBID"), ("", "Shipment document fields")]),
    "T_PICKUPINFO": ("Polymorphic pickup details", [("PK", "F_ID"), ("LINK", "F_TBNAME"), ("LINK", "F_TBID"), ("", "Pickup / delivery fields")]),
}

POSITIONS = {
    # Import lane
    "T_OIMMAIN": (760, 480),
    "T_OIMACCT": (120, 1110),
    "T_OIMCONTAINER": (860, 1110),
    "T_OIHMAIN": (1600, 1110),
    "T_OIHACCT": (120, 1790),
    "T_OIHCONTAINER": (860, 1790),
    "T_OIHPONO": (1600, 1790),
    # Export lane
    "T_OOMMAIN": (3010, 480),
    "T_OOHQUOTATION": (4110, 480),
    "T_OOMACCT": (2630, 1110),
    "T_OOMCONTAINER": (3370, 1110),
    "T_OOHMAIN": (4110, 1110),
    "T_OOHACCT": (2630, 1790),
    "T_OOHCONTAINER": (3370, 1790),
    "T_OOHPONO": (4110, 1790),
    "T_OOHQUODETAIL": (4480, 2430),
    # Shared
    "T_OTHERINFO": (1550, 2790),
    "T_PICKUPINFO": (2920, 2790),
}

CARD_W, CARD_H = 690, 410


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
            total = abs(b[0] - a[0]) + abs(b[1] - a[1])
            if total == 0:
                continue
            for offset in range(0, total, 24):
                end = min(offset + 13, total)
                if a[0] == b[0]:
                    direction = 1 if b[1] >= a[1] else -1
                    draw.line((a[0], a[1] + direction * offset, a[0], a[1] + direction * end), fill=color, width=4)
                else:
                    direction = 1 if b[0] >= a[0] else -1
                    draw.line((a[0] + direction * offset, a[1], a[0] + direction * end, a[1]), fill=color, width=4)
        else:
            draw.line((a[0], a[1], b[0], b[1]), fill=color, width=5)

    draw.polygon([(x2, end_y), (x2 - 12, end_y - 18), (x2 + 12, end_y - 18)], fill=color)
    box = draw.textbbox((0, 0), label, font=F_EDGE)
    tx = (x1 + x2) // 2 - (box[2] - box[0]) // 2
    ty = mid_y - 19
    draw.rounded_rectangle((tx - 10, ty - 4, tx + box[2] - box[0] + 10, ty + 31), 9, fill=BG)
    draw.text((tx, ty), label, font=F_EDGE, fill=color)


def draw_card(draw, name: str, lane_color: str, soft: str):
    x, y = POSITIONS[name]
    role, fields = CARDS[name]
    draw.rounded_rectangle((x, y, x + CARD_W, y + CARD_H), 24, fill=CARD, outline=LINE, width=3)
    draw.rounded_rectangle((x + 3, y + 3, x + CARD_W - 3, y + 105), 21, fill=soft)
    draw.rectangle((x + 3, y + 80, x + CARD_W - 3, y + 105), fill=soft)
    draw.text((x + 28, y + 18), name, font=F_CARD, fill=INK)
    draw.text((x + 28, y + 62), role, font=F_ROLE, fill=MUTED)

    fy = y + 127
    for badge, field in fields:
        if badge:
            badge_w = 62 if badge == "LINK" else 38
            badge_fill = lane_color if badge == "PK" else MUTED
            draw.rounded_rectangle((x + 28, fy + 3, x + 28 + badge_w, fy + 31), 7, fill=badge_fill)
            draw.text((x + 34, fy + 5), badge, font=F_BADGE, fill="#ffffff")
            text_x = x + 42 + badge_w
        else:
            draw.ellipse((x + 35, fy + 12, x + 43, fy + 20), fill=LINE)
            text_x = x + 58
        draw.text((text_x, fy), field, font=F_FIELD, fill=INK)
        fy += 61


def main():
    image = Image.new("RGB", (W, H), BG)
    draw = ImageDraw.Draw(image)

    draw.text((140, 70), "Ocean Freight Logical Relationships", font=F_TITLE, fill=INK)
    draw.text((140, 170), "PLUS database  •  master and house bills, containers, charges, purchase orders, quotations and shared details", font=F_SUBTITLE, fill=MUTED)

    draw.rounded_rectangle((90, 300, 2485, 2640), 32, fill="#f7fbff", outline="#bed8f3", width=4)
    draw.rounded_rectangle((2530, 300, 5110, 2640), 32, fill="#f6fcfa", outline="#b7dfd5", width=4)
    draw.text((140, 332), "IMPORT / INBOUND", font=F_LANE, fill=IMPORT)
    draw.text((2580, 332), "EXPORT / OUTBOUND", font=F_LANE, fill=EXPORT)

    # Import relationships.
    edge(draw, "T_OIMMAIN", "T_OIMACCT", "F_OIMBLID", IMPORT)
    edge(draw, "T_OIMMAIN", "T_OIMCONTAINER", "F_OIMBLID", IMPORT)
    edge(draw, "T_OIMMAIN", "T_OIHMAIN", "F_OIMBLID", IMPORT)
    edge(draw, "T_OIHMAIN", "T_OIHACCT", "F_OIHBLID", IMPORT)
    edge(draw, "T_OIHMAIN", "T_OIHCONTAINER", "F_OIHBLID", IMPORT)
    edge(draw, "T_OIHMAIN", "T_OIHPONO", "F_OIHBLID", IMPORT)
    edge(draw, "T_OIMCONTAINER", "T_OIHCONTAINER", "F_OIMCntID", IMPORT, dashed=True)

    # Export relationships.
    edge(draw, "T_OOMMAIN", "T_OOMACCT", "F_OOMBLID", EXPORT)
    edge(draw, "T_OOMMAIN", "T_OOMCONTAINER", "F_OOMBLID", EXPORT)
    edge(draw, "T_OOMMAIN", "T_OOHMAIN", "F_OOMBLID", EXPORT)
    edge(draw, "T_OOHMAIN", "T_OOHACCT", "F_OOHBLID", EXPORT)
    edge(draw, "T_OOHMAIN", "T_OOHCONTAINER", "F_OOHBLID", EXPORT)
    edge(draw, "T_OOHMAIN", "T_OOHPONO", "F_OOHBLID", EXPORT)
    edge(draw, "T_OOMCONTAINER", "T_OOHCONTAINER", "F_OOMCNTID", EXPORT, dashed=True)
    edge(draw, "T_OOHQUOTATION", "T_OOHMAIN", "F_QuoteID", QUOTE, dashed=True)
    edge(draw, "T_OOHQUOTATION", "T_OOHQUODETAIL", "F_QuoteHDID", QUOTE)

    for name in ["T_OIMMAIN", "T_OIMACCT", "T_OIMCONTAINER", "T_OIHMAIN", "T_OIHACCT", "T_OIHCONTAINER", "T_OIHPONO"]:
        draw_card(draw, name, IMPORT, IMPORT_SOFT)
    for name in ["T_OOMMAIN", "T_OOMACCT", "T_OOMCONTAINER", "T_OOHMAIN", "T_OOHACCT", "T_OOHCONTAINER", "T_OOHPONO"]:
        draw_card(draw, name, EXPORT, EXPORT_SOFT)
    for name in ["T_OOHQUOTATION", "T_OOHQUODETAIL"]:
        draw_card(draw, name, QUOTE, QUOTE_SOFT)
    for name in ["T_OTHERINFO", "T_PICKUPINFO"]:
        draw_card(draw, name, GENERIC, GENERIC_SOFT)

    draw.text((140, 2745), "SHARED POLYMORPHIC DETAILS", font=F_LANE, fill=GENERIC)
    draw.text((140, 2810), "F_TBNAME + F_TBID identify the owning shipment table and record.", font=F_NOTE, fill=MUTED)

    legend_y = 3290
    draw.line((140, legend_y - 44, W - 140, legend_y - 44), fill=LINE, width=3)
    draw.line((140, legend_y, 240, legend_y), fill=IMPORT, width=5)
    draw.text((260, legend_y - 17), "Direct ID link inferred from matching key names", font=F_NOTE, fill=INK)
    for start in range(1010, 1110, 24):
        draw.line((start, legend_y, min(start + 13, 1110), legend_y), fill=GENERIC, width=5)
    draw.text((1130, legend_y - 17), "Optional, allocation or polymorphic link", font=F_NOTE, fill=INK)
    draw.text((2410, legend_y - 17), "PK = database primary key   •   LINK = relationship column", font=F_NOTE, fill=INK)
    draw.text((140, 3350), "Business foreign keys are not declared in SQL Server; validate these logical relationships before enforcing constraints or cascade behavior.", font=F_NOTE, fill=MUTED)

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(OUTPUT, "PNG", optimize=True)
    print(f"Created {OUTPUT} ({W}x{H})")


if __name__ == "__main__":
    main()
