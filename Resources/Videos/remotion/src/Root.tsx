import { Composition } from "remotion";
import { Agachamento, AGACHAMENTO_FRAMES } from "./Agachamento";
import { AlongamentoDorsal, ALONGAMENTO_FRAMES } from "./AlongamentoDorsal";
import { Contagem, FRAMES_POR_NUMERO, TOTAL_NUMEROS } from "./Contagem";
import { MORTAL_SEGUNDOS, MortalParaTras } from "./MortalParaTras";

// 1080x1920 (9:16): o feed do app exibe a mídia em tela cheia na vertical.
const FORMATO = { fps: 30, width: 1080, height: 1920 };

export const Root = () => (
  <>
    <Composition
      id="Contagem"
      component={Contagem}
      durationInFrames={FRAMES_POR_NUMERO * TOTAL_NUMEROS}
      {...FORMATO}
    />
    <Composition
      id="Agachamento"
      component={Agachamento}
      durationInFrames={AGACHAMENTO_FRAMES}
      {...FORMATO}
    />
    <Composition
      id="AlongamentoDorsal"
      component={AlongamentoDorsal}
      durationInFrames={ALONGAMENTO_FRAMES}
      {...FORMATO}
    />
    <Composition
      id="MortalParaTras"
      component={MortalParaTras}
      durationInFrames={MORTAL_SEGUNDOS * FORMATO.fps}
      {...FORMATO}
    />
  </>
);
