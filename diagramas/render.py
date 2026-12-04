#!/usr/bin/env python3
"""Renderiza los diagramas Mermaid de CAFECORE a SVG y PNG usando Kroki.

Uso:
    python3 render.py

Requiere conexión a Internet. Genera:
    diagramas/svg/<nombre>.svg
    diagramas/png/<nombre>.png
"""
from pathlib import Path
import sys
import time
import urllib.error
import urllib.request

BASE = Path(__file__).resolve().parent
SVG_DIR = BASE / "svg"
PNG_DIR = BASE / "png"
KROKI = "https://kroki.io/mermaid/{formato}"


def render(source: Path, formato: str, destino: Path) -> None:
    datos = source.read_bytes()
    peticion = urllib.request.Request(
        KROKI.format(formato=formato),
        data=datos,
        headers={
            "Content-Type": "text/plain; charset=utf-8",
            "User-Agent": "CAFECORE-Diagramas/1.0",
        },
        method="POST",
    )
    with urllib.request.urlopen(peticion, timeout=90) as respuesta:
        contenido = respuesta.read()
    if not contenido:
        raise RuntimeError(f"Kroki devolvió una respuesta vacía para {source.name}")
    destino.write_bytes(contenido)
    print(f"  {destino.relative_to(BASE)} ({len(contenido):,} bytes)")


def main() -> int:
    SVG_DIR.mkdir(exist_ok=True)
    PNG_DIR.mkdir(exist_ok=True)
    fuentes = sorted(BASE.glob("*.mmd"))
    if not fuentes:
        print("No se encontraron archivos .mmd", file=sys.stderr)
        return 1

    fallos = 0
    for fuente in fuentes:
        print(f"Renderizando {fuente.name}")
        for formato, carpeta in (("svg", SVG_DIR), ("png", PNG_DIR)):
            destino = carpeta / f"{fuente.stem}.{formato}"
            try:
                render(fuente, formato, destino)
            except (urllib.error.URLError, urllib.error.HTTPError, TimeoutError, RuntimeError) as exc:
                fallos += 1
                print(f"  ERROR {formato}: {exc}", file=sys.stderr)
        time.sleep(0.4)

    if fallos:
        print(f"Terminó con {fallos} error(es).", file=sys.stderr)
        return 1
    print("Todos los diagramas se renderizaron correctamente.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
