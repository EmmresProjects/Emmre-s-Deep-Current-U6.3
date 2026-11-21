using System;

namespace DeepCurrent
{
    // MVVM (view model): holds the actions behind the title screen.
    // The view shows the best score and raises events. This presenter answers them with the game flow,
    // so the screen itself has no game logic.
    public sealed class TitlePresenter
    {
        readonly ITitleView view;
        readonly ScoreKeeper scores;
        readonly IGameFlow flow;
        readonly Action showCustomize;

        public TitlePresenter(ITitleView titleView, ScoreKeeper scoreKeeper, IGameFlow gameFlow,
            Action openCustomize)
        {
            view = titleView;
            scores = scoreKeeper;
            flow = gameFlow;
            showCustomize = openCustomize;

            view.DiveRequested += StartRun;
            view.CustomizeRequested += OpenCustomize;
            view.QuitRequested += QuitGame;
        }

        public void Show() => view.Show(scores.Best);
        public void Hide() => view.Hide();

        void StartRun() => flow.StartRun();
        void OpenCustomize() => showCustomize();
        void QuitGame() => flow.QuitGame();
    }
}
