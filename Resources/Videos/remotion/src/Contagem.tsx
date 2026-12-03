import {
  AbsoluteFill,
  Easing,
  interpolate,
  Sequence,
  spring,
  useCurrentFrame,
  useVideoConfig,
} from "remotion";

export const TOTAL_NUMEROS = 10;
export const FRAMES_POR_NUMERO = 30; // 1 segundo a 30 fps

// Cores do app (splash e Resources/Styles/Colors.xaml)
const FUNDO = "#15493C";
const PRIMARY = "#2E8B57";
const PRIMARY_DARK = "#6FCF97";
const PRIMARY_LIGHT = "#E3F3EA";

const FONTE = "'Segoe UI', 'Open Sans', Arial, sans-serif";
const TAMANHO = 760;
const RAIO = 340;
const CIRCUNFERENCIA = 2 * Math.PI * RAIO;

const limitar = {
  extrapolateLeft: "clamp",
  extrapolateRight: "clamp",
} as const;

const Numero = ({ valor }: { valor: number }) => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();

  const entrada = spring({ frame, fps, config: { damping: 12, stiffness: 180 } });
  // O último número permanece na tela até o fim.
  const saida =
    valor === TOTAL_NUMEROS
      ? 0
      : interpolate(frame, [FRAMES_POR_NUMERO - 6, FRAMES_POR_NUMERO], [0, 1], limitar);

  // Onda que se expande a cada número
  const onda = interpolate(frame, [0, 24], [0, 1], {
    ...limitar,
    easing: Easing.out(Easing.cubic),
  });

  return (
    <AbsoluteFill style={{ alignItems: "center", justifyContent: "center" }}>
      <div
        style={{
          position: "absolute",
          width: TAMANHO,
          height: TAMANHO,
          borderRadius: "50%",
          border: `6px solid ${PRIMARY_DARK}`,
          transform: `scale(${0.9 + onda * 0.5})`,
          opacity: (1 - onda) * 0.6,
        }}
      />
      <div
        style={{
          fontFamily: FONTE,
          fontSize: 400,
          fontWeight: 700,
          lineHeight: 1,
          color: "white",
          transform: `translateY(${-saida * 60}px) scale(${0.4 + entrada * 0.6})`,
          opacity: Math.min(1, frame / 4) * (1 - saida),
        }}
      >
        {valor}
      </div>
    </AbsoluteFill>
  );
};

export const Contagem = () => {
  const frame = useCurrentFrame();
  const { durationInFrames } = useVideoConfig();
  const progresso = frame / (durationInFrames - 1);
  const atual = Math.floor(frame / FRAMES_POR_NUMERO) + 1;

  return (
    <AbsoluteFill
      style={{
        background: `radial-gradient(circle at 50% 45%, ${PRIMARY} 0%, ${FUNDO} 65%)`,
      }}
    >
      <AbsoluteFill style={{ alignItems: "center", justifyContent: "center" }}>
        <svg width={TAMANHO} height={TAMANHO} style={{ transform: "rotate(-90deg)" }}>
          <circle
            cx={TAMANHO / 2}
            cy={TAMANHO / 2}
            r={RAIO}
            fill="none"
            stroke="rgba(255,255,255,0.15)"
            strokeWidth={24}
          />
          <circle
            cx={TAMANHO / 2}
            cy={TAMANHO / 2}
            r={RAIO}
            fill="none"
            stroke={PRIMARY_DARK}
            strokeWidth={24}
            strokeLinecap="round"
            strokeDasharray={CIRCUNFERENCIA}
            strokeDashoffset={CIRCUNFERENCIA * (1 - progresso)}
          />
        </svg>
      </AbsoluteFill>

      {Array.from({ length: TOTAL_NUMEROS }, (_, i) => (
        <Sequence
          key={i}
          from={i * FRAMES_POR_NUMERO}
          durationInFrames={FRAMES_POR_NUMERO}
        >
          <Numero valor={i + 1} />
        </Sequence>
      ))}

      <div
        style={{
          position: "absolute",
          top: 260,
          width: "100%",
          textAlign: "center",
          fontFamily: FONTE,
          fontSize: 72,
          fontWeight: 600,
          color: PRIMARY_LIGHT,
        }}
      >
        FlexPhysio
      </div>

      <div
        style={{
          position: "absolute",
          top: 1420,
          width: "100%",
          display: "flex",
          justifyContent: "center",
          gap: 20,
        }}
      >
        {Array.from({ length: TOTAL_NUMEROS }, (_, i) => (
          <div
            key={i}
            style={{
              width: 28,
              height: 28,
              borderRadius: 14,
              backgroundColor: i < atual ? PRIMARY_DARK : "rgba(255,255,255,0.2)",
            }}
          />
        ))}
      </div>
    </AbsoluteFill>
  );
};
