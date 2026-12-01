using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using FIsioNet.Controls;

namespace FIsioNet
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        private DetectorDeslize? _deslize;

        public override bool DispatchTouchEvent(MotionEvent? e)
        {
            if (e is null) return base.DispatchTouchEvent(e);

            _deslize ??= new DetectorDeslize(this);

            if (_deslize.Processar(e, Window?.DecorView, out var paraEsquerda)
                && NavegacaoAbas.RotaVizinha(paraEsquerda) is { } rota)
            {
                // Cancela o toque nas views, para o deslize não clicar no botão/card onde começou.
                e.Action = MotionEventActions.Cancel;
                base.DispatchTouchEvent(e);

                _ = NavegacaoAbas.IrParaAsync(rota);
                return true;
            }

            return base.DispatchTouchEvent(e);
        }
    }
}
