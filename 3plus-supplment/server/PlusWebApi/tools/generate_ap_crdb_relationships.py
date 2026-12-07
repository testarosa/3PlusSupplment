from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
DOCS = ROOT / "docs"
W, H = 4600, 2750
BG, CARD, INK, MUTED, BORDER = "#f5f7fb", "#ffffff", "#172033", "#60708a", "#cfd7e6"
BLUE, BLUE_SOFT = "#1769c2", "#e5f1ff"
GREEN, GREEN_SOFT = "#087b65", "#e1f5ef"
ORANGE, ORANGE_SOFT = "#9a5a00", "#fff0d6"
PURPLE, PURPLE_SOFT = "#6842a0", "#eee7f8"


def font(size: int, bold: bool = False):
    return ImageFont.truetype(str(Path("C:/Windows/Fonts") / ("segoeuib.ttf" if bold else "segoeui.ttf")), size)


F_TITLE, F_SUBTITLE, F_LANE = font(66, True), font(27), font(34, True)
F_CARD, F_ROLE, F_FIELD, F_BADGE, F_EDGE, F_NOTE = font(27, True), font(19), font(22), font(15, True), font(18, True), font(20)
CARD_W, CARD_H = 680, 350


def draw_card(draw, x, y, name, role, fields, color, soft):
    draw.rounded_rectangle((x, y, x + CARD_W, y + CARD_H), 22, fill=CARD, outline=BORDER, width=3)
    draw.rounded_rectangle((x + 3, y + 3, x + CARD_W - 3, y + 93), 19, fill=soft)
    draw.rectangle((x + 3, y + 70, x + CARD_W - 3, y + 93), fill=soft)
    draw.text((x + 24, y + 13), name, font=F_CARD, fill=INK)
    draw.text((x + 24, y + 53), role, font=F_ROLE, fill=MUTED)
    fy = y + 110
    for badge, field in fields:
        if badge:
            bw = 58 if badge == "LINK" else 49 if badge == "VIEW" else 37
            draw.rounded_rectangle((x + 24, fy + 3, x + 24 + bw, fy + 29), 7, fill=color if badge == "PK" else MUTED)
            draw.text((x + 30, fy + 5), badge, font=F_BADGE, fill="#ffffff")
            tx = x + 38 + bw
        else:
            draw.ellipse((x + 31, fy + 12, x + 39, fy + 20), fill=BORDER)
            tx = x + 54
        draw.text((tx, fy), field, font=F_FIELD, fill=INK)
        fy += 54


def connect(draw, start, end, label, color, dashed=False):
    x1, y1 = start
    x2, y2 = end
    midx = (x1 + x2) // 2
    points = [(x1, y1), (midx, y1), (midx, y2), (x2, y2)]
    for a, b in zip(points, points[1:]):
        length = abs(b[0] - a[0]) + abs(b[1] - a[1])
        if dashed:
            for offset in range(0, length, 23):
                finish = min(offset + 12, length)
                if a[0] == b[0]:
                    d = 1 if b[1] >= a[1] else -1
                    draw.line((a[0], a[1] + d * offset, a[0], a[1] + d * finish), fill=color, width=4)
                else:
                    d = 1 if b[0] >= a[0] else -1
                    draw.line((a[0] + d * offset, a[1], a[0] + d * finish, a[1]), fill=color, width=4)
        else:
            draw.line((*a, *b), fill=color, width=5)
    draw.polygon([(x2, y2), (x2 - 17, y2 - 11), (x2 - 17, y2 + 11)], fill=color)
    box = draw.textbbox((0, 0), label, font=F_EDGE)
    tx, ty = midx - (box[2] - box[0]) // 2, (y1 + y2) // 2 - 15
    draw.rounded_rectangle((tx - 8, ty - 3, tx + box[2] - box[0] + 8, ty + 28), 7, fill=BG)
    draw.text((tx, ty), label, font=F_EDGE, fill=color)


def base(title, subtitle):
    image = Image.new("RGB", (W, H), BG)
    draw = ImageDraw.Draw(image)
    draw.text((130, 60), title, font=F_TITLE, fill=INK)
    draw.text((130, 150), subtitle, font=F_SUBTITLE, fill=MUTED)
    draw.rounded_rectangle((85, 285, 2250, 2050), 30, fill="#f7fbff", outline="#bed8f3", width=4)
    draw.rounded_rectangle((2310, 285, 4515, 2050), 30, fill="#f6fcfa", outline="#b7dfd5", width=4)
    draw.rounded_rectangle((85, 2110, 4515, 2630), 30, fill="#fffaf0", outline="#efd7a8", width=4)
    return image, draw


