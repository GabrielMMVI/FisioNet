using Android.Content;
using Android.Views;
using Android.Widget;
using AView = Android.Views.View;

namespace FIsioNet
{
    /// <summary>
    /// Reconhece deslizes horizontais em qualquer ponto da tela.
    /// No Android, ScrollView e CarouselView consomem o toque antes do SwipeGestureRecognizer da página;
    /// por isso o gesto é observado na Activity, antes de chegar às views.
    /// </summary>
    internal sealed class DetectorDeslize
    {
        private const float DistanciaMinimaDp = 70;
        private const float ProporcaoHorizontal = 2f; // dx deve ser ao menos o dobro de dy
        private const long DuracaoMaximaMs = 600;

        private readonly float _distanciaMinima;
        private float _x0, _y0;
        private bool _valido;

        public DetectorDeslize(Context contexto)
            => _distanciaMinima = DistanciaMinimaDp * contexto.Resources!.DisplayMetrics!.Density;

        /// <summary>Retorna true se o evento concluiu um deslize; paraEsquerda indica o sentido.</summary>
        public bool Processar(MotionEvent e, AView? raiz, out bool paraEsquerda)
        {
            paraEsquerda = false;

            switch (e.ActionMasked)
            {
                case MotionEventActions.Down:
                    _x0 = e.RawX;
                    _y0 = e.RawY;
                    _valido = raiz is not null && !UsaGestoHorizontal(raiz, (int)_x0, (int)_y0);
                    return false;

                case MotionEventActions.PointerDown: // dois dedos: não é deslize
                case MotionEventActions.Cancel:
                    _valido = false;
                    return false;

                case MotionEventActions.Up when _valido:
                    _valido = false;
                    var dx = e.RawX - _x0;
                    var dy = e.RawY - _y0;
                    paraEsquerda = dx < 0;
                    return e.EventTime - e.DownTime <= DuracaoMaximaMs
                        && Math.Abs(dx) >= _distanciaMinima
                        && Math.Abs(dx) >= Math.Abs(dy) * ProporcaoHorizontal;

                default:
                    return false;
            }
        }

        // O ponto tocado pertence a algo que já usa o arrasto horizontal
        // (ex.: chips de categoria, Switch, campo de texto em edição)?
        private static bool UsaGestoHorizontal(AView view, int x, int y)
        {
            if (!Contem(view, x, y)) return false;

            if (view.CanScrollHorizontally(1) || view.CanScrollHorizontally(-1)
                || view is SeekBar or Android.Widget.Switch or AndroidX.AppCompat.Widget.SwitchCompat
                || view is EditText { IsFocused: true })
                return true;

            if (view is ViewGroup grupo)
            {
                for (var i = 0; i < grupo.ChildCount; i++)
                {
                    if (grupo.GetChildAt(i) is { } filha && UsaGestoHorizontal(filha, x, y))
                        return true;
                }
            }

            return false;
        }

        private static bool Contem(AView view, int x, int y)
        {
            if (!view.IsShown) return false; // inclui as abas ocultas
            var pos = new int[2];
            view.GetLocationOnScreen(pos);
            return x >= pos[0] && x < pos[0] + view.Width && y >= pos[1] && y < pos[1] + view.Height;
        }
    }
}
