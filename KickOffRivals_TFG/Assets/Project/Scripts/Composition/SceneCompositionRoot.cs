using UnityEngine;
using KickOffRivals.Application.Services;
using KickOffRivals.Presentation.ViewModels;
using KickOffRivals.Presentation.Views;
using KickOffRivals.AI.Composition;


namespace KickOffRivals.Composition
{
    public sealed class SceneCompositionRoot : MonoBehaviour
    {
        [SerializeField] private HomeView homeView;
        [SerializeField] private LoadingView loadingView;
        [SerializeField] private MatchHudView matchHudView;
        [SerializeField] private ResultsView resultsView;

        [SerializeField] private MatchSceneInstaller matchSceneInstaller;

        [SerializeField] private MatchSessionController matchSessionController;

        [SerializeField] private Character01AbilityController character01AbilityController;
        [SerializeField] private MatchBotAIController matchBotAIController;



        private bool _initialized;

        public void Initialize(INavigationService navigation, IMatchService matchService)
        {
            if (_initialized)
            {
                return;
            }

            int viewCount = (homeView != null ? 1 : 0) + (loadingView != null ? 1 : 0) + (matchHudView != null ? 1 : 0) + (resultsView != null ? 1 : 0);

            if(viewCount != 1)
            {
                Debug.LogError("Cada SceneCompositionRoot debe tener exactamente una View asignada");
                return;
            }

            if(homeView != null)
            {
                homeView.Bind(new HomeViewModel(navigation));
            }

            if (loadingView != null)
            {
                loadingView.Bind(new LoadingViewModel(navigation));
            }

            if (matchHudView != null)
            {
                if(matchSceneInstaller == null || matchSessionController == null)
                {
                    Debug.LogError(" Faltan instaladores de Match");
                    return;
                }
                matchSceneInstaller.Initialize(matchService);

                matchHudView.Bind(new MatchHudViewModel(matchService, navigation));

                if (!matchSessionController.Initialize(navigation, matchSceneInstaller))
                {
                    return;
                }

                if (character01AbilityController == null || !character01AbilityController.Initialize(matchService, matchSceneInstaller))
                {
                    Debug.LogError("No se pudo inicializar Character01.");
                    return;
                }


                if (character01AbilityController == null || !character01AbilityController.Initialize(matchService, matchSceneInstaller))
                {
                    Debug.LogError("No se pudo inicializar Character01.");
                    return;
                }

                if (matchBotAIController == null || !matchBotAIController.Initialize(matchService, matchSceneInstaller))
                {
                    Debug.LogError("W08: no se pudo inicializar la IA.");
                    return;
                }

            }

            if (resultsView != null)
            {
                resultsView.Bind(new ResultViewModel(matchService, navigation));
            }

            _initialized = true;

        }
    }
}