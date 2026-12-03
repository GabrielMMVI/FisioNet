import { useCurrentFrame, useVideoConfig } from "remotion";
import {
  BonecoLateral,
  centroDeMassa,
  esqueletoLateral,
  misturarPose,
  transformarEsqueleto,
  type Pose,
} from "./Boneco";
import { Cenario, CHAO } from "./Cenario";
import { girar, misturar, misturarPonto, soma, suave, sub } from "./geometria";

export const MORTAL_SEGUNDOS = 6;

const SOLO = CHAO - 23;
const SAIDA = { x: 660, y: SOLO };
const CHEGADA = { x: 560, y: SOLO };
const T_SALTO = 2.3;
const T_POUSO = 3.3;
const ALTURA = 420;
const ESCALA = 0.82; // cabe o salto inteiro abaixo do título

const EM_PE: Pose = { pe: 90, canela: 3, coxa: -4, torso: 2, braco: 176, antebraco: 168 };
const IMPULSO: Pose = { pe: 90, canela: 36, coxa: -66, torso: 42, braco: 238, antebraco: 232 };
const DECOLAGEM: Pose = { pe: 140, canela: 4, coxa: -2, torso: -10, braco: 2, antebraco: -4 };
const GRUPADO: Pose = { pe: 125, canela: 35, coxa: -122, torso: 34, braco: 226, antebraco: 129 };
const ABERTURA: Pose = { pe: 100, canela: 8, coxa: -48, torso: 18, braco: 110, antebraco: 95 };
const POUSO: Pose = { pe: 90, canela: 24, coxa: -42, torso: 28, braco: 100, antebraco: 92 };
const AMORTECE: Pose = { pe: 90, canela: 36, coxa: -78, torso: 42, braco: 104, antebraco: 92 };
const COMEMORA: Pose = { pe: 90, canela: 3, coxa: -4, torso: 0, braco: 38, antebraco: 30 };

const acelera = (t: number) => t * t;
const desacelera = (t: number) => 1 - (1 - t) * (1 - t);

// [segundo, pose, curva usada para chegar até ela]
const CHAVES: [number, Pose, (t: number) => number][] = [
  [0, EM_PE, suave],
  [0.9, EM_PE, suave],
  [1.7, IMPULSO, suave],
  [1.95, IMPULSO, suave],
  [T_SALTO, DECOLAGEM, acelera],
  [2.62, GRUPADO, suave],
  [2.95, GRUPADO, suave],
  [3.18, ABERTURA, suave],
  [T_POUSO, POUSO, suave],
  [3.52, AMORTECE, desacelera],
  [4.3, EM_PE, suave],
  [4.9, COMEMORA, suave],
];

const poseEm = (t: number): Pose => {
  for (let i = 1; i < CHAVES.length; i++) {
    const [t1, pose, curva] = CHAVES[i];
    const [t0, anterior] = CHAVES[i - 1];
    if (t <= t1) return misturarPose(anterior, pose, curva((t - t0) / (t1 - t0)));
  }
  return CHAVES[CHAVES.length - 1][1];
};

const quadro = (t: number) => {
  const pose = poseEm(t);
  if (t < T_SALTO) return { e: esqueletoLateral(pose, SAIDA), rotacao: 0, altura: 0 };
  if (t >= T_POUSO) return { e: esqueletoLateral(pose, CHEGADA), rotacao: 0, altura: 0 };

  // No ar: o centro de massa segue uma parábola e o corpo gira em torno dele.
  const u = (t - T_SALTO) / (T_POUSO - T_SALTO);
  const altura = 4 * u * (1 - u);
  const inicio = centroDeMassa(esqueletoLateral(DECOLAGEM, SAIDA));
  const fim = centroDeMassa(esqueletoLateral(POUSO, CHEGADA));
  const alvo = soma(misturarPonto(inicio, fim, u), { x: 0, y: -ALTURA * altura });
  const rotacao = -360 * misturar(u, suave(u), 0.6);

  const local = esqueletoLateral(pose, { x: 0, y: 0 });
  const centro = centroDeMassa(local);
  const e = transformarEsqueleto(local, (p) =>
    soma(sub(girar(p, centro, rotacao), centro), alvo),
  );
  return { e, rotacao, altura };
};

export const MortalParaTras = () => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  const { e, rotacao, altura } = quadro(frame / fps);

  return (
    <Cenario
      titulo="Mortal para trás"
      subtitulo="1 repetição"
      sombra={{
        x: 540 + (centroDeMassa(e).x - 540) * ESCALA,
        largura: (190 - 70 * altura) * ESCALA,
        opacidade: 0.5 - 0.3 * altura,
      }}
    >
      <g transform={`translate(540 ${CHAO}) scale(${ESCALA}) translate(-540 ${-CHAO})`}>
        <BonecoLateral e={e} rotacao={rotacao} />
      </g>
    </Cenario>
  );
};
