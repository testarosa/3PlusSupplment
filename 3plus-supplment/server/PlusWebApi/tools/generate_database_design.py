from __future__ import annotations

import re
from collections import OrderedDict
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
CONTEXT = ROOT / "Data" / "PlusDbContext.cs"
OUTPUT = ROOT / "docs" / "database-design.png"

WIDTH = 5200
MARGIN = 140
GAP = 48
CARD_WIDTH = (WIDTH - 2 * MARGIN - 2 * GAP) // 3

COLORS = {
    "background": "#f6f7fb",
    "ink": "#172033",
    "muted": "#61708a",
    "card": "#ffffff",
    "line": "#d9dfeb",
    "table": "#2366d1",
    "view": "#7a4bb7",
    "air": "#dcecff",
    "ocean": "#dff4ee",
    "accounting": "#fff0d8",
    "warehouse": "#fce5e8",
    "reference": "#ece6ff",
    "document": "#e3f0f5",
    "security": "#e8ebf0",
    "customs": "#fff6cf",
    "reporting": "#eee6f7",
}


def font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont:
    name = "segoeuib.ttf" if bold else "segoeui.ttf"
    return ImageFont.truetype(str(Path("C:/Windows/Fonts") / name), size)


TITLE = font(76, True)
SUBTITLE = font(30)
FLOW = font(28, True)
CARD_TITLE = font(34, True)
CARD_META = font(23)
ITEM = font(21)
FOOTER = font(24)


def parse_entities() -> list[dict[str, object]]:
    source = CONTEXT.read_text(encoding="utf-8-sig")
    block_pattern = re.compile(
        r"modelBuilder\.Entity<(?P<entity>[^>]+)>\(entity =>\s*\{(?P<body>.*?)^        \}\);",
        re.MULTILINE | re.DOTALL,
    )
    entities: list[dict[str, object]] = []
    for match in block_pattern.finditer(source):
        body = match.group("body")
        mapping = re.search(r'\.To(?P<kind>Table|View)\("(?P<name>[^"]+)"', body)
        if not mapping:
            continue
        entities.append(
            {
                "entity": match.group("entity"),
                "name": mapping.group("name"),
                "kind": mapping.group("kind"),
                "columns": len(re.findall(r"entity\.Property\(", body)),
            }
        )
    return entities


def module_for(entity: dict[str, object]) -> str:
    name = str(entity["name"])
    upper = name.upper()
    kind = str(entity["kind"])

    if kind == "View":
        return "Reporting & integration views"
    if upper.startswith(("T_CODE", "T_COMPANY", "T_DOMAIN", "T_SETTINGS", "T_ODTC")):
        return "Reference & master data"
    if upper.startswith(("T_SECURITY", "T_USER", "T_INTUSER", "T_INITCLIENT")):
        return "Security & platform"
    if upper.startswith(("T_DOC", "T_EDI", "T_LOG", "T_NLOG", "T_WEB", "T_IFTMAN")):
        return "Documents, EDI & logs"
    if upper.startswith(("T_OIH", "T_OIM", "T_OOH", "T_OOM", "T_OTHER", "T_PICKUP")):
        return "Ocean freight"
    if upper.startswith(("T_AES", "T_AIH", "T_AIM", "T_AOH", "T_AOM", "T_AOTHER", "T_ABI")):
        return "Air freight"
    if upper.startswith(("T_CA", "T_CFS", "T_BL", "T_BNX", "T_GEN")):
        return "Customs & cargo operations"
    if upper.startswith(("T_W", "T_INVEN", "T_TLOAD", "T_TRUK")):
        return "Warehouse & trucking"
    if upper.startswith(("T_AP", "T_AUTOCHG", "T_BATCH", "T_CORR", "T_CRDB", "T_DEPO", "T_INVO", "T_JOUR", "T_PO", "T_RATE", "T_SLIP", "T_GL")) or upper == "INVOICE":
        return "Accounting & finance"
    return "Shared operations"


MODULE_COLORS = OrderedDict(
    [
        ("Air freight", COLORS["air"]),
        ("Ocean freight", COLORS["ocean"]),
        ("Customs & cargo operations", COLORS["customs"]),
        ("Accounting & finance", COLORS["accounting"]),
        ("Warehouse & trucking", COLORS["warehouse"]),
        ("Reference & master data", COLORS["reference"]),
        ("Documents, EDI & logs", COLORS["document"]),
        ("Security & platform", COLORS["security"]),
        ("Shared operations", COLORS["security"]),
        ("Reporting & integration views", COLORS["reporting"]),
    ]
)


def text_width(draw: ImageDraw.ImageDraw, value: str, text_font: ImageFont.FreeTypeFont) -> int:
    return int(draw.textbbox((0, 0), value, font=text_font)[2])


def ellipsize(draw: ImageDraw.ImageDraw, value: str, max_width: int) -> str:
    if text_width(draw, value, ITEM) <= max_width:
        return value
    while value and text_width(draw, value + "…", ITEM) > max_width:
        value = value[:-1]
    return value + "…"


def card_height(count: int) -> int:
    rows = (count + 1) // 2
    return 126 + rows * 34 + 34


