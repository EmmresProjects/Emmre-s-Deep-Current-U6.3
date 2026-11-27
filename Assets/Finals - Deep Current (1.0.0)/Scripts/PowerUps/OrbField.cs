using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Owns the salvage motes: how many can exist, where they drift, when they are vacuumed.
    //  It is the only thing that adds salvage for a mote, so the +15 is written once.
    public sealed class OrbField
    {
        readonly GameSettings settings;
        readonly ScoreKeeper scores;
        readonly FxSpawner fx;
        readonly Transform parent;
        readonly List<SalvageOrb> live = new List<SalvageOrb>();
        readonly Stack<SalvageOrb> spare = new Stack<SalvageOrb>();

        float clock;

        public PlayerController PlayerRef { get; set; }
        public int Count { get { return live.Count; } }
        public float Clock { get { return clock; } }

        public OrbField(GameSettings gameSettings, ScoreKeeper scoreKeeper, FxSpawner effects, Transform world)
        {
            settings = gameSettings;
            scores = scoreKeeper;
            fx = effects;
            parent = world;
        }

        public void Drop(Vector2 spot, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (live.Count >= settings.orbMaxCount) return;

                SalvageOrb orb = spare.Count > 0 ? spare.Pop() : SalvageOrb.Build(parent);
                orb.gameObject.SetActive(true);
                orb.Setup(spot, this);
                live.Add(orb);
            }
        }

        public void Collect(SalvageOrb orb)
        {
            scores.AddSalvage(settings.orbValue);
            Sfx.Play(SfxId.Pickup, 0.6f, 1f);

            if (fx != null) fx.Spark(orb.Position, 4, fx.Theme.orb, 0.4f);
            if (orb != null && !live.Remove(orb)) return;
            if (orb == null) return;

            orb.gameObject.SetActive(false);
            spare.Push(orb);
        }

        public void Tick(float deltaTime, bool liveWorld)
        {
            clock += deltaTime;

            for (int i = live.Count - 1; i >= 0; i--)
            {
                SalvageOrb orb = live[i];
                if (!orb.Tick(deltaTime, clock, liveWorld, PlayerRef, settings)) continue;

                // Collect() already removed and recycled the orb it was handed.
                if (live.Contains(orb))
                {
                    live.RemoveAt(i);
                    if (orb != null)
                    {
                        orb.gameObject.SetActive(false);
                        spare.Push(orb);
                    }
                }
            }
        }

        public void ClearAll()
        {
            for (int i = 0; i < live.Count; i++)
            {
                if (live[i] == null) continue;

                live[i].gameObject.SetActive(false);
                spare.Push(live[i]);
            }
            live.Clear();
        }
    }
}
