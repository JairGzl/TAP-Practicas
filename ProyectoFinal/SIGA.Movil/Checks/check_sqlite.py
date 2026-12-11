"""Ejercita la consulta SQL de la app con SQLite, sin paquetes externos ni archivos de base de datos."""
import ast
import re
import sqlite3
from pathlib import Path

source = (Path(__file__).resolve().parents[1] / "BaseDatos.cs").read_text(encoding="utf-8")
expression = source.split(".QueryAsync<VueloLocal>(", 1)[1].split(",\n", 1)[0]
query = "".join(ast.literal_eval(part) for part in re.findall(r'"[^"\n]*"', expression))

with sqlite3.connect(":memory:") as db:
    db.execute("""CREATE TABLE Vuelos (
        Id INTEGER PRIMARY KEY, Numero TEXT NOT NULL COLLATE NOCASE UNIQUE,
        Origen TEXT, Destino TEXT, Aerolinea TEXT, Piloto TEXT, Estado TEXT
    )""")
    db.executemany("INSERT INTO Vuelos VALUES (?, ?, ?, ?, ?, ?, ?)", [
        (1, "SIGA100", "SLW", "MTY", "Aero%", "Ana", "Programado"),
        (2, "SIGA200", "MEX", "SLW", "Aero_X", "Pablo", "En vuelo"),
    ])

    def ids(term, state=None):
        return [r[0] for r in db.execute(query, (state, state, *([term] * 5)))]

    assert ids("%%") == [2, 1]
    assert ids("%slw%") == [2, 1]
    assert ids("%slw%", "Programado") == [1]
    assert ids("%!%") == [1]
    assert ids("%!_%") == [2]
    assert ids("%pablo%", "Programado") == []

print("PASS: SQLite aplica búsqueda, orden, comodines literales y filtro combinado")
