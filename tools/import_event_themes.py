"""Crop approved UI-086 sheets. Run from any directory with Pillow installed."""
from pathlib import Path
import re
import uuid
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "artsrc/ui/events-review-v3"
OUT = ROOT / "Assets/_Project/Resources/EventPreview/Theme"
TEMPLATE = (OUT.parent / "chest.png.meta").read_text()
# Coordinates (x, y, width, height) reference the approved 1536×1024 sheets.
THEMES = {
    "quest": ([(26,39,480,175), (526,39,480,175), (1030,39,480,175)],
              {"chest-closed": (246,310,451,349), "chest-open": (797,240,473,421),
               "spark": (122,696,240,249), "halo": (460,670,350,350)}),
    "lucky": ([(22,70,495,184), (520,70,495,184), (1017,70,495,184)],
              {"chest-closed": (268,411,400,320), "chest-open": (805,286,430,445),
               "ripple": (132,789,570,190), "spark": (1155,775,198,204),
               "drop": (858,804,127,159)}),
    "spin": ([(29,45,483,197), (527,45,483,197), (1025,45,483,197)],
             {"chest-closed": (277,349,432,344), "chest-open": (800,267,447,428),
              "spark": (1082,739,284,231), "pointer": (150,713,222,278),
              "arc": (466,760,555,195)}),
}
# Fit poses to a common 448px canvas and a single floor line. The open
# Lucky lid protrudes to the left, so shift the pose to center its body.
CHEST_WIDTHS = {"quest": (373, 388), "lucky": (345, 379), "spin": (371, 384)}
OPEN_X = {"quest": -4, "lucky": -23, "spin": 12}


def folder(path):
    path.mkdir(parents=True, exist_ok=True)
    meta = path.with_suffix(".meta")
    if not meta.exists():
        meta.write_text(f"fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\nfolderAsset: yes\n"
                        "DefaultImporter:\n  externalObjects: {}\n  userData:\n"
                        "  assetBundleName:\n  assetBundleVariant:\n")


def save(image, path, border=(0, 0, 0, 0)):
    assert image.getchannel("A").getextrema()[0] == 0, path
    image.save(path)
    meta = path.with_suffix(".png.meta")
    if not meta.exists():
        data = re.sub(r"^guid: .*", "guid: " + uuid.uuid4().hex, TEMPLATE, flags=re.M)
        data = re.sub(r"spriteBorder: \{[^}]+\}", "spriteBorder: {x: %d, y: %d, z: %d, w: %d}" % border, data)
        meta.write_text(data)


def crop(sheet, rect):
    x, y, w, h = rect
    cell = sheet.crop((x, y, x + w, y + h))
    bounds = cell.getchannel("A").point(lambda a: 255 if a >= 72 else 0).getbbox()
    assert bounds, rect
    x0, y0, x1, y1 = bounds
    return cell.crop((max(0,x0-2), max(0,y0-2), min(w,x1+2), min(h,y1+2)))


def main():
    folder(OUT)
    for theme, (buttons, assets) in THEMES.items():
        dest = OUT / theme
        folder(dest)
        sheet = Image.open(SOURCE / (theme + "-sheet.png")).convert("RGBA")
        assert sheet.size == (1536, 1024)
        for state, rect in zip(("button", "button-active", "button-disabled"), buttons):
            image = crop(sheet, rect).resize((480, 180), Image.Resampling.LANCZOS)
            sides = (128, 130) if theme == "lucky" else (94, 94)
            save(image, dest / (state + ".png"), (sides[0], 60, sides[1], 60))
        for name, rect in assets.items():
            image = crop(sheet, rect)
            if name.startswith("chest-"):
                opened = name.endswith("open")
                width = CHEST_WIDTHS[theme][opened]
                height = round(image.height * width / image.width)
                scaled = image.resize((width, height), Image.Resampling.LANCZOS)
                image = Image.new("RGBA", (448, 448))
                image.paste(scaled, ((448 - width)//2 + (OPEN_X[theme] if opened else 0), 420 - height))
            save(image, dest / (name + ".png"))


if __name__ == "__main__":
    main()
