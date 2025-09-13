using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Extensions
{
    public static class GameObjectExtensions
    {
        public static void SetActive(this IList<GameObject> objects, bool active)
        {
            if (objects.IsNullOrEmpty())
            {
                return;
            }

            for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i])
                {
                    objects[i].SetActive(active);
                }
            }
        }

        public static bool IsNull<T>(this T obj) where T : class
        {
            if (obj is UnityEngine.Object unityObject)
                return unityObject == null;

            return obj == null;
        }

        public static T Get<T>(this T obj) where T : class
        {
            if (IsNull(obj))
                return null;

            return obj;
        }

        /// <summary>
        /// Вызывает action, если unity-объект "живой" и не null
        /// </summary>
        public static void CallOnAlive<T>(this T obj, Action<T> action) where T : class
        {
            if (IsNull(obj))
                return;

            action?.Invoke(obj);
        }

        public static T TryGetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            if (gameObject.TryGetComponent(out T component))
            {
                return component;
            }

            return gameObject.AddComponent<T>();
        }
    }
}
