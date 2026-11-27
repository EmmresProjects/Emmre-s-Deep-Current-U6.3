namespace DeepCurrent
{
    // Things to remember:
    //  The bay's brain, kept out of the UI: it knows the catalog, the saved loadout and how to dress a diver.
    //  Presenters ask it for a look; nothing in the UI touches PlayerPrefs.
    public sealed class DiverWardrobe
    {
        readonly DiverCatalog catalog;
        readonly DiverLoadout loadout;

        public DiverCatalog Catalog { get { return catalog; } }
        public DiverLoadout Loadout { get { return loadout; } }
        public int SharedHullCount { get { return catalog.SharedHullCount; } }

        public DiverWardrobe(DiverCatalog diverCatalog, DiverLoadout diverLoadout)
        {
            catalog = diverCatalog;
            loadout = diverLoadout;
        }

        public DiverLook Look(int hullIndex, int paintIndex)
        {
            return new DiverLook(catalog.HullAt(hullIndex), catalog.PaintTint(paintIndex));
        }

        public DiverLook SavedLook()
        {
            return Look(loadout.HullIndex, loadout.PaintIndex);
        }

        // Called when a dive starts, so the bay choice is what dives.
        public void DressSaved(PlayerController diver)
        {
            if (diver == null) return;
            SavedLook().ApplyTo(diver);
        }

        public void Save(int hullIndex, int paintIndex)
        {
            loadout.Set(hullIndex, paintIndex);
            loadout.Save();
        }
    }
}
