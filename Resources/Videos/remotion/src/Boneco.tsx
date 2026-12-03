import type { Ponto } from "./geometria";
import { girar, misturar, misturarPonto, soma, sub, vetor } from "./geometria";

const M = {
  torso: 270,
  braco: 145,
  antebraco: 135,
  coxa: 205,
  canela: 200,
  pe: 78,
  cabeca: 74,
};

const PELE = "#FFF4E6";
const PELE_LONGE = "#C9D6C5";
const CAMISA = "#6FCF97";
const CAMISA_LONGE = "#4FA877";
const SHORT = "#0E332A";
const SHORT_LONGE = "#0A261F";
const ROSTO = "#0E332A";

const Membro = ({ pontos, cor, espessura }: { pontos: Ponto[]; cor: string; espessura: number }) => (
  <polyline
    points={pontos.map((p) => `${p.x},${p.y}`).join(" ")}
    fill="none"
    stroke={cor}
    strokeWidth={espessura}
    strokeLinecap="round"
    strokeLinejoin="round"
  />
);

type PernaProps = { quadril: Ponto; joelho: Ponto; tornozelo: Ponto; ponta: Ponto; longe?: boolean };

const Perna = ({ quadril, joelho, tornozelo, ponta, longe }: PernaProps) => (
  <g>
    <Membro pontos={[quadril, joelho, tornozelo]} cor={longe ? PELE_LONGE : PELE} espessura={62} />
    <Membro
      pontos={[quadril, misturarPonto(quadril, joelho, 0.6)]}
      cor={longe ? SHORT_LONGE : SHORT}
      espessura={78}
    />
    <Membro pontos={[tornozelo, ponta]} cor={longe ? "#B9C7BD" : "#FFFFFF"} espessura={46} />
  </g>
);

type BracoProps = { ombro: Ponto; cotovelo: Ponto; mao: Ponto; longe?: boolean };

const Braco = ({ ombro, cotovelo, mao, longe }: BracoProps) => (
  <g>
    <Membro pontos={[ombro, cotovelo, mao]} cor={longe ? PELE_LONGE : PELE} espessura={48} />
    <Membro
      pontos={[ombro, misturarPonto(ombro, cotovelo, 0.5)]}
      cor={longe ? CAMISA_LONGE : CAMISA}
      espessura={60}
    />
    <circle cx={mao.x} cy={mao.y} r={30} fill={longe ? PELE_LONGE : PELE} />
  </g>
);

// ---------------------------------------------------------------- Vista lateral

// Ângulo absoluto de cada segmento, com o boneco virado para a direita.
export type Pose = {
  pe: number; // tornozelo -> ponta (90 = apoiado)
  canela: number; // tornozelo -> joelho
  coxa: number; // joelho -> quadril
  torso: number; // quadril -> ombro
  braco: number; // ombro -> cotovelo
  antebraco: number; // cotovelo -> mão
};

export const misturarPose = (a: Pose, b: Pose, t: number): Pose => ({
  pe: misturar(a.pe, b.pe, t),
  canela: misturar(a.canela, b.canela, t),
  coxa: misturar(a.coxa, b.coxa, t),
  torso: misturar(a.torso, b.torso, t),
  braco: misturar(a.braco, b.braco, t),
  antebraco: misturar(a.antebraco, b.antebraco, t),
});

// Monta o esqueleto a partir da ponta do pé, que fica presa no chão.
export const esqueletoLateral = (pose: Pose, ponta: Ponto) => {
  const tornozelo = sub(ponta, vetor(pose.pe, M.pe));
  const joelho = soma(tornozelo, vetor(pose.canela, M.canela));
  const quadril = soma(joelho, vetor(pose.coxa, M.coxa));
  const ombro = soma(quadril, vetor(pose.torso, M.torso));
  const cotovelo = soma(ombro, vetor(pose.braco, M.braco));
  const mao = soma(cotovelo, vetor(pose.antebraco, M.antebraco));
  // A cabeça acompanha só parte da inclinação do tronco
  const cabeca = soma(ombro, vetor(pose.torso * 0.6, M.cabeca + 38));
  return { ponta, tornozelo, joelho, quadril, ombro, cotovelo, mao, cabeca };
};

