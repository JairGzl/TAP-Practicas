const assert = require('node:assert/strict');
const { readFileSync } = require('node:fs');
const { resolve } = require('node:path');
const { runInNewContext } = require('node:vm');
const { test } = require('node:test');
const script = readFileSync(resolve(__dirname, '../SIGA.Servidor/wwwroot/torre.js'), 'utf8');
const context = {};
runInNewContext(script, context);
const now = Date.parse('2026-01-01T12:00:30Z');
test('datos ausentes no dibujan un avión en el origen', () => {
  assert.equal(context.frescura({ latitud: null, longitud: null, fechaHora: null }, now), 'sin-posicion');
});
test('posición válida en (0,0) y cambio justo después de 30 segundos', () => {
  const p = { latitud: 0, longitud: 0, fechaHora: '2026-01-01T12:00:00Z' };
  assert.equal(context.frescura(p, now), 'reciente');
  assert.equal(context.frescura(p, now + 1), 'antigua');
});
