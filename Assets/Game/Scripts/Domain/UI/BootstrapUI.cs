using Game.Domain.Services;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Domain.UI
{
    /// <summary>
    /// Контроллер интерфейса стартовой сцены
    /// </summary>
    public class BootstrapUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _titleText;

        [Inject] private readonly ILocalizationService _localizationService;

        private void Start ()
        {
            _titleText.text = _localizationService
                .Get ("Debug Game Name");
        }
    }
}
