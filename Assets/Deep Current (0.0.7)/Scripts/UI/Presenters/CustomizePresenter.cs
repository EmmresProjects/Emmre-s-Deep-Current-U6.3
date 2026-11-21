using System;
using UnityEngine;

namespace DeepCurrent
{
    // MVP (presenter): owns the two chosen indexes and answers every action in Diver Bay.
    // It builds the preview through DiverWardrobe, so the preview and the diver in play
    // share the same flyweights and the same builder.
    // The view only receives prepared data and never reads the catalog.
    public sealed class CustomizePresenter
    {
        readonly ICustomizeView view;
        readonly DiverWardrobe wardrobe;
        readonly Action returnToTitle;

        int selectedHull;
        int selectedPaint;

        public CustomizePresenter(ICustomizeView customizeView, DiverWardrobe diverWardrobe, Action backToTitle)
        {
            view = customizeView;
            wardrobe = diverWardrobe;
            returnToTitle = backToTitle;

            ConfigureOptions();

            view.HullSelected += SelectHull;
            view.PaintSelected += SelectPaint;
            view.ApplyRequested += ApplyLoadout;
            view.BackRequested += ReturnToTitle;
        }

        void ConfigureOptions()
        {
            DiverCatalog catalog = wardrobe.Catalog;
            if (catalog == null)
            {
                view.SetOptions(new string[0], new Sprite[0], new Color[0]);
                return;
            }

            string[] names = new string[catalog.HullCount];
            Sprite[] icons = new Sprite[catalog.HullCount];
            for (int i = 0; i < catalog.HullCount; i++)
            {
                DiverCatalog.HullOption hull = catalog.HullAt(i);
                names[i] = hull.displayName;
                icons[i] = hull.sprite;
            }

            Color[] paints = new Color[catalog.PaintCount];
            for (int i = 0; i < catalog.PaintCount; i++)
                paints[i] = catalog.PaintAt(i).tint;

            view.SetOptions(names, icons, paints);
        }

        public void Show()
        {
            DiverCatalog catalog = wardrobe.Catalog;
            selectedHull = catalog != null ? catalog.ClampHullIndex(wardrobe.Loadout.HullIndex) : 0;
            selectedPaint = catalog != null ? catalog.ClampPaintIndex(wardrobe.Loadout.PaintIndex) : 0;

            RefreshPreview();
            view.Show();
        }

        public void Hide() => view.Hide();

        void SelectHull(int index)
        {
            DiverCatalog catalog = wardrobe.Catalog;
            selectedHull = catalog != null ? catalog.ClampHullIndex(index) : 0;
            RefreshPreview();
        }

        void SelectPaint(int index)
        {
            DiverCatalog catalog = wardrobe.Catalog;
            selectedPaint = catalog != null ? catalog.ClampPaintIndex(index) : 0;
            RefreshPreview();
        }

        // One shared hull plus this diver's paint. The view just draws what it is given.
        void RefreshPreview()
        {
            view.ShowPreview(wardrobe.Look(selectedHull, selectedPaint));
            view.SetSelection(selectedHull, selectedPaint);
            view.SetCacheNote(wardrobe.SharedHullCount + " HULLS SHARED FROM ONE CACHE");
        }

        void ApplyLoadout()
        {
            wardrobe.Save(selectedHull, selectedPaint);
            returnToTitle();
        }

        void ReturnToTitle() => returnToTitle();
    }
}
