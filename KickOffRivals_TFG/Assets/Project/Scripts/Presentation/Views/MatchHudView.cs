using TMPro;
using UnityEngine;
using UnityEngine.UI;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Presentation.Views
{
    public sealed class MatchHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private Button finishButton;

        private MatchHudViewModel _viewModel;
        public void Bind(MatchHudViewModel viewModel)
        {
            Unbind();

            _viewModel = viewModel;
            _viewModel.Changed += Refresh;

            finishButton.onClick.AddListener(OnFinishClicked);
            Refresh();
        }

        private void Refresh()
        {
            if(_viewModel != null)
            {
                scoreText.text = _viewModel.ScoreText;
            }
        }

        private void OnFinishClicked()
        {
            _viewModel?.FinishMatch();
        }

        public void Unbind()
        {
            if(finishButton != null)
            {
                finishButton.onClick.RemoveListener(OnFinishClicked);
            }

            if(_viewModel != null)
            {
                _viewModel.Changed -= Refresh;
                _viewModel.Dispose();
                _viewModel = null;
            }
     
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}