export type Esqueleto = ReturnType<typeof esqueletoLateral>;

// Centro de massa aproximado (proporções do corpo humano).
export const centroDeMassa = (e: Esqueleto): Ponto => {
  const partes: [Ponto, number][] = [
    [misturarPonto(e.quadril, e.ombro, 0.5), 0.5],
    [e.cabeca, 0.08],
    [misturarPonto(e.quadril, e.joelho, 0.45), 0.2],
    [misturarPonto(e.joelho, e.tornozelo, 0.45), 0.12],
    [misturarPonto(e.ombro, e.mao, 0.45), 0.1],
  ];
  return partes.reduce<Ponto>(
    (acc, [p, peso]) => ({ x: acc.x + p.x * peso, y: acc.y + p.y * peso }),
    { x: 0, y: 0 },
  );
};

export const transformarEsqueleto = (e: Esqueleto, f: (p: Ponto) => Ponto): Esqueleto =>
  Object.fromEntries(Object.entries(e).map(([k, p]) => [k, f(p)])) as Esqueleto;

export const BonecoLateral = ({ e, rotacao = 0 }: { e: Esqueleto; rotacao?: number }) => {
  // Membros do lado oposto, levemente deslocados para dar profundidade
  const desvio = girar({ x: 26, y: -10 }, { x: 0, y: 0 }, rotacao);
  const longe = transformarEsqueleto(e, (p) => soma(p, desvio));
  const direcao = Math.atan2(e.cabeca.x - e.ombro.x, e.ombro.y - e.cabeca.y) * (180 / Math.PI);
  return (
    <g>
      <Braco {...longe} longe />
      <Perna {...longe} longe />
      <Membro pontos={[e.ombro, e.cabeca]} cor={PELE} espessura={46} />
      <Perna {...e} />
      <Membro
        pontos={[misturarPonto(e.quadril, e.ombro, 0.14), misturarPonto(e.quadril, e.ombro, 0.88)]}
        cor={CAMISA}
        espessura={116}
      />
      <Membro pontos={[e.quadril, misturarPonto(e.quadril, e.ombro, 0.05)]} cor={SHORT} espessura={104} />
      <g transform={`translate(${e.cabeca.x} ${e.cabeca.y}) rotate(${direcao})`}>
        <circle r={M.cabeca} fill={PELE} />
        <circle cx={M.cabeca + 2} cy={10} r={13} fill={PELE} />
        <circle cx={40} cy={-10} r={9} fill={ROSTO} />
        <path d="M 34 32 Q 48 38 58 26" fill="none" stroke={ROSTO} strokeWidth={7} strokeLinecap="round" />
      </g>
      <Braco {...e} />
    </g>
  );
};

// ---------------------------------------------------------------- Vista frontal

// Cotovelo para a mão alcançar o alvo; `dobra` define para que lado ele aponta.
const cotoveloPara = (ombro: Ponto, alvo: Ponto, dobra: number) => {
  const d = sub(alvo, ombro);
  const a = M.braco;
  const b = M.antebraco;
  const dist = Math.min(Math.hypot(d.x, d.y), a + b - 1);
  const base = Math.atan2(d.x, -d.y) * (180 / Math.PI);
  const abertura = Math.acos((a * a + dist * dist - b * b) / (2 * a * dist)) * (180 / Math.PI);
  return soma(ombro, vetor(base + dobra * abertura, a));
};

type Lado = -1 | 1;

