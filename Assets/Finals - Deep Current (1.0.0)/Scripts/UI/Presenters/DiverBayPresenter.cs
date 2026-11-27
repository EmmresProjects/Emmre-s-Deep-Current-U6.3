namespace DeepCurrent
{
    // Things to remember:
    //  PRESENTER: the bay's rules, kept out of the layout.
    //  Picking a hull or paint marks the loadout dirty; APPLY & DIVE saves it and dives.
    //  RESET puts the original submersible (classic hull, reef paint) back.
    public sealed class DiverBayPresenter
    {
        readonly IDiverBayView view;
        readonly DiverWardrobe wardrobe;
        readonly IGameFlow flow;

        int hull;
        int paint;

        public DiverBayPresenter(IDiverBayView bayView, DiverWardrobe diverWardrobe, IGameFlow gameFlow)
        {
            view = bayView;
            wardrobe = diverWardrobe;
            flow = gameFlow;

            hull = wardrobe.Loadout.HullIndex;
            paint = wardrobe.Loadout.PaintIndex;

            view.SelectionChanged += OnSelectionChanged;
            view.ApplyRequested += OnApply;
            view.ResetRequested += OnReset;
        }

        void OnSelectionChanged(int hullIndex, int paintIndex)
        {
            hull = hullIndex;
            paint = paintIndex;
            view.Show(Build());
        }

        void OnApply(int hullIndex, int paintIndex)
        {
            hull = hullIndex;
            paint = paintIndex;

            wardrobe.Save(hull, paint);
            view.Hide();

            if (flow != null) flow.StartRun();
        }

        void OnReset()
        {
            hull = 0;
            paint = 0;
            view.Show(Build());
        }

        public void Show()
        {
            view.Show(Build());
        }

        public void Hide()
        {
            view.Hide();
        }

        DiverBayModel Build()
        {
            DiverCatalog catalog = wardrobe.Catalog;
            int hullCount = catalog.HullCount;
            int paintCount = catalog.PaintCount;

            var model = new DiverBayModel
            {
                HullNames = new string[hullCount],
                HullSprites = new UnityEngine.Sprite[hullCount],
                PaintNames = new string[paintCount],
                PaintTints = new UnityEngine.Color[paintCount],
                HullIndex = hull,
                PaintIndex = paint,
                SharedHullCount = catalog.SharedHullCount
            };

            for (int i = 0; i < hullCount; i++)
            {
                model.HullNames[i] = catalog.HullName(i);
                model.HullSprites[i] = catalog.HullSprite(i);
            }

            for (int i = 0; i < paintCount; i++)
            {
                model.PaintNames[i] = catalog.PaintName(i);
                model.PaintTints[i] = catalog.PaintTint(i);
            }

            return model;
        }
    }
}
