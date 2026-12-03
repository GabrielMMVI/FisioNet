import type { ReactNode } from "react";
import { AbsoluteFill, spring, useCurrentFrame, useVideoConfig } from "remotion";

export const CHAO = 1360;

const FONTE = "'Segoe UI', 'Open Sans', Arial, sans-serif";
const RAIO = 92;
const CIRC = 2 * Math.PI * RAIO;

type Contador = { valor: number; total: number; progresso: number; mudouEm: number };

const Anel = ({ valor, total, progresso, mudouEm }: Contador) => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  const pop =
    mudouEm < 0 ? 1 : spring({ frame: frame - mudouEm, fps, config: { damping: 11 } });
  return (
    <div style={{ position: "absolute", right: 64, top: 110, width: 220, height: 220 }}>
      <svg width={220} height={220} style={{ position: "absolute", transform: "rotate(-90deg)" }}>
        <circle cx={110} cy={110} r={RAIO} fill="none" stroke="rgba(255,255,255,0.18)" strokeWidth={14} />
        {progresso > 0 ? (
          <circle
            cx={110}
            cy={110}
            r={RAIO}
            fill="none"
            stroke="#6FCF97"
            strokeWidth={14}
            strokeLinecap="round"
            strokeDasharray={CIRC}
            strokeDashoffset={CIRC * (1 - progresso)}
          />
        ) : null}
      </svg>
      <AbsoluteFill style={{ alignItems: "center", justifyContent: "center", color: "white" }}>
        <div style={{ fontSize: 84, fontWeight: 700, lineHeight: 1, transform: `scale(${0.6 + 0.4 * pop})` }}>
          {valor}
        </div>
        <div style={{ fontSize: 30, color: "#E3F3EA" }}>de {total}</div>
      </AbsoluteFill>
    </div>
  );
};

export const Cenario = ({
  titulo,
  subtitulo,
  contador,
  sombra,
  children,
}: {
  titulo: string;
  subtitulo: string;
  contador?: Contador;
  sombra: { x: number; largura: number; opacidade: number };
  children: ReactNode;
}) => (
  <AbsoluteFill
    style={{
      background: "radial-gradient(circle at 50% 48%, #2E8B57 0%, #15493C 65%)",
      fontFamily: FONTE,
    }}
  >
    <svg width={1080} height={1920} style={{ position: "absolute" }}>
      <ellipse cx={540} cy={CHAO + 14} rx={470} ry={62} fill="rgba(255,255,255,0.10)" />
      <ellipse
        cx={sombra.x}
        cy={CHAO + 12}
        rx={sombra.largura}
        ry={sombra.largura * 0.12}
        fill="#0B2A22"
        opacity={sombra.opacidade}
      />
      {children}
    </svg>
    <div style={{ position: "absolute", left: 64, top: 120, width: 680 }}>
      <div style={{ fontSize: 34, fontWeight: 600, color: "#6FCF97" }}>FlexPhysio</div>
      <div style={{ fontSize: 70, fontWeight: 700, color: "white", lineHeight: 1.1 }}>{titulo}</div>
      <div style={{ fontSize: 42, color: "#E3F3EA", marginTop: 8 }}>{subtitulo}</div>
    </div>
    {contador ? <Anel {...contador} /> : null}
  </AbsoluteFill>
);
