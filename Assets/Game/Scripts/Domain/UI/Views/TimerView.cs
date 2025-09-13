using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.Domain.UI.Views
{
    /// <summary>
    /// Базоаое представление таймера
    /// </summary>
    public class TimerView : MonoBehaviour, IView
    {
        [SerializeField] private TMP_Text _timeText;

        public void SetTime (string time)
        {
            _timeText.text = time;
        }

        public TimerView ResetTime ()
        {
            _timeText.text = "0";
            return this;
        }

        public void Show ()
        {
            gameObject.SetActive (true);
        }

        public void Hide ()
        {
            gameObject.SetActive (false);
        }
    }
}
