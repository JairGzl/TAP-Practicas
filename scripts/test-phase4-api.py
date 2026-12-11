"""Black-box smoke test; run against fresh lab instances (in-memory P11 changes)."""
import argparse
from datetime import datetime, timedelta, timezone
import json
from typing import Any
from urllib.error import HTTPError
from urllib.request import Request, urlopen


def request(base, path, status=200, body=None) -> Any:
    data = json.dumps(body).encode() if body is not None else None
    query = Request(base + path, data=data, headers={"Content-Type": "application/json"} if data else {})
    try:
        result = urlopen(query, timeout=10)
    except HTTPError as exc:
        result = exc
    with result:
        raw = result.read()
        assert result.status == status, (path, status, result.status, raw)
        return json.loads(raw) if raw and "json" in result.headers.get_content_type() else raw


def flights(base):
    rows = request(base, "/api/vuelos")
    assert len(rows) >= 2
    assert [row["id"] for row in rows] == sorted(row["id"] for row in rows)
    assert all(set(row) == {"id", "numero", "origen", "destino", "estado"} for row in rows)
    assert {"LAB101", "LAB202"} <= {row["numero"] for row in rows}
    assert any(row["origen"] == "Ciudad de México" for row in rows)
    return rows


def positions(base):
    path = "/api/posiciones"
    assert request(base, path) == []
    p = {"numero": "SIM-101", "latitud": 10.5, "longitud": -40.5, "fecha": "2020-01-01T00:00:00Z"}
    for invalid in ({"numero": " "}, {"latitud": 91}, {"longitud": -181}, {"latitud": None}, {"fecha": "ayer"}):
        request(base, path, 400, p | invalid)
    assert request(base, path) == []
    request(base, path, 200, p)
    request(base, path, 200, p | {"numero": "SIM-202", "latitud": -12.5, "longitud": 35.0})
    request(base, path, 200, p | {"numero": " sim-101 ", "latitud": 11.75})
    data = request(base, path)
    assert [row["numero"] for row in data] == ["SIM-101", "SIM-202"]
    assert data[0]["latitud"] == 11.75 and data[1]["longitud"] == 35.0
    for row in data:
        received = datetime.fromisoformat(row["fecha"].replace("Z", "+00:00"))
        assert received.utcoffset() == timedelta(0)
        assert abs(datetime.now(timezone.utc) - received) < timedelta(seconds=30)
    print("P11 POST/GET, validación, reemplazo por vuelo y fecha UTC: OK")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--p10", default="http://localhost:5000")
    parser.add_argument("--p11", default="http://localhost:5001")
    parser.add_argument("--stage", choices=("p10", "p11", "tower", "all"), default="all")
    args = parser.parse_args()
    if args.stage == "p10":
        flights(args.p10)
    if args.stage in ("p11", "all"):
        assert flights(args.p10) == flights(args.p11)
        print("Listado SQL de P10 y P11: OK")
        positions(args.p11)
    if args.stage in ("tower", "all"):
        tower = request(args.p11, "/torre.html")
        assert b"<canvas" in tower
        assert request(args.p11, "/torre.js")
        assert request(args.p11, "/torre.css")
        print("Torre y recursos HTTP: OK")


if __name__ == "__main__":
    main()
