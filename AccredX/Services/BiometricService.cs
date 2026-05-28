using System.Diagnostics;
using AccredX.Domain.Services;

#if IOS
using LocalAuthentication;
#endif

namespace AccredX.Services;

/// <summary>
/// Cross-platform biometric authentication.
/// iOS  → LocalAuthentication (Face ID / Touch ID) — no extra package.
/// Android → android.hardware.biometrics (API 28+) — no extra package.
/// </summary>
public sealed class BiometricService : IBiometricService
{
    // ── Availability ──────────────────────────────────────────────────────

    public Task<bool> IsAvailableAsync()
    {
#if IOS
        try
        {
            var ctx = new LAContext();
            bool ok = ctx.CanEvaluatePolicy(
                LAPolicy.DeviceOwnerAuthenticationWithBiometrics, out _);
            return Task.FromResult(ok);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Biometric/iOS] IsAvailable error: {ex.Message}");
            return Task.FromResult(false);
        }
#elif ANDROID
        try
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(29))
                return Task.FromResult(false);

            // GetSystemService("biometric") is the standard way to obtain BiometricManager
            // in .NET Android (avoids the deprecated BiometricManager.From static method).
            var mgr = Platform.AppContext.GetSystemService("biometric")
                      as Android.Hardware.Biometrics.BiometricManager;

            // CanAuthenticate() returns 0 (BIOMETRIC_SUCCESS) when hardware + enrollment present.
            // .NET 10 Android binding returns BiometricCode enum, not int
            bool ok = mgr?.CanAuthenticate()
                      == Android.Hardware.Biometrics.BiometricCode.Success;
            return Task.FromResult(ok);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Biometric/Android] IsAvailable error: {ex.Message}");
            return Task.FromResult(false);
        }
#else
        return Task.FromResult(false);
#endif
    }

    // ── Authentication ────────────────────────────────────────────────────

    public async Task<bool> AuthenticateAsync(string reason, CancellationToken ct = default)
    {
#if IOS
        try
        {
            var ctx = new LAContext();
            var (success, _) = await ctx.EvaluatePolicyAsync(
                LAPolicy.DeviceOwnerAuthenticationWithBiometrics, reason);
            return success;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Biometric/iOS] Auth error: {ex.Message}");
            return false;
        }
#elif ANDROID
        if (!OperatingSystem.IsAndroidVersionAtLeast(28)) return false;
        return await AuthenticateAndroidAsync(reason, ct);
#else
        return false;
#endif
    }

    // ── Android implementation (API 28+, no extra NuGet) ──────────────────

#if ANDROID
    static Task<bool> AuthenticateAndroidAsync(string subtitle, CancellationToken ct)
    {
        var tcs = new TaskCompletionSource<bool>();

        // Safety timeout — resolves false if an unhandled error dismisses the prompt
        // without calling back (e.g. lockout, hardware failure).
        _ = Task.Delay(TimeSpan.FromSeconds(60), ct)
               .ContinueWith(_ => tcs.TrySetResult(false), TaskScheduler.Default);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                var executor = Android.App.Application.Context.MainExecutor;
                if (executor is null) { tcs.TrySetResult(false); return; }

                var cancel = new Android.OS.CancellationSignal();
                ct.Register(() =>
                {
                    cancel.Cancel();
                    tcs.TrySetResult(false);
                });

                var prompt = new Android.Hardware.Biometrics.BiometricPrompt
                    .Builder(Platform.AppContext)
                    .SetTitle("AccredX")
                    .SetSubtitle(subtitle)
                    // NegativeButton handler covers the Cancel / Use Password tap
                    .SetNegativeButton("Cancel", executor, new NegListener(tcs))
                    .Build();

                prompt.Authenticate(cancel, executor, new AuthCallback(tcs));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Biometric/Android] Prompt error: {ex.Message}");
                tcs.TrySetResult(false);
            }
        });

        return tcs.Task;
    }

    sealed class AuthCallback
        : Android.Hardware.Biometrics.BiometricPrompt.AuthenticationCallback
    {
        readonly TaskCompletionSource<bool> _tcs;
        public AuthCallback(TaskCompletionSource<bool> tcs) => _tcs = tcs;

        public override void OnAuthenticationSucceeded(
            Android.Hardware.Biometrics.BiometricPrompt.AuthenticationResult result)
            => _tcs.TrySetResult(true);

        // OnAuthenticationFailed = one rejected attempt; prompt stays open, nothing to do.
        public override void OnAuthenticationFailed() { }
    }

    sealed class NegListener
        : Java.Lang.Object, Android.Content.IDialogInterfaceOnClickListener
    {
        readonly TaskCompletionSource<bool> _tcs;
        public NegListener(TaskCompletionSource<bool> tcs) => _tcs = tcs;
        public void OnClick(Android.Content.IDialogInterface? d, int w)
            => _tcs.TrySetResult(false);
    }
#endif
}
