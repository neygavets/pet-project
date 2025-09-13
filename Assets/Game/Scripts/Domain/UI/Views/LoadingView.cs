using Game.Core;
using Game.Domain.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Domain.UI.Views
{
    /// <summary>
    /// Окно загрузки
    /// </summary>
    public class LoadingView : MonoBehaviour, IView
    {
        [SerializeField] private Image _progressBar;
        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _progressText;
        [SerializeField] private TMP_Text _hintText;

        [Inject] private ILocalizationService _localizationService;

        public void Setup ()
        {
            ResetProgress ();
            gameObject.SetActive (false);
            _background.gameObject.SetActive (false);
        }

        public void Hide ()
        {
            ResetProgress ();
            gameObject.SetActive (false);
            _background.gameObject.SetActive (false);
        }

        public void Show ()
        {
            ResetProgress ();
            gameObject.SetActive (true);
        }

        public void SetProgress ( float progress )
        {
            _progressBar.fillAmount = progress;
            var relativeProgress = (int)(progress * 100f);

            _progressText.text = _localizationService.Get ("Loading... {0}%", relativeProgress);
        }

        public void SetHint ( string hint )
        {
            _hintText.text = hint;
        }

        public LoadingView WithBackground ()
        {
            _background.gameObject.SetActive (true);
            return this;
        }

        private void ResetProgress ()
        {
            _progressBar.fillAmount = 0;
            _progressText.text = string.Empty;
            _hintText.text = string.Empty;
        }
    }
}
