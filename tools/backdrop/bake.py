#!/usr/bin/env python3
"""테마 배경 굽기 (12-04). 사용법은 README.md.
  python3 tools/backdrop/bake.py                  # 5개 테마 모두
  python3 tools/backdrop/bake.py pros,bank        # 일부만
결과: tools/backdrop/out/{테마}_back.png(뒷벽 4096×1024) · _empty.png(빈 방, 색 맞추기용) · _floortex.png(바닥 무늬 원본)
"""
import asyncio, base64, os, pathlib, sys, time
from playwright.async_api import async_playwright

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE / "out"
THEMES = ["pros", "bank", "card", "deli", "pub"]
ARGS = ["--allow-file-access-from-files", "--use-angle=swiftshader", "--enable-unsafe-swiftshader", "--ignore-gpu-blocklist"]

async def main(themes):
    OUT.mkdir(exist_ok=True)
    async with async_playwright() as p:
        exe = os.environ.get("CHROME")  # 설치된 크롬을 쓰려면 CHROME=크롬 경로
        browser = await p.chromium.launch(args=ARGS, **({"executable_path": exe} if exe else {}))
        for t in themes:
            for mode in ("back", "empty", "floortex"):
                page = await browser.new_page(viewport={"width": 4096, "height": 1024})
                errors = []
                page.on("pageerror", lambda e: errors.append(str(e)))
                t0 = time.time()
                await page.goto((HERE / "bake.html").as_uri() + f"?mode={mode}&theme={t}")
                await page.wait_for_function("window.ready === true", timeout=300000)
                data = await page.evaluate("window.out")
                (OUT / f"{t}_{mode}.png").write_bytes(base64.b64decode(data.split(",")[1]))
                print(f"{t} {mode} {time.time() - t0:.1f}s", errors[:2], flush=True)
                await page.close()
        await browser.close()

if __name__ == "__main__":
    asyncio.run(main(sys.argv[1].split(",") if len(sys.argv) > 1 else THEMES))
