"use strict";

function frescura(p, ahora = Date.now()) {
  const instante = Date.parse(p.fechaHora);
  if (!Number.isFinite(p.latitud) || !Number.isFinite(p.longitud) || !Number.isFinite(instante)) return "sin-posicion";
  return ahora - instante > 30_000 ? "antigua" : "reciente";
}

if (typeof document !== "undefined") iniciarTorre();

function iniciarTorre() {
  const porId = id => document.getElementById(id);
  const radar = porId("radar"), ctx = radar.getContext("2d");
  const conexion = porId("conexion"), selector = porId("vuelo"), detalle = porId("detalle");
  const historial = porId("historial");
  const colores = { reciente: "#80e8ac", antigua: "#ffb65b" };
  const estados = { reciente: "Reciente", antigua: "Inactiva", "sin-posicion": "Sin posición" };
  const fecha = new Intl.DateTimeFormat("es-MX", { dateStyle: "short", timeStyle: "medium", timeZone: "UTC" });
  const fechaUtc = valor => `${fecha.format(new Date(valor))} UTC`;
  let posiciones = [], conectado = false, peticionDetalle;

  // Proyección esquemática y anillos del radar de P11; no es un mapa de navegación.
  function dibujar() {
    const lado = radar.clientWidth;
    if (!ctx || !lado) return;
    const dpr = window.devicePixelRatio || 1;
    radar.width = radar.height = Math.round(lado * dpr);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    const centro = lado / 2, radio = lado * 0.4;
    ctx.strokeStyle = "#304f70";
    for (const fraccion of [0.25, 0.5, 0.75, 1]) {
      ctx.beginPath();
      ctx.arc(centro, centro, radio * fraccion, 0, Math.PI * 2);
      ctx.stroke();
    }
    ctx.beginPath();
    ctx.moveTo(centro - radio, centro); ctx.lineTo(centro + radio, centro);
    ctx.moveTo(centro, centro - radio); ctx.lineTo(centro, centro + radio);
    ctx.stroke();
    ctx.font = "12px Consolas, monospace";
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.fillStyle = "#b4c8e0";
    for (const [letra, x, y] of [["N", .5, .06], ["S", .5, .94], ["O", .06, .5], ["E", .94, .5]]) {
      ctx.fillText(letra, x * lado, y * lado);
    }
    const visibles = posiciones.filter(p => p.estado !== "sin-posicion");
    if (!visibles.length) return;
    let minLat = 90, maxLat = -90, minLon = 180, maxLon = -180;
    for (const p of visibles) {
      minLat = Math.min(minLat, p.latitud); maxLat = Math.max(maxLat, p.latitud);
      minLon = Math.min(minLon, p.longitud); maxLon = Math.max(maxLon, p.longitud);
    }
    const lat = (minLat + maxLat) / 2, lon = (minLon + maxLon) / 2;
    const ajusteLon = Math.cos(lat * Math.PI / 180);
    let distancia = 0.012;
    for (const p of visibles) {
      distancia = Math.max(distancia, Math.hypot((p.longitud - lon) * ajusteLon, p.latitud - lat));
    }
    const escala = radio * 0.78 / distancia;
    for (const p of visibles) {
      const x = centro + (p.longitud - lon) * ajusteLon * escala;
      const y = centro - (p.latitud - lat) * escala;
      ctx.fillStyle = colores[p.estado];
      ctx.beginPath();
      ctx.moveTo(x, y - 7); ctx.lineTo(x - 6, y + 5); ctx.lineTo(x, y + 2); ctx.lineTo(x + 6, y + 5);
      ctx.closePath(); ctx.fill();
      ctx.fillText(`${p.numeroVuelo}${p.esSimulada ? " · SIM" : ""}`, x, y - 17, Math.min(lado * .28, 130));
    }
  }

  function renderizar() {
    const ahora = Date.now(), filas = document.createDocumentFragment();
    let monitoreados = 0;
    for (const p of posiciones) {
      p.estado = frescura(p, ahora);
      const disponible = p.estado !== "sin-posicion";
      if (disponible) monitoreados++;
      const fila = document.createElement("tr");
      const datos = [p.numeroVuelo, disponible ? p.latitud.toFixed(5) : "—", disponible ? p.longitud.toFixed(5) : "—",
        disponible ? fechaUtc(p.fechaHora) : "—", disponible ? (p.esSimulada ? "Simulada" : "GPS") : "—", estados[p.estado]];
      for (const [i, valor] of datos.entries()) {
        const celda = document.createElement(i === 0 ? "th" : "td");
        if (i === 0) celda.scope = "row";
        if (i === 5) celda.className = p.estado;
        celda.textContent = valor;
        fila.append(celda);
      }
      filas.append(fila);
    }
    porId("posiciones").replaceChildren(filas);
    porId("cantidad").textContent = monitoreados;
    porId("tabla").hidden = posiciones.length === 0;
    porId("vacio").hidden = posiciones.length > 0;
    porId("vacio").textContent = conectado ? "No hay vuelos registrados." : "Sin datos del servidor.";
    dibujar();
  }

  async function leer(url, signal) {
    const respuesta = await fetch(url, { cache: "no-store", signal });
    if (!respuesta.ok) throw new Error(`HTTP ${respuesta.status}`);
    const datos = await respuesta.json();
    return datos;
  }

  function actualizarSelector() {
    const actual = selector.value;
    const opciones = [["", "Selecciona un vuelo"], ...posiciones.map(p => [String(p.vueloId), p.numeroVuelo])];
    if (selector.options.length !== opciones.length || opciones.some(([id, n], i) => selector.options[i].value !== id || selector.options[i].text !== n)) {
      selector.replaceChildren(...opciones.map(([id, n]) => new Option(n, id)));
      if (opciones.some(([id]) => id === actual)) selector.value = actual;
    }
    selector.disabled = posiciones.length === 0;
  }

  async function actualizarDetalle(cambio = false) {
    if (cambio) { peticionDetalle?.abort(); peticionDetalle = null; }
    if (peticionDetalle) return;
    const vuelo = posiciones.find(p => String(p.vueloId) === selector.value);
    if (!vuelo) { detalle.textContent = "Selecciona un vuelo para consultar su historial."; historial.replaceChildren(); return; }
    if (cambio) { detalle.textContent = "Consultando…"; historial.replaceChildren(); }
    const control = new AbortController();
    peticionDetalle = control;
    const tiempo = setTimeout(() => control.abort(), 4500);
    const vigente = () => control === peticionDetalle && String(vuelo.vueloId) === selector.value;
    try {
      const [datos, puntos] = await Promise.all([
        leer(`api/vuelos/${vuelo.vueloId}`, control.signal),
        leer(`api/posiciones/${encodeURIComponent(vuelo.numeroVuelo)}`, control.signal)
      ]);
      if (!vigente()) return;
      detalle.textContent = `${datos.numero} · ${datos.aerolinea} · ${datos.origen} → ${datos.destino} · ${datos.estado} · ${datos.pasajeros} pasajeros · Piloto: ${datos.piloto}`;
      const items = puntos.slice(0, 10).map(p => {
        const li = document.createElement("li");
        li.textContent = `${fechaUtc(p.fechaHora)} · ${p.latitud.toFixed(5)}, ${p.longitud.toFixed(5)} · ${p.esSimulada ? "Simulada" : "GPS"}`;
        return li;
      });
      historial.replaceChildren(...items);
      if (!items.length) detalle.textContent += " · Sin historial";
    } catch {
      control.abort();
      if (!vigente()) return;
      detalle.textContent = "No se pudo consultar el vuelo o su historial. Reintentando…";
      historial.replaceChildren();
    } finally {
      clearTimeout(tiempo);
      if (control === peticionDetalle) peticionDetalle = null;
    }
  }

  async function actualizar() {
    const control = new AbortController();
    const tiempo = setTimeout(() => control.abort(), 5000);
    try {
      const datos = await leer("api/posiciones", control.signal);
      if (!Array.isArray(datos)) throw new Error("Respuesta inesperada");
      posiciones = datos;
      conectado = true;
      conexion.dataset.estado = "ok";
      conexion.textContent = "API conectada";
      porId("ultima").textContent = fechaUtc(Date.now());
      actualizarSelector();
      void actualizarDetalle();
    } catch {
      conectado = false;
      conexion.dataset.estado = "error";
      conexion.textContent = posiciones.length ? "API sin conexión · últimos datos disponibles" : "API sin conexión · reintentando";
    } finally {
      clearTimeout(tiempo);
      setTimeout(actualizar, 2000);
      renderizar();
    }
  }

  selector.addEventListener("change", () => void actualizarDetalle(true));
  new ResizeObserver(dibujar).observe(radar.parentElement);
  void actualizar();
}
