import { existsSync } from "node:fs";
import { Config } from "@remotion/cli/config";

Config.setOverwriteOutput(true);
// BT.709 gera yuv420p, o formato mais compatível com players móveis.
Config.setColorSpace("bt709");

// Usa o Chrome instalado, se houver; senão o Remotion baixa o próprio navegador.
const chrome = "C:/Program Files/Google/Chrome/Application/chrome.exe";
if (existsSync(chrome)) {
  Config.setBrowserExecutable(chrome);
  Config.setChromeMode("chrome-for-testing");
}
