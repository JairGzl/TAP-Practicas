"use strict";

const radar = document.querySelector("#radar");
const ctx = radar.getContext("2d");
const conexion = document.querySelector("#conexion");
const tabla = document.querySelector("#tabla");
const filas = document.querySelector("#posiciones");
const cantidad = document.querySelector("#cantidad");
const vacio = document.querySelector("#vacio");
const colores = { reciente: "#80e8ac", antigua: "#ffb65b" };
let posiciones = [];
let conectado = false;

function dibujar() {
  const lado = radar.clientWidth;
  if (!ctx || lado === 0) return;
  const dpr = window.devicePixelRatio || 1;
  radar.width = radar.height = Math.round(lado * dpr);
  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  const centro = lado / 2;
  const radio = lado * 0.40;
  ctx.strokeStyle = "#324b48";
  for (const fraccion of [0.25, 0.5, 0.75, 1]) {
    ctx.beginPath();
    ctx.arc(centro, centro, radio * fraccion, 0, Math.PI * 2);
    ctx.stroke();
  }
  ctx.beginPath();
  ctx.moveTo(centro - radio, centro);
  ctx.lineTo(centro + radio, centro);
  ctx.moveTo(centro, centro - radio);
  ctx.lineTo(centro, centro + radio);
  ctx.stroke();
  ctx.font = "12px Consolas, monospace";
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillStyle = "#adc1bc";
  for (const [letra, x, y] of [["N", .5, .06], ["S", .5, .94], ["O", .06, .5], ["E", .94, .5]]) {
    ctx.fillText(letra, x * lado, y * lado);
  }
  if (posiciones.length === 0) return;

  let minLat = 90, maxLat = -90, minLon = 180, maxLon = -180;
  for (const p of posiciones) {
    minLat = Math.min(minLat, p.latitud);
    maxLat = Math.max(maxLat, p.latitud);
    minLon = Math.min(minLon, p.longitud);
    maxLon = Math.max(maxLon, p.longitud);
  }
  const lat = (minLat + maxLat) / 2;
  const lon = (minLon + maxLon) / 2;
  const ajusteLon = Math.cos(lat * Math.PI / 180);
  let distancia = 0.00001;
  for (const p of posiciones) {
    distancia = Math.max(distancia, Math.hypot((p.longitud - lon) * ajusteLon, p.latitud - lat));
  }
  const escala = radio * 0.82 / distancia;
  for (const p of posiciones) {
    const x = centro + (p.longitud - lon) * ajusteLon * escala;
    const y = centro - (p.latitud - lat) * escala;
    ctx.fillStyle = colores[p.estado];
    ctx.beginPath();
    ctx.arc(x, y, 4, 0, Math.PI * 2);
    ctx.fill();
    ctx.fillText(p.numero, x, y - 13, Math.min(lado * 0.15, 100));
  }
}

function renderizar() {
  const ahora = Date.now();
  const nuevasFilas = document.createDocumentFragment();
  for (const p of posiciones) {
    const fecha = new Date(p.fecha);
    p.estado = ahora - fecha.getTime() > 30_000 ? "antigua" : "reciente";
    const fila = document.createElement("tr");
    const valores = [p.numero, p.latitud.toFixed(5), p.longitud.toFixed(5),
      fecha.toISOString().slice(11, 19), p.estado === "antigua" ? "Antigua" : "Reciente"];
    for (const [i, valor] of valores.entries()) {
      const celda = document.createElement(i === 0 ? "th" : "td");
      if (i === 0) celda.scope = "row";
      if (i === 4) celda.className = p.estado;
      celda.textContent = valor;
      fila.append(celda);
    }
    nuevasFilas.append(fila);
  }
  filas.replaceChildren(nuevasFilas);
  cantidad.textContent = String(posiciones.length);
  tabla.hidden = posiciones.length === 0;
  vacio.hidden = posiciones.length > 0;
  vacio.textContent = conectado ? "Aún no se han recibido posiciones." : "Sin posiciones disponibles.";
  dibujar();
}

async function actualizar() {
  const control = new AbortController();
  const tiempo = setTimeout(() => control.abort(), 5000);
  try {
    const respuesta = await fetch("api/posiciones", { cache: "no-store", signal: control.signal });
    if (!respuesta.ok) throw new Error(`HTTP ${respuesta.status}`);
    posiciones = await respuesta.json();
    conectado = true;
    conexion.dataset.estado = "ok";
    conexion.textContent = "API conectada";
  } catch {
    conectado = false;
    conexion.dataset.estado = "error";
    conexion.textContent = posiciones.length ? "API sin conexión · últimos datos disponibles" : "API sin conexión · reintentando";
  } finally {
    clearTimeout(tiempo);
    renderizar();
    setTimeout(actualizar, 2000);
  }
}

new ResizeObserver(dibujar).observe(radar.parentElement);
actualizar();