// inclinacao: graus, positivo = direita da tela.
// elevado: 0..1 (braço ao lado do corpo -> acima da cabeça).
// lado: braço elevado, -1 = esquerda da tela, 1 = direita.
export const BonecoFrontal = ({ x, chao, inclinacao, elevado, lado }: {
  x: number;
  chao: number;
  inclinacao: number;
  elevado: number;
  lado: Lado;
}) => {
  const quadril: Ponto = { x: x - inclinacao * 1.1, y: chao - 23 - 398 };
  // A coluna curva: a lombar inclina menos que o tórax
  const cintura = soma(quadril, vetor(inclinacao * 0.45, M.torso * 0.5));
  const pescoco = soma(cintura, vetor(inclinacao, M.torso * 0.5));
  const cabeca = soma(pescoco, vetor(inclinacao * 1.05, M.cabeca + 38));

  const perna = (s: Lado): PernaProps => {
    const q = { x: quadril.x + s * 44, y: quadril.y };
    const tornozelo = { x: x + s * 105, y: chao - 23 };
    return {
      quadril: q,
      joelho: misturarPonto(q, tornozelo, 0.5),
      tornozelo,
      ponta: { x: tornozelo.x + s * 30, y: tornozelo.y },
    };
  };

  const ombroDe = (s: Lado) =>
    soma(soma(pescoco, vetor(inclinacao + 90, s * 92)), vetor(inclinacao + 180, 18));

  // Braço que alonga: abre pela lateral e passa por cima da cabeça
  const arco = Math.abs(inclinacao) / 30;
  const ombroAtivo = ombroDe(lado);
  const cotoveloAtivo = soma(
    ombroAtivo,
    vetor(inclinacao + lado * misturar(168, 8 - 2 * arco, elevado), M.braco),
  );
  const maoAtiva = soma(
    cotoveloAtivo,
    vetor(inclinacao + lado * misturar(174, -8 - 18 * arco, elevado), M.antebraco),
  );

  // Braço de apoio: mão na cintura
  const oposto = -lado as Lado;
  const ombroApoio = ombroDe(oposto);
  const maoSolta = soma(
    ombroApoio,
    soma(vetor(oposto * 168, M.braco), vetor(oposto * 174, M.antebraco)),
  );
  const maoNaCintura = soma(quadril, { x: oposto * 92, y: -58 });
  const maoApoio = misturarPonto(maoSolta, maoNaCintura, elevado);

  const q1 = soma(quadril, { x: -52, y: -10 });
  const q2 = soma(quadril, { x: 52, y: -10 });
  const c1 = soma(cintura, vetor(inclinacao * 0.7 + 90, -58));
  const c2 = soma(cintura, vetor(inclinacao * 0.7 + 90, 58));
  const o1 = soma(ombroDe(-1), vetor(inclinacao + 90, 22));
  const o2 = soma(ombroDe(1), vetor(inclinacao + 90, -22));

  return (
    <g>
      <Perna {...perna(-1)} />
      <Perna {...perna(1)} />
      <Membro pontos={[pescoco, cabeca]} cor={PELE} espessura={50} />
      <path
        d={`M ${q1.x} ${q1.y} Q ${c1.x} ${c1.y} ${o1.x} ${o1.y} L ${o2.x} ${o2.y} Q ${c2.x} ${c2.y} ${q2.x} ${q2.y} Z`}
        fill={CAMISA}
        stroke={CAMISA}
        strokeWidth={48}
        strokeLinejoin="round"
      />
      <Membro
        pontos={[soma(quadril, { x: -44, y: 0 }), soma(quadril, { x: 44, y: 0 })]}
        cor={SHORT}
        espessura={78}
      />
      <Braco
        ombro={ombroApoio}
        cotovelo={cotoveloPara(ombroApoio, maoApoio, -oposto)}
        mao={maoApoio}
      />
      <g transform={`translate(${cabeca.x} ${cabeca.y}) rotate(${inclinacao})`}>
        <circle r={M.cabeca} fill={PELE} />
        <circle cx={-25} cy={-6} r={9} fill={ROSTO} />
        <circle cx={25} cy={-6} r={9} fill={ROSTO} />
        <path d="M -20 28 Q 0 46 20 28" fill="none" stroke={ROSTO} strokeWidth={7} strokeLinecap="round" />
      </g>
      <Braco ombro={ombroAtivo} cotovelo={cotoveloAtivo} mao={maoAtiva} />
    </g>
  );
};
