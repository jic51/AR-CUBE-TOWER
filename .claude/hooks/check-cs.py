#!/usr/bin/env python3
"""Comprueba el equilibrio de llaves de un .cs recien editado.

Sin dependencias a proposito: aqui no hay Unity ni compilador de C#, y un
hook que necesite instalar algo no sirve en las tres maquinas del proyecto.
No sustituye a compilar — no ve tipos, ni APIs de Unity, ni referencias que
falten. Solo caza el fallo que deja el archivo irrecuperable: una llave,
un parentesis o una comilla sin cerrar.

Lee el JSON del hook por stdin, saca file_path y sale con codigo 2 si el
archivo quedo descuadrado.
"""
import json
import sys

PARES = {'}': '{', ')': '(', ']': '['}
ABRE = set(PARES.values())


def analizar(src):
    """Devuelve (lista_de_errores, pila_final)."""
    pila, errores = [], []
    i, linea, n = 0, 1, len(src)
    while i < n:
        c = src[i]

        if c == '\n':
            linea += 1
            i += 1
        elif c == '/' and i + 1 < n and src[i + 1] == '/':
            while i < n and src[i] != '\n':
                i += 1
        elif c == '/' and i + 1 < n and src[i + 1] == '*':
            i += 2
            while i + 1 < n and not (src[i] == '*' and src[i + 1] == '/'):
                if src[i] == '\n':
                    linea += 1
                i += 1
            i += 2
        elif c == '@' and i + 1 < n and src[i + 1] == '"':
            # cadena textual: "" es una comilla escapada
            i += 2
            while i < n:
                if src[i] == '"':
                    if i + 1 < n and src[i + 1] == '"':
                        i += 2
                        continue
                    i += 1
                    break
                if src[i] == '\n':
                    linea += 1
                i += 1
        elif c in '"\'':
            comilla, inicio, i = c, linea, i + 1
            cerrada = False
            while i < n:
                if src[i] == '\\':
                    i += 2
                    continue
                if src[i] == comilla:
                    i += 1
                    cerrada = True
                    break
                if src[i] == '\n':
                    break
                i += 1
            if not cerrada:
                errores.append(f"linea {inicio}: cadena sin cerrar ({comilla})")
        elif c in ABRE:
            pila.append((c, linea))
            i += 1
        elif c in PARES:
            if not pila:
                errores.append(f"linea {linea}: '{c}' de mas, no hay nada abierto")
            elif pila[-1][0] != PARES[c]:
                abierto, ln = pila.pop()
                errores.append(
                    f"linea {linea}: '{c}' no corresponde a '{abierto}' de la linea {ln}")
            else:
                pila.pop()
            i += 1
        else:
            i += 1

    return errores, pila


def main():
    try:
        datos = json.load(sys.stdin)
    except Exception:
        return 0

    ruta = (datos.get("tool_input") or {}).get("file_path") or ""
    if not ruta.endswith(".cs"):
        return 0

    try:
        with open(ruta, encoding="utf-8-sig") as f:
            src = f.read()
    except OSError:
        return 0

    errores, pila = analizar(src)
    for c, ln in pila:
        errores.append(f"linea {ln}: '{c}' abierto y nunca cerrado")

    if not errores:
        return 0

    print(f"Sintaxis descuadrada en {ruta}:", file=sys.stderr)
    for e in errores[:10]:
        print(f"  - {e}", file=sys.stderr)
    if len(errores) > 10:
        print(f"  ... y {len(errores) - 10} mas", file=sys.stderr)
    print("Arreglalo antes de seguir: este archivo no compilaria.", file=sys.stderr)
    return 2


if __name__ == "__main__":
    sys.exit(main())
