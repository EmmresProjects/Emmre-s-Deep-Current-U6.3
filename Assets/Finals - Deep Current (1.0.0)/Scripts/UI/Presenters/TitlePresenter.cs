namespace DeepCurrent
{
    // Things to remember:
    //  PRESENTER: the only thing that knows what the title buttons mean.
    //  It reads the best salvage out of the score keeper and asks the flow to dive, so the screen stays a list of boxes and labels.
    public sealed class TitlePresenter
    {
        readonly ITitleView view;
        readonly IGameFlow flow;
        readonly System.Action openBay;
        readonly System.Action openBriefing;
        readonly System.Action openSettings;
        readonly System.Action openAbout;
        ScoreKeeper scores;

        public TitlePresenter(ITitleView titleView, IGameFlow gameFlow, ScoreKeeper scoreKeeper,
            System.Action bay, System.Action briefing, System.Action settings, System.Action about)
        {
            view = titleView;
            flow = gameFlow;
            scores = scoreKeeper;
            openBay = bay;
            openBriefing = briefing;
            openSettings = settings;
            openAbout = about;

            view.DiveRequested += () => { if (flow != null) flow.StartRun(); };
            view.BayRequested += () => { if (openBay != null) openBay(); };
            view.BriefingRequested += () => { if (openBriefing != null) openBriefing(); };
            view.SettingsRequested += () => { if (openSettings != null) openSettings(); };
            view.AboutRequested += () => { if (openAbout != null) openAbout(); };
            view.QuitRequested += () => { if (flow != null) flow.QuitGame(); };
        }

        // The run is built after the screens, so the score keeper arrives here rather than in the constructor.
        // Subscriptions are made once, in the constructor, and never again.
        public void Bind(ScoreKeeper scoreKeeper)
        {
            scores = scoreKeeper;
        }

        public void Show()
        {
            view.Show(scores != null ? scores.Best : 0);
        }

        public void Hide()
        {
            view.Hide();
        }
    }
}