def draw_flow(draw: ImageDraw.ImageDraw, y: int) -> int:
    labels = ["Reference data", "Freight operations", "Documents / EDI", "Accounting", "Reporting"]
    box_gap = 38
    usable = WIDTH - 2 * MARGIN
    box_width = (usable - box_gap * 4) // 5
    box_height = 118
    for index, label in enumerate(labels):
        x = MARGIN + index * (box_width + box_gap)
        draw.rounded_rectangle((x, y, x + box_width, y + box_height), 24, fill=COLORS["card"], outline=COLORS["line"], width=3)
        bounds = draw.textbbox((0, 0), label, font=FLOW)
        draw.text((x + (box_width - (bounds[2] - bounds[0])) / 2, y + 37), label, font=FLOW, fill=COLORS["ink"])
        if index < len(labels) - 1:
            line_y = y + box_height // 2
            start_x = x + box_width + 8
            end_x = x + box_width + box_gap - 8
            draw.line((start_x, line_y, end_x, line_y), fill=COLORS["muted"], width=5)
            draw.polygon([(end_x, line_y), (end_x - 15, line_y - 10), (end_x - 15, line_y + 10)], fill=COLORS["muted"])
    return y + box_height


def draw_card(draw: ImageDraw.ImageDraw, x: int, y: int, title: str, entities: list[dict[str, object]], fill: str) -> int:
    height = card_height(len(entities))
    draw.rounded_rectangle((x, y, x + CARD_WIDTH, y + height), 28, fill=COLORS["card"], outline=COLORS["line"], width=3)
    draw.rounded_rectangle((x + 3, y + 3, x + CARD_WIDTH - 3, y + 92), 25, fill=fill)
    draw.rectangle((x + 3, y + 65, x + CARD_WIDTH - 3, y + 92), fill=fill)
    draw.text((x + 30, y + 22), title, font=CARD_TITLE, fill=COLORS["ink"])
    draw.text((x + CARD_WIDTH - 205, y + 31), f"{len(entities)} entities", font=CARD_META, fill=COLORS["muted"])

    inner_gap = 24
    inner_width = (CARD_WIDTH - 60 - inner_gap) // 2
    rows = (len(entities) + 1) // 2
    for index, entity in enumerate(entities):
        column = index // rows
        row = index % rows
        item_x = x + 30 + column * (inner_width + inner_gap)
        item_y = y + 111 + row * 34
        marker = "T" if entity["kind"] == "Table" else "V"
        marker_color = COLORS["table"] if marker == "T" else COLORS["view"]
        draw.rounded_rectangle((item_x, item_y + 4, item_x + 27, item_y + 28), 6, fill=marker_color)
        draw.text((item_x + 8, item_y + 3), marker, font=font(17, True), fill="#ffffff")
        label = f"{entity['name']}  · {entity['columns']} cols"
        draw.text((item_x + 38, item_y), ellipsize(draw, label, inner_width - 38), font=ITEM, fill=COLORS["ink"])
    return height


def main() -> None:
    entities = parse_entities()
    grouped: OrderedDict[str, list[dict[str, object]]] = OrderedDict((name, []) for name in MODULE_COLORS)
    for entity in entities:
        grouped[module_for(entity)].append(entity)
    grouped = OrderedDict((name, sorted(items, key=lambda item: str(item["name"]).upper())) for name, items in grouped.items() if items)

    columns: list[list[tuple[str, list[dict[str, object]]]]] = [[], [], []]
    heights = [0, 0, 0]
    for title, items in sorted(grouped.items(), key=lambda pair: card_height(len(pair[1])), reverse=True):
        target = min(range(3), key=lambda index: heights[index])
        columns[target].append((title, items))
        heights[target] += card_height(len(items)) + GAP

    content_top = 520
    image_height = content_top + max(heights) + 270
    image = Image.new("RGB", (WIDTH, image_height), COLORS["background"])
    draw = ImageDraw.Draw(image)

    draw.text((MARGIN, 76), "PLUS Database Design", font=TITLE, fill=COLORS["ink"])
    table_count = sum(1 for entity in entities if entity["kind"] == "Table")
    view_count = len(entities) - table_count
    draw.text(
        (MARGIN, 174),
        f"Entity Framework model overview  •  {table_count} tables  •  {view_count} views  •  {len(entities)} scaffolded entities",
        font=SUBTITLE,
        fill=COLORS["muted"],
    )
    draw.text(
        (MARGIN, 224),
        "Logical flow and module grouping inferred from schema names",
        font=SUBTITLE,
        fill=COLORS["muted"],
    )
    draw_flow(draw, 306)

    for column_index, cards in enumerate(columns):
        x = MARGIN + column_index * (CARD_WIDTH + GAP)
        y = content_top
        for title, items in cards:
            y += draw_card(draw, x, y, title, items, MODULE_COLORS[title]) + GAP

    footer_y = image_height - 180
    draw.line((MARGIN, footer_y, WIDTH - MARGIN, footer_y), fill=COLORS["line"], width=3)
    draw.rounded_rectangle((MARGIN, footer_y + 52, MARGIN + 28, footer_y + 80), 6, fill=COLORS["table"])
    draw.text((MARGIN + 42, footer_y + 48), "Table", font=FOOTER, fill=COLORS["ink"])
    draw.rounded_rectangle((MARGIN + 180, footer_y + 52, MARGIN + 208, footer_y + 80), 6, fill=COLORS["view"])
    draw.text((MARGIN + 222, footer_y + 48), "View", font=FOOTER, fill=COLORS["ink"])
    draw.text(
        (MARGIN + 430, footer_y + 48),
        "The business schema declares no foreign-key constraints; relationships are therefore not drawn as enforced links.",
        font=FOOTER,
        fill=COLORS["muted"],
    )

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(OUTPUT, "PNG", optimize=True)
    print(f"Created {OUTPUT} ({image.width}x{image.height})")


if __name__ == "__main__":
    main()