def accounts_payable():
    image, draw = base("Accounts Payable Logical Relationships", "PLUS database  •  vendor invoices, charge lines, payment allocations, and general-ledger postings")
    draw.text((135, 320), "VENDOR AND SOURCE", font=F_LANE, fill=BLUE)
    draw.text((2360, 320), "PAYABLE AND POSTING", font=F_LANE, fill=GREEN)
    draw.text((135, 2140), "REPORTING", font=F_LANE, fill=ORANGE)
    cards = {
        "company": (150, 520, "T_COMPANY", "Vendor / pay-to party", [("PK", "F_ID"), ("", "F_SName / F_FName"), ("", "Terms / account"), ("", "Active / credit status")], BLUE, BLUE_SOFT),
        "source": (150, 1200, "SHIPMENT", "Freight source record", [("PK", "F_ID"), ("LINK", "table name + ID"), ("", "Ocean / Air / other"), ("", "Operational reference")], PURPLE, PURPLE_SOFT),
        "ap": (1300, 520, "T_APHD", "Payable invoice header", [("PK", "F_ID"), ("LINK", "F_PayTo → company"), ("LINK", "F_TBName + F_TBID"), ("", "Invoice / due / paid")], BLUE, BLUE_SOFT),
        "line": (1300, 1200, "T_APDETAIL", "Payable charge lines", [("PK", "F_ID"), ("LINK", "F_APHDID"), ("LINK", "F_STBName + F_STBID"), ("", "Code / amount / expense")], BLUE, BLUE_SOFT),
        "depo": (2470, 520, "T_DEPOHD", "Payment / deposit header", [("PK", "F_ID"), ("", "Paid-to / bill-to"), ("", "Check / currency / date"), ("", "Void / bank status")], GREEN, GREEN_SOFT),
        "alloc": (2470, 1200, "T_DEPODETAIL", "Payment allocations", [("PK", "F_ID"), ("LINK", "F_DEPOHDID"), ("LINK", "F_TBName + F_TBID"), ("", "Amount / GL / branch")], GREEN, GREEN_SOFT),
        "slip": (3650, 520, "T_SLIPHD", "General-ledger posting", [("PK", "F_ID"), ("LINK", "F_TBName + F_TBID"), ("", "Branch / post date"), ("", "Debit / credit totals")], ORANGE, ORANGE_SOFT),
        "slipline": (3650, 1200, "T_SLIPDETAIL", "General-ledger lines", [("PK", "F_ID"), ("LINK", "F_HDID"), ("LINK", "F_STBName + F_STBID"), ("", "GL / debit / credit")], ORANGE, ORANGE_SOFT),
        "view": (1950, 2170, "V_AP", "Payables reporting view", [("VIEW", "Vendor and shipment"), ("", "Invoice / due date"), ("", "Invoice and paid totals"), ("", "Open balance source")], PURPLE, PURPLE_SOFT),
    }
    for card in cards.values(): draw_card(draw, *card)
    connect(draw, (830, 695), (1300, 695), "F_PayTo", BLUE)
    connect(draw, (830, 1375), (1300, 695), "F_TBName + F_TBID", PURPLE, True)
    connect(draw, (1980, 695), (2470, 1375), "payable allocation", GREEN, True)
    connect(draw, (1980, 1375), (3650, 1375), "posting source", ORANGE, True)
    connect(draw, (3150, 695), (3650, 695), "posting owner", ORANGE, True)
    draw.line((1640, 870, 1640, 1200), fill=BLUE, width=5); draw.polygon([(1640, 1200), (1628, 1182), (1652, 1182)], fill=BLUE)
    draw.line((2810, 870, 2810, 1200), fill=GREEN, width=5); draw.polygon([(2810, 1200), (2798, 1182), (2822, 1182)], fill=GREEN)
    draw.line((3990, 870, 3990, 1200), fill=ORANGE, width=5); draw.polygon([(3990, 1200), (3978, 1182), (4002, 1182)], fill=ORANGE)
    draw.text((130, 2670), "Solid = header/detail or company link   •   Dashed = polymorphic table-name + ID link   •   SQL declares no business foreign keys", font=F_NOTE, fill=INK)
    image.save(DOCS / "accounts-payable-relationships.png", "PNG", optimize=True)


