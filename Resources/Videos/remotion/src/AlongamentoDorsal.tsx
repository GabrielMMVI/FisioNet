import { interpolate, useCurrentFrame } from "remotion";
import { BonecoFrontal } from "./Boneco";
import { Cenario, CHAO } from "./Cenario";
import { pulso, suave } from "./geometria";

const REPETICOES = 10; // por lado
const FRAMES_REP = 60;
const INICIO = 30;
const PREPARO = 30; // sobe / desce o braço
const BLOCO = PREPARO + REPETICOES * FRAMES_REP + PREPARO;
export const ALONGAMENTO_FRAMES = INICIO + 2 * BLOCO + 30;

const INCLINACAO = 30;

export const AlongamentoDorsal = () => {
  const frame = useCurrentFrame();
  const segundo = frame >= INICIO + BLOCO;
  const inicioBloco = INICIO + (segundo ? BLOCO : 0);
  const inicioReps = inicioBloco + PREPARO;
  const fimReps = inicioReps + REPETICOES * FRAMES_REP;

  const reps = Math.min(REPETICOES, Math.max(0, (frame - inicioReps) / FRAMES_REP));
  const feitas = Math.floor(reps);

  // Boneco de frente: o lado direito dele aparece à esquerda da tela.
  const lado = segundo ? 1 : -1;
  const elevado = suave(
    interpolate(frame, [inicioBloco, inicioReps, fimReps, fimReps + PREPARO], [0, 1, 1, 0], {
      extrapolateLeft: "clamp",
      extrapolateRight: "clamp",
    }),
  );

  return (
    <Cenario
      titulo="Alongamento dorsal"
      subtitulo={segundo ? "Lado esquerdo" : "Lado direito"}
      sombra={{ x: 540, largura: 220, opacidade: 0.5 }}
      contador={{
        valor: feitas,
        total: REPETICOES,
        progresso: reps / REPETICOES,
        mudouEm: feitas === 0 ? -1 : inicioReps + feitas * FRAMES_REP,
      }}
    >
      <BonecoFrontal
        x={540}
        chao={CHAO}
        inclinacao={-lado * INCLINACAO * pulso(reps - feitas)}
        elevado={elevado}
        lado={lado}
      />
    </Cenario>
  );
};
