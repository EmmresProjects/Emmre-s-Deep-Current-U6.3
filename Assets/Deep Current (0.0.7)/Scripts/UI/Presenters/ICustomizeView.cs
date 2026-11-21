using System;
using UnityEngine;

namespace DeepCurrent
{
    // What the customize presenter is allowed to ask of the Diver Bay screen.
    // The view draws the options and the preview. It never reads the catalog or the save file.
    public interface ICustomizeView
    {
        event Action<int> HullSelected;
        event Action<int> PaintSelected;
        event Action ApplyRequested;
        event Action BackRequested;

        void SetOptions(string[] hullNames, Sprite[] hullIcons, Color[] paints);
        void ShowPreview(DiverLook look);
        void SetSelection(int hullIndex, int paintIndex);
        void SetCacheNote(string note);
        void Show();
        void Hide();
    }
}
