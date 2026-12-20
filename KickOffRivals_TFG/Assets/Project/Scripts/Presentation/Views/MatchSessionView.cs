
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Presentation.Views
{
    public sealed class MatchSessionView : MonoBehaviour
    {
        [Header("Reloj y aviso")]
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text finalRushText;

        [Header("Pausa")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;

        private MatchSessionViewModel _vm;

        public void Bind(MatchSessionViewModel viewModel)
        {
            Unbind();

            if (viewModel == null || clockText == null || pauseButton == null || pausePanel == null || resumeButton == null)
            {
                Debug.LogError("Revisa las referencias de MatchSessionView.");
                return;
            }

            _vm = viewModel;
            _vm.Changed += Refresh;

            pauseButton.onClick.AddListener(OnPause);
            resumeButton.onClick.AddListener(OnResume);

            pausePanel.transform.SetAsLastSibling();

            Refresh();
        }

        private void Refresh()
        {
            if (_vm == null)
            {
                return;
            }

            clockText.text = _vm.ClockText;

            if (finalRushText != null)
            {
                finalRushText.text = _vm.RushLabel;
            }

            pauseButton.interactable = _vm.CanPause;

            pausePanel.SetActive(_vm.IsPaused);
        }

        private void OnPause()
        {
            _vm?.Pause();
        }

        private void OnResume()
        {
            _vm?.Resume();
        }

        public void Unbind()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveListener(OnPause);
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveListener(OnResume);
            }

            if (_vm != null)
            {
                _vm.Changed -= Refresh;
                _vm = null;
            }

            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }

        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
