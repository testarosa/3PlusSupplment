from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "docs" / "accounts-receivable-relationships.png"

W, H = 4800, 3150
BG = "#f5f7fb"
INK = "#172033"
MUTED = "#60708a"
LINE = "#cfd7e6"
INVOICE = "#1769c2"
INVOICE_SOFT = "#e5f1ff"
PAYMENT = "#087b65"
PAYMENT_SOFT = "#e1f5ef"
LEDGER = "#9a5a00"
LEDGER_SOFT = "#fff0d6"
REFERENCE = "#6842a0"
REFERENCE_SOFT = "#eee7f8"
CARD = "#ffffff"


def font(size: int, bold: bool = False):
    filename = "segoeuib.ttf" if bold else "segoeui.ttf"
    return ImageFont.truetype(str(Path("C:/Windows/Fonts") / filename), size)


F_TITLE = font(70, True)
F_SUBTITLE = font(28)
F_LANE = font(36, True)
F_CARD = font(28, True)
F_ROLE = font(20)
F_FIELD = font(23)
F_BADGE = font(16, True)
F_EDGE = font(19, True)
F_NOTE = font(21)

CARD_W, CARD_H = 690, 360

CARDS = {
    "T_COMPANY": ("Customer / bill-to party", [("PK", "F_ID"), ("", "F_SName / F_FName"), ("", "Terms / credit limit"), ("", "Credit hold / status")]),
    "SHIPMENT": ("Freight source record", [("PK", "F_ID"), ("LINK", "table name + ID"), ("", "Ocean / Air / other"), ("", "Operational reference")]),
    "T_INVOHD": ("Receivable invoice", [("PK", "F_ID"), ("LINK", "F_BillTo → company"), ("LINK", "F_TBName + F_TBID"), ("", "Invoice / due / paid")]),
    "T_INVODETAIL": ("Invoice charge lines", [("PK", "F_ID"), ("LINK", "F_INVOHDID"), ("LINK", "F_STBName + F_STBID"), ("", "Code / rate / qty / amount")]),
    "T_DEPOHD": ("Receipt / deposit header", [("PK", "F_ID"), ("LINK", "F_BillTo"), ("", "Check / currency / date"), ("", "Void / deposit bank")]),
    "T_DEPODETAIL": ("Receipt allocations", [("PK", "F_ID"), ("LINK", "F_DEPOHDID"), ("LINK", "F_TBName + F_TBID"), ("", "Amount / GL / branch")]),
    "T_SLIPHD": ("General-ledger posting", [("PK", "F_ID"), ("LINK", "F_TBName + F_TBID"), ("", "Branch / post date"), ("", "Debit / credit totals")]),
    "T_SLIPDETAIL": ("General-ledger lines", [("PK", "F_ID"), ("LINK", "F_HDID"), ("LINK", "F_STBName + F_STBID"), ("", "GL / debit / credit")]),
    "T_CRDBHD": ("Credit / debit memo", [("PK", "F_ID"), ("LINK", "F_TBName + F_TBID"), ("", "Agent / due date"), ("", "Debit / credit total")]),
    "T_CRDBDETAIL": ("Memo charge lines", [("PK", "F_ID"), ("LINK", "F_CRDBHDID"), ("LINK", "F_STBName + F_STBID"), ("", "Revenue / cost / share")]),
    "V_ARCOLLECT": ("Collection aging view", [("VIEW", "Customer balance"), ("", "Current / past due"), ("", "15 / 30 / 45 / 60 / 90+"), ("", "Last payment / follow-up")]),
    "VW_ACCOUNTS_RECEIVABLE": ("Invoice balance view", [("VIEW", "Shipment + customer"), ("", "Invoice amount"), ("", "Paid amount"), ("", "Open balance source")]),
}

POSITIONS = {
    "T_COMPANY": (180, 520),
    "SHIPMENT": (180, 1120),
    "T_INVOHD": (1340, 520),
    "T_INVODETAIL": (1340, 1120),
    "T_DEPOHD": (2580, 520),
    "T_DEPODETAIL": (2580, 1120),
    "T_SLIPHD": (3820, 520),
    "T_SLIPDETAIL": (3820, 1120),
    "T_CRDBHD": (1340, 2110),
    "T_CRDBDETAIL": (2180, 2110),
    "V_ARCOLLECT": (3020, 2110),
    "VW_ACCOUNTS_RECEIVABLE": (3860, 2110),
}


def center(name: str):
    x, y = POSITIONS[name]
    return x + CARD_W // 2, y + CARD_H // 2


