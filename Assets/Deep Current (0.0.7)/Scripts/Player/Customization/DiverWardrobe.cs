using UnityEngine;

namespace DeepCurrent
{
    // Turns catalog choices into a DiverLook and dresses the diver with it.
    // The Customize screen asks for a look to preview, and a new run asks for the saved look,
    // so both use the same builder and the same shared hulls.
    public sealed class DiverWardrobe
    {
        readonly DiverCatalog catalog;
        readonly HullFlyweightFactory hulls;
        readonly DiverLoadout loadout;

        public DiverWardrobe(DiverCatalog diverCatalog, HullFlyweightFactory hullFactory, DiverLoadout savedLoadout)
        {
            catalog = diverCatalog;
            hulls = hullFactory;
            loadout = savedLoadout;
        }

        public DiverCatalog Catalog => catalog;
        public DiverLoadout Loadout => loadout;

        // How many hull looks are shared right now, shown as a small note in Diver Bay.
        public int SharedHullCount => hulls.SharedCount;

        public DiverLook Look(int hullIndex, int paintIndex)
        {
            DiverCatalog.HullOption hull = catalog != null ? catalog.HullAt(hullIndex) : null;
            DiverCatalog.PaintOption paint = catalog != null ? catalog.PaintAt(paintIndex) : null;

            string hullId = hull != null ? hull.id : string.Empty;
            Color tint = paint != null ? paint.tint : Color.white;

            return new DiverBuilder(hulls).WithHull(hullId).WithPaint(tint).Build();
        }

        public DiverLook SavedLook()
        {
            return Look(loadout.HullIndex, loadout.PaintIndex);
        }

        public void DressSaved(PlayerController player)
        {
            SavedLook().ApplyTo(player);
        }

        public void Save(int hullIndex, int paintIndex)
        {
            loadout.Select(hullIndex, paintIndex);
            loadout.Save();
        }
    }
}
