using Cysharp.Threading.Tasks;
using System;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;


namespace Game.Utility
{
    public class AssetLoadOperation<T> : IDisposable where T : class
    {
        private AsyncOperationHandle<T> _handle;
        private T _result;

        public T Result => _result;

        public AssetLoadOperation<T> Load(Object key)
        {
            Dispose();

            _handle = Addressables.LoadAssetAsync<T>(key);
            _result = _handle.WaitForCompletion();

            return this;
        }

        public async UniTask<AssetLoadOperation<T>> LoadAsync( Object key )
        {
            Dispose();

            _handle = Addressables.LoadAssetAsync<T>(key);
            await _handle.Task;
            _result = _handle.Result;
            return this;
        }

        public void Dispose()
        {
            if (_handle.IsValid())
            {
                Addressables.Release(_handle);
                _result = null;
            }
        }
    }
}
