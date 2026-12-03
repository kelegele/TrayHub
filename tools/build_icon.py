"""从 icon.svg 同一组几何参数生成多尺寸 assets/icon.ico。

母版: assets/icon.svg（手绘矢量）。改任何几何参数必须同步修改 SVG 与本文件。
用法: F:/dev/miniconda3/python.exe tools/build_icon.py
"""

from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent
OUT_ICO = ROOT / "assets" / "icon.ico"
OUT_PNG = ROOT / "assets" / "icon_preview.png"
SIZES = [256, 128, 64, 48, 32, 24, 16]
SUPERSCALE = 4  # 每个目标尺寸先放大绘制再缩小，边缘平滑

# ---- 几何参数（与 assets/icon.svg 严格对应，viewBox 256×256）----
VIEW = 256.0
TILE_RADIUS = 56.0
BG_TOP = (0x2B, 0x31, 0x40)        # #2B3140
BG_BOTTOM = (0x16, 0x1A, 0x22)     # #161A22
BAR = (48.0, 168.0, 208.0, 196.0)  # x0,y0,x1,y1 托盘横条
BAR_RADIUS = 14.0
BAR_COLOR = (0xE9, 0xEE, 0xF7)     # #E9EEF7
ARROW = [(104.0, 140.0), (128.0, 104.0), (152.0, 140.0)]  # 上箭头折线
ARROW_WIDTH = 16.0
ARROW_COLOR = (0xFF, 0xC9, 0x4D)   # #FFC94D


def _gradient_tile(size: int, radius: float) -> Image.Image:
    """垂直渐变底板，圆角矩形裁切。"""
    grad = Image.new("RGB", (1, size))
    for y in range(size):
        t = y / max(size - 1, 1)
        grad.putpixel((0, y), tuple(round(b + (t_ - b) * t) for b, t_ in zip(BG_TOP, BG_BOTTOM)))
    grad = grad.resize((size, size))

    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, size - 1, size - 1], radius=radius, fill=255)

    tile = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    tile.paste(grad, (0, 0), mask)
    return tile


def draw_icon(size: int) -> Image.Image:
    """按 SVG 同一几何参数重绘 size×size 图标。"""
    big = size * SUPERSCALE
    k = big / VIEW  # 256 坐标系 → 实际像素的比例
    img = _gradient_tile(big, TILE_RADIUS * k)
    d = ImageDraw.Draw(img)

    # ② 托盘横条
    d.rounded_rectangle(
        [round(v * k) for v in BAR], radius=BAR_RADIUS * k, fill=BAR_COLOR + (255,)
    )

    # ③ 黄色上箭头：折线 + 圆角端点
    pts = [(round(x * k), round(y * k)) for x, y in ARROW]
    d.line(pts, fill=ARROW_COLOR + (255,), width=round(ARROW_WIDTH * k), joint="curve")
    r = ARROW_WIDTH * k / 2
    for x, y in (pts[0], pts[-1]):
        d.ellipse([x - r, y - r, x + r, y + r], fill=ARROW_COLOR + (255,))

    return img.resize((size, size), Image.LANCZOS)


def main() -> None:
    frames = [draw_icon(s) for s in SIZES]
    OUT_ICO.parent.mkdir(parents=True, exist_ok=True)
    # 最大尺寸作 base，其余通过 append_images 提供逐尺寸重绘的帧
    frames[0].save(OUT_ICO, format="ICO", append_images=frames[1:], sizes=[(s, s) for s in SIZES])
    frames[0].save(OUT_PNG)

    # 校验：读 ico 目录头（小端），打印实际包含的尺寸
    with OUT_ICO.open("rb") as f:
        reserved = int.from_bytes(f.read(2), "little")
        kind = int.from_bytes(f.read(2), "little")
        count = int.from_bytes(f.read(2), "little")
        entries = []
        for _ in range(count):
            data = f.read(16)
            w = data[0] or 256
            h = data[1] or 256
            entries.append(f"{w}x{h}")
    assert reserved == 0 and kind == 1, "不是合法的 ICO 文件"
    print(f"ico 写入完成: {OUT_ICO}")
    print(f"包含尺寸 ({count}): {', '.join(entries)}")


if __name__ == "__main__":
    main()