def credit_debit():
    image, draw = base("Credit / Debit Memo Logical Relationships", "PLUS database  •  agent adjustments, memo lines, settlement allocations, and general-ledger postings")
    draw.text((135, 320), "AGENT AND SOURCE", font=F_LANE, fill=BLUE)
    draw.text((2360, 320), "SETTLEMENT AND POSTING", font=F_LANE, fill=GREEN)
    draw.text((135, 2140), "REPORTING AND BRANCH LINKS", font=F_LANE, fill=ORANGE)
    cards = {
        "company": (150, 520, "T_COMPANY", "Agent / business party", [("PK", "F_ID"), ("", "F_SName / F_FName"), ("", "Terms / account"), ("", "Active / credit status")], BLUE, BLUE_SOFT),
        "source": (150, 1200, "SHIPMENT", "Freight source record", [("PK", "F_ID"), ("LINK", "table name + ID"), ("", "Ocean / Air / other"), ("", "Operational reference")], PURPLE, PURPLE_SOFT),
        "memo": (1300, 520, "T_CRDBHD", "Credit / debit memo header", [("PK", "F_ID"), ("LINK", "F_Agent → company"), ("LINK", "F_TBName + F_TBID"), ("", "Total / paid / settled")], BLUE, BLUE_SOFT),
        "line": (1300, 1200, "T_CRDBDETAIL", "Memo adjustment lines", [("PK", "F_ID"), ("LINK", "F_CrDbHDID"), ("LINK", "F_STBName + F_STBID"), ("", "Debit / credit / share")], BLUE, BLUE_SOFT),
        "depo": (2470, 520, "T_DEPOHD", "Settlement header", [("PK", "F_ID"), ("", "Paid-to / bill-to"), ("", "Check / currency / date"), ("", "Void / bank status")], GREEN, GREEN_SOFT),
        "alloc": (2470, 1200, "T_DEPODETAIL", "Settlement allocations", [("PK", "F_ID"), ("LINK", "F_DEPOHDID"), ("LINK", "F_TBName + F_TBID"), ("", "Amount / GL / branch")], GREEN, GREEN_SOFT),
        "slip": (3650, 520, "T_SLIPHD", "General-ledger posting", [("PK", "F_ID"), ("LINK", "F_TBName + F_TBID"), ("", "Branch / post date"), ("", "Debit / credit totals")], ORANGE, ORANGE_SOFT),
        "slipline": (3650, 1200, "T_SLIPDETAIL", "General-ledger lines", [("PK", "F_ID"), ("LINK", "F_HDID"), ("LINK", "F_STBName + F_STBID"), ("", "GL / debit / credit")], ORANGE, ORANGE_SOFT),
        "view": (1530, 2170, "V_CRDB", "Credit/debit reporting view", [("VIEW", "Agent and shipment"), ("", "Memo / reference"), ("", "Total / paid / settled"), ("", "Open balance source")], PURPLE, PURPLE_SOFT),
        "branch": (2400, 2170, "T_CRDBHD (BRANCH)", "Optional cross-branch memo", [("LINK", "F_BRANCHDB"), ("LINK", "F_BRANCHCRDBID"), ("", "Remote branch database"), ("", "Related memo identifier")], ORANGE, ORANGE_SOFT),
    }
    for card in cards.values(): draw_card(draw, *card)
    connect(draw, (830, 695), (1300, 695), "F_Agent", BLUE)
    connect(draw, (830, 1375), (1300, 695), "F_TBName + F_TBID", PURPLE, True)
    connect(draw, (1980, 695), (2470, 1375), "memo allocation", GREEN, True)
    connect(draw, (1980, 1375), (3650, 1375), "posting source", ORANGE, True)
    connect(draw, (3150, 695), (3650, 695), "posting owner", ORANGE, True)
    draw.line((1640, 870, 1640, 1200), fill=BLUE, width=5); draw.polygon([(1640, 1200), (1628, 1182), (1652, 1182)], fill=BLUE)
    draw.line((2810, 870, 2810, 1200), fill=GREEN, width=5); draw.polygon([(2810, 1200), (2798, 1182), (2822, 1182)], fill=GREEN)
    draw.line((3990, 870, 3990, 1200), fill=ORANGE, width=5); draw.polygon([(3990, 1200), (3978, 1182), (4002, 1182)], fill=ORANGE)
    draw.text((130, 2670), "Solid = header/detail or company link   •   Dashed = polymorphic table-name + ID link   •   SQL declares no business foreign keys", font=F_NOTE, fill=INK)
    image.save(DOCS / "credit-debit-memo-relationships.png", "PNG", optimize=True)


if __name__ == "__main__":
    DOCS.mkdir(parents=True, exist_ok=True)
    accounts_payable()
    credit_debit()
    print("Created Accounts Payable and Credit/Debit relationship diagrams")
