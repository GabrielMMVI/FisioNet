export type Ponto = { x: number; y: number };

const RAD = Math.PI / 180;

// Ângulos em graus: 0 = para cima, 90 = direita (frente), 180 = baixo, 270 = esquerda.
export const vetor = (angulo: number, comprimento: number): Ponto => ({
  x: Math.sin(angulo * RAD) * comprimento,
  y: -Math.cos(angulo * RAD) * comprimento,
});

export const soma = (a: Ponto, b: Ponto): Ponto => ({ x: a.x + b.x, y: a.y + b.y });
export const sub = (a: Ponto, b: Ponto): Ponto => ({ x: a.x - b.x, y: a.y - b.y });

export const misturar = (a: number, b: number, t: number) => a + (b - a) * t;

export const misturarPonto = (a: Ponto, b: Ponto, t: number): Ponto => ({
  x: misturar(a.x, b.x, t),
  y: misturar(a.y, b.y, t),
});

export const girar = (p: Ponto, centro: Ponto, angulo: number): Ponto => {
  const c = Math.cos(angulo * RAD);
  const s = Math.sin(angulo * RAD);
  const d = sub(p, centro);
  return { x: centro.x + d.x * c - d.y * s, y: centro.y + d.x * s + d.y * c };
};

export const suave = (t: number) => {
  const u = Math.min(1, Math.max(0, t));
  return u * u * (3 - 2 * u);
};

// Uma repetição (0..1): vai, segura um instante e volta.
export const pulso = (t: number) => {
  if (t <= 0 || t >= 1) return 0;
  if (t < 0.42) return suave(t / 0.42);
  if (t < 0.54) return 1;
  return 1 - suave((t - 0.54) / 0.42);
};
