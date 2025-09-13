using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using Zenject;

namespace Game.Domain.Services
{
    public class SceneLoader : ISceneLoader, IInitializable, IDisposable
    {
        public float CurrentLoadProgress => _progress;

        private CancellationTokenSource _cts;
        private float _progress;

        public void Initialize ()
        {
            _cts = new CancellationTokenSource ();
            _progress = 0;
        }

        public void Dispose ()
        {
            _cts.Cancel ();
            _cts.Dispose ();
        }        

        public void LoadScene ( object key, Action onLoaded = null, LoadSceneMode loadSceneMode = LoadSceneMode.Single )
        {
            _progress = 0;

            EmulateLongTimeLoad (key, onLoaded, loadSceneMode)
                .AttachExternalCancellation (_cts.Token)
                .Forget ();
        }

        private async UniTask Load ( object nextScene, Action onLoaded, LoadSceneMode loadSceneMode)
        {
            try
            {
                var handle = Addressables.LoadSceneAsync (nextScene, loadSceneMode, true);

                var elapsedTime = 0f;

                while (!handle.IsDone)
                {
                    _progress = Mathf.Clamp01 (elapsedTime * handle.PercentComplete);
                    elapsedTime += Time.unscaledDeltaTime;
                    await UniTask.Yield ();
                }                

                onLoaded?.Invoke ();
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning ("|SceneLoader| LoadScene cancelled");
            }
        }

        private async UniTask EmulateLongTimeLoad ( object nextScene, Action onLoaded, LoadSceneMode loadSceneMode )
        {
            try
            {
                var handle = Addressables.LoadSceneAsync (nextScene, loadSceneMode, false);
                await handle.Task;

                for (int i = 0; i <= 10; i++)
                {
                    _progress = i * 0.1f;
                    await UniTask.Delay (100);
                }

                await handle.Result.ActivateAsync ();
                onLoaded?.Invoke ();
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning ("|SceneLoader| LoadScene cancelled");
            }
        }
    }
}