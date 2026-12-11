"""Prueba HTTP contra una instancia SIGA de laboratorio (crea vuelos ficticios)."""
import argparse
from datetime import datetime, timedelta, timezone
import json
from urllib.error import HTTPError
from urllib.parse import urljoin
from urllib.request import Request, urlopen
from uuid import uuid4


def call(base, path, status=200, *, method="GET", body=None):
    data = json.dumps(body).encode() if body is not None else None
    query = Request(base + path, data=data, method=method,
                    headers={"Content-Type": "application/json"} if data else {})
    try:
        result = urlopen(query, timeout=12)
    except HTTPError as exc:
        result = exc
    with result:
        raw = result.read()
        assert result.status == status, (method, path, status, result.status, raw)
        return json.loads(raw) if raw else None, result.headers


def smoke(base):
    flight_fields = {"id", "numero", "aerolinea", "piloto", "origen", "destino",
                     "pasajeros", "estado", "fechaRegistro"}
    position_fields = {"id", "vueloId", "numeroVuelo", "latitud", "longitud", "fechaHora", "esSimulada"}
    vuelos, posiciones = "/api/vuelos", "/api/posiciones"
    assert call(base, "/api/health")[0]["servicio"] == "SIGA"
    rows, _ = call(base, vuelos)
    assert {"SIGA101", "SIGA202"} <= {row["numero"] for row in rows}
    assert all(set(row) == flight_fields for row in rows)
    print("Health HTTP 200 y listado de semillas SQL: OK")

    flight = {"numero": "QA-" + uuid4().hex[:12], "aerolinea": "Aerolínea de prueba",
              "piloto": "Piloto ficticio", "origen": "Ciudad de México", "destino": "Mérida",
              "pasajeros": 14, "estado": "Programado"}
    for invalid in ({"numero": " "}, {"destino": " ciudad de méxico "},
                    {"pasajeros": 0}, {"estado": "Desconocido"}):
        call(base, vuelos, 400, method="POST", body=flight | invalid)
    created, headers = call(base, vuelos, 201, method="POST", body=flight)
    flight_id = created["id"]
    detail_url = f"{vuelos}/{flight_id}"
    assert headers["Location"] and urljoin(base, headers["Location"]) == base + detail_url, headers["Location"]
    assert set(created) == flight_fields and created["numero"] == flight["numero"].upper()
    assert call(base, detail_url)[0] == created
    assert datetime.fromisoformat(created["fechaRegistro"]).utcoffset() == timedelta(0)
    call(base, vuelos, 409, method="POST", body=flight)
    latest, headers = call(base, posiciones)
    assert headers["Cache-Control"] == "no-store"
    assert {row["vueloId"] for row in latest} == {row["id"] for row in call(base, vuelos)[0]}
    empty = next(row for row in latest if row["vueloId"] == flight_id)
    assert set(empty) == position_fields
    assert all(empty[key] is None for key in ("id", "latitud", "longitud", "fechaHora", "esSimulada"))
    history_url = f"{posiciones}/{created['numero']}"
    assert call(base, history_url)[0] == []
    assert call(base, detail_url, 200, method="PUT", body=flight | {"estado": "En vuelo"})[0]["estado"] == "En vuelo"
    assert call(base, detail_url)[0]["estado"] == "En vuelo"
    print("CRUD alta/consulta/cambio, HTTP 400/409 y vuelo sin posición: OK")

    newer_time = datetime.now(timezone.utc).replace(microsecond=0)
    older_time = newer_time - timedelta(seconds=60)
    sample = {"vueloId": flight_id, "numeroVuelo": " " + flight["numero"].lower() + " ",
              "latitud": 19.4, "longitud": -99.1, "fechaHora": newer_time.isoformat(), "esSimulada": True}
    for invalid in ({"latitud": 91}, {"longitud": -181}, {"latitud": "NaN"},
                    {"fechaHora": "ayer"}, {"fechaHora": "2020-01-01T12:00:00"},
                    {"esSimulada": None}, {"vueloId": 0}):
        call(base, posiciones, 400, method="POST", body=sample | invalid)
    call(base, posiciones, 404, method="POST", body=sample | {"vueloId": 2147483647})
    call(base, posiciones, 409, method="POST", body=sample | {"numeroVuelo": "SIGA101"})
    assert call(base, history_url)[0] == []
    new, _ = call(base, posiciones, 201, method="POST", body=sample)
    old, _ = call(base, posiciones, 201, method="POST", body=sample | {
        "latitud": 0, "longitud": 0, "fechaHora": older_time.isoformat(), "esSimulada": False})
    assert set(new) == position_fields and new["numeroVuelo"] == created["numero"]
    assert datetime.fromisoformat(new["fechaHora"]) == newer_time
    assert new["esSimulada"] is True and old["esSimulada"] is False
    assert call(base, history_url)[0] == [new, old]
    latest, _ = call(base, posiciones)
    assert [row for row in latest if row["vueloId"] == flight_id] == [new]
    call(base, detail_url, 409, method="DELETE")
    assert call(base, history_url)[0] == [new, old]
    print("GPS HTTP 201/400/404/409, orden temporal e historial protegido: OK")

    deletable, _ = call(base, vuelos, 201, method="POST", body=flight | {"numero": flight["numero"] + "-D"})
    deletable_url = f"{vuelos}/{deletable['id']}"
    assert call(base, deletable_url, 204, method="DELETE")[0] is None
    call(base, deletable_url, 404)
    call(base, deletable_url, 404, method="PUT", body=flight)
    call(base, deletable_url, 404, method="DELETE")
    call(base, f"{posiciones}/{deletable['numero']}", 404)
    print("Eliminación HTTP 204 y ausencias HTTP 404: OK")
    print(f"Conservado por diseño: historial ficticio {created['numero']} (vuelo {flight_id}).")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", default="http://127.0.0.1:5001")
    parser.add_argument("--db-unavailable", action="store_true",
                        help="Solo verifica HTTP 503 con una instancia sin acceso SQL.")
    args = parser.parse_args()
    base = args.base.rstrip("/")
    if args.db_unavailable:
        for path in ("/api/health", "/api/vuelos", "/api/posiciones"):
            problem, _ = call(base, path, 503)
            assert problem["status"] == 503 and "detail" not in problem
        print("HTTP 503 sin detalles internos en salud, vuelos y posiciones: OK")
    else:
        smoke(base)


if __name__ == "__main__":
    main()
