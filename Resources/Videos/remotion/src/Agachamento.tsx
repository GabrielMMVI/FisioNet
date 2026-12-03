import { useCurrentFrame } from "remotion";
import { BonecoLateral, esqueletoLateral, misturarPose, type Pose } from "./Boneco";
import { Cenario, CHAO } from "./Cenario";
import { pulso } from "./geometria";

const REPETICOES = 10;
const INICIO = 30;
const FRAMES_REP = 60;
export const AGACHAMENTO_FRAMES = INICIO + REPETICOES * FRAMES_REP + 45;

const EM_PE: Pose = { pe: 90, canela: 3, coxa: -4, torso: 2, braco: 176, antebraco: 168 };
const AGACHADO: Pose = { pe: 90, canela: 33, coxa: -86, torso: 38, braco: 92, antebraco: 88 };

export const Agachamento = () => {
  const frame = useCurrentFrame();
  const reps = Math.min(REPETICOES, Math.max(0, (frame - INICIO) / FRAMES_REP));
  const feitas = Math.floor(reps);
  const e = esqueletoLateral(misturarPose(EM_PE, AGACHADO, pulso(reps - feitas)), {
    x: 600,
    y: CHAO - 23,
  });

  return (
    <Cenario
      titulo="Agachamento"
      subtitulo={`${REPETICOES} repetições`}
      sombra={{ x: 550, largura: 190, opacidade: 0.5 }}
      contador={{
        valor: feitas,
        total: REPETICOES,
        progresso: reps / REPETICOES,
        mudouEm: feitas === 0 ? -1 : INICIO + feitas * FRAMES_REP,
      }}
    >
      <BonecoLateral e={e} />
    </Cenario>
  );
};
