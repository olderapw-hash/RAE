from pathlib import Path
from PIL import Image


root = Path(__file__).resolve().parents[2]
source = root / "branding" / "orphea-core-logo.png"
icon = root / "branding" / "orphea-core.ico"
preview = root / "branding" / "orphea-core-256.png"

image = Image.open(source).convert("RGBA")
image.resize((256, 256), Image.Resampling.LANCZOS).save(preview, optimize=True)
image.save(
    icon,
    format="ICO",
    sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)],
)
print(icon)