def edge(draw, parent: str, child: str, label: str, color: str, dashed: bool = False, horizontal: bool = False):
    x1, y1 = center(parent)
    x2, y2 = center(child)
    if horizontal:
        start = (x1 + CARD_W // 2, y1)
        end = (x2 - CARD_W // 2, y2)
        mid = ((start[0] + end[0]) // 2, start[1])
        points = [start, mid, (mid[0], end[1]), end]
    else:
        start = (x1, y1 + CARD_H // 2)
        end = (x2, y2 - CARD_H // 2)
        mid = (x1, (start[1] + end[1]) // 2)
        points = [start, mid, (x2, mid[1]), end]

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

    if horizontal:
        draw.polygon([(end[0], end[1]), (end[0] - 18, end[1] - 12), (end[0] - 18, end[1] + 12)], fill=color)
    else:
        draw.polygon([(end[0], end[1]), (end[0] - 12, end[1] - 18), (end[0] + 12, end[1] - 18)], fill=color)

    bounds = draw.textbbox((0, 0), label, font=F_EDGE)
    tx = (start[0] + end[0]) // 2 - (bounds[2] - bounds[0]) // 2
    ty = (start[1] + end[1]) // 2 - 16
    draw.rounded_rectangle((tx - 9, ty - 4, tx + bounds[2] - bounds[0] + 9, ty + 29), 8, fill=BG)
    draw.text((tx, ty), label, font=F_EDGE, fill=color)


def draw_card(draw, name: str, color: str, soft: str):
    x, y = POSITIONS[name]
    role, fields = CARDS[name]
    draw.rounded_rectangle((x, y, x + CARD_W, y + CARD_H), 22, fill=CARD, outline=LINE, width=3)
    draw.rounded_rectangle((x + 3, y + 3, x + CARD_W - 3, y + 96), 19, fill=soft)
    draw.rectangle((x + 3, y + 72, x + CARD_W - 3, y + 96), fill=soft)
    draw.text((x + 25, y + 14), name, font=F_CARD, fill=INK)
    draw.text((x + 25, y + 55), role, font=F_ROLE, fill=MUTED)

    field_y = y + 113
    for badge, field in fields:
        if badge:
            badge_width = 57 if badge == "LINK" else 50 if badge == "VIEW" else 38
            badge_color = color if badge == "PK" else MUTED
            draw.rounded_rectangle((x + 25, field_y + 3, x + 25 + badge_width, field_y + 30), 7, fill=badge_color)
            draw.text((x + 31, field_y + 5), badge, font=F_BADGE, fill="#ffffff")
            text_x = x + 39 + badge_width
        else:
            draw.ellipse((x + 32, field_y + 12, x + 40, field_y + 20), fill=LINE)
            text_x = x + 55
        draw.text((text_x, field_y), field, font=F_FIELD, fill=INK)
        field_y += 56


def main():
    image = Image.new("RGB", (W, H), BG)
    draw = ImageDraw.Draw(image)

    draw.text((140, 65), "Accounts Receivable Logical Relationships", font=F_TITLE, fill=INK)
    draw.text((140, 160), "PLUS database  •  customer invoices, receipt allocations, credit/debit memos, and general-ledger postings", font=F_SUBTITLE, fill=MUTED)

    draw.rounded_rectangle((90, 300, 2350, 1750), 30, fill="#f7fbff", outline="#bed8f3", width=4)
    draw.rounded_rectangle((2400, 300, 4750, 1750), 30, fill="#f6fcfa", outline="#b7dfd5", width=4)
    draw.rounded_rectangle((90, 1850, 4750, 2920), 30, fill="#fffaf0", outline="#efd7a8", width=4)
    draw.text((140, 330), "CUSTOMER BILLING", font=F_LANE, fill=INVOICE)
    draw.text((2450, 330), "CASH RECEIPTS AND LEDGER", font=F_LANE, fill=PAYMENT)
    draw.text((140, 1885), "ADJUSTMENTS AND REPORTING", font=F_LANE, fill=LEDGER)

    edge(draw, "T_COMPANY", "T_INVOHD", "F_BillTo", INVOICE, horizontal=True)
    edge(draw, "SHIPMENT", "T_INVOHD", "F_TBName + F_TBID", REFERENCE, dashed=True, horizontal=True)
    edge(draw, "T_INVOHD", "T_INVODETAIL", "F_INVOHDID", INVOICE)
    edge(draw, "T_DEPOHD", "T_DEPODETAIL", "F_DEPOHDID", PAYMENT)
    edge(draw, "T_INVOHD", "T_DEPODETAIL", "invoice allocation", PAYMENT, dashed=True, horizontal=True)
    edge(draw, "T_SLIPHD", "T_SLIPDETAIL", "F_HDID", LEDGER)
    edge(draw, "T_INVOHD", "T_SLIPHD", "posting owner", LEDGER, dashed=True, horizontal=True)
    edge(draw, "T_CRDBHD", "T_CRDBDETAIL", "F_CRDBHDID", LEDGER, horizontal=True)

    for name in ["T_COMPANY", "SHIPMENT", "T_INVOHD", "T_INVODETAIL"]:
        draw_card(draw, name, INVOICE, INVOICE_SOFT if name != "SHIPMENT" else REFERENCE_SOFT)
    for name in ["T_DEPOHD", "T_DEPODETAIL"]:
        draw_card(draw, name, PAYMENT, PAYMENT_SOFT)
    for name in ["T_SLIPHD", "T_SLIPDETAIL", "T_CRDBHD", "T_CRDBDETAIL"]:
        draw_card(draw, name, LEDGER, LEDGER_SOFT)
    for name in ["V_ARCOLLECT", "VW_ACCOUNTS_RECEIVABLE"]:
        draw_card(draw, name, REFERENCE, REFERENCE_SOFT)

    draw.text((140, 2980), "Solid = header/detail or customer link   •   Dashed = polymorphic F_TBName + F_TBID link   •   PK = primary key   •   VIEW = read-only reporting", font=F_NOTE, fill=INK)
    draw.text((3020, 2980), "SQL Server declares no business foreign keys; these relationships are logical.", font=F_NOTE, fill=MUTED)

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(OUTPUT, "PNG", optimize=True)
    print(f"Created {OUTPUT} ({W}x{H})")


if __name__ == "__main__":
    main()
