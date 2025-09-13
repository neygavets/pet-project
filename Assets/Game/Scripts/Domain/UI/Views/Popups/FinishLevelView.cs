using Game.Core;
using Game.Domain.Services;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Domain.UI.Views
{
    /// <summary>
    /// Попап с результатами, который показывается при завершения уровня
    /// </summary>
    public class FinishLevelView : MonoBehaviour, IView
    {
        [SerializeField] private Button _exitButton;
        [SerializeField] private TMP_Text _exitText;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _descText;

        [Inject] private readonly IViewService _viewService;

        public void Setup ( string title, string exitText, Action exitAction )
        {
            _titleText.text = title;
            _exitText.text = exitText;
            _descText.text = string.Empty;

            _exitButton.onClick.AddListener (() =>
            {
                exitAction?.Invoke ();
            });
        }

        public FinishLevelView SetResult ( string result )
        {
            _descText.text = result;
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

        private void Start ()
        {
            gameObject.SetActive (false);
        }

        private void OnDestroy ()
        {
            _viewService.Remove (this);
            _exitButton.onClick.RemoveAllListeners ();
        }
    }
}
