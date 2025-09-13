using Game.Core;
using Game.Utility;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Game.Domain.Services
{
    public class ViewService : IViewService
    {
        private readonly Dictionary<string, IView> _views = new ();
        private readonly DiContainer _container;

        public ViewService (DiContainer container )
        {
            _container = container;
        }

        public bool TryAdd ( IView view )
        {
            var key = view.GetType ().Name;
            return _views.TryAdd (key, view);
        }

        public void Remove ( IView view )
        {
            var key = view.GetType ().Name;
            if (_views.ContainsKey (key))
            {
                _views.Remove (key);
            }
        }

        public T GetOrCreate<T> ( Transform root ) where T : Component, IView
        {
            var key = typeof (T).Name;

            var view = Get<T> ();
            if (view != null)
            {
                return view;
            }

            using var loadOp = new AssetLoadOperation<GameObject> ()
                .Load (key);

            var prefab = loadOp.Result;
            view = _container
                .InstantiatePrefabForComponent<T> (prefab);

            TryAdd (view);

            if (root)
            {
                view
                    .GetComponent<RectTransform>()
                    .SetParent (root, false);
            }               

            return view;
        }

        public T Get<T> () where T : Component, IView
        {
            var key = typeof (T).Name;

            if (!_views.TryGetValue (key, out var view))
            {
                return null;
            }

            if (view != null)
            {
                return (T)view;
            }

            return null;
        }
    }
}