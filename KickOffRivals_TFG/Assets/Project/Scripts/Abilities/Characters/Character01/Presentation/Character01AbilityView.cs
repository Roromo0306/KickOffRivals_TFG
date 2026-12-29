using TMPro;
using UnityEngine;
using UnityEngine.UI;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Presentation.Views
{
    public sealed class Character01AbilityView : MonoBehaviour
    {
        [Header("Habilidad normal")]
        [SerializeField] private Button normalButton;

        [SerializeField] private TMP_Text normalText;

        [Header("Ultimate")]
        [SerializeField] private Button ultimateButton;

        [SerializeField] private TMP_Text ultimateText;

        [SerializeField] private TMP_Text chargeText;

        [SerializeField] private Image chargeFill;

        private Character01AbilityViewModel _viewModel;

        public void Bind(Character01AbilityViewModel viewModel)
        {
            Unbind();

            if (viewModel == null || normalButton == null || ultimateButton == null || normalText == null || ultimateText == null)
            {
                Debug.LogError("Faltan referencias de Character01AbilityView.");
                return;
            }

            _viewModel = viewModel;
            _viewModel.Changed += Refresh;

            normalButton.onClick.AddListener(OnNormalClicked);

            ultimateButton.onClick.AddListener(OnUltimateClicked);

            Refresh();
        }

        private void Refresh()
        {
            if (_viewModel == null)
            {
                return;
            }

            normalText.text = _viewModel.NormalText;

            ultimateText.text = _viewModel.UltimateText;

            normalButton.interactable = _viewModel.CanUseNormal;

            ultimateButton.interactable = _viewModel.CanUseUltimate;

            if (chargeText != null)
            {
                chargeText.text = _viewModel.UltimateChargeText;
            }

            if (chargeFill != null)
            {
                chargeFill.fillAmount = _viewModel.UltimateFill;
            }
        }

        private void OnNormalClicked()
        {
            _viewModel?.ActivateNormal();
        }

        private void OnUltimateClicked()
        {
            _viewModel?.ActivateUltimate();
        }

        public void Unbind()
        {
            if (normalButton != null)
            {
                normalButton.onClick.RemoveListener(OnNormalClicked);
            }

            if (ultimateButton != null)
            {
                ultimateButton.onClick.RemoveListener(OnUltimateClicked);
            }

            if (_viewModel != null)
            {
                _viewModel.Changed -= Refresh;
                _viewModel = null;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
