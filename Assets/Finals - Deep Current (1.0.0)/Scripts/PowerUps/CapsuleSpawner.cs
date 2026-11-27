using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Drops a capsule on 13% of kills and always for an elite, keeps at most a handful alive, and hands the collected one its command.
    public sealed class CapsuleSpawner
    {
        readonly GameSettings settings;
        readonly Transform parent;
        readonly List<SalvageCapsule> live = new List<SalvageCapsule>();
        readonly Stack<SalvageCapsule> spare = new Stack<SalvageCapsule>();

        PowerUpServices services;

        public CapsuleSpawner(GameSettings gameSettings, Transform world)
        {
            settings = gameSettings;
            parent = world;
        }

        public void Configure(PowerUpServices powerUpServices)
        {
            services = powerUpServices;
        }

        public int Count { get { return live.Count; } }

        public void TryDrop(Vector2 position, bool fromElite)
        {
            if (!fromElite && Random.value > settings.capsuleDropChance) return;

            SalvageCapsule capsule = spare.Count > 0 ? spare.Pop() : SalvageCapsule.Build(parent);
            capsule.gameObject.SetActive(true);
            capsule.Setup(position, (CapsuleKind)Random.Range(0, 4), settings.capsuleLife);
            live.Add(capsule);
        }

        public void Tick(float deltaTime, float clock, bool liveWorld)
        {
            PlayerController diver = services != null ? services.Player : null;

            for (int i = live.Count - 1; i >= 0; i--)
            {
                SalvageCapsule capsule = live[i];
                if (!capsule.Tick(deltaTime, clock, liveWorld, diver, settings)) continue;

                // A capsule that reached the diver is applied; one that timed out is not.
                if (liveWorld && diver != null && !diver.Dead
                    && (capsule.Position - diver.Pos).sqrMagnitude < settings.capsuleCollectRadius * settings.capsuleCollectRadius)
                {
                    Apply(capsule);
                }

                Release(capsule);
                live.RemoveAt(i);
            }
        }

        void Apply(SalvageCapsule capsule)
        {
            if (services == null) return;

            Sfx.Play(SfxId.Power, 0.8f, 1f);
            if (services.Fx != null) services.Fx.Spark(capsule.Position, 14, services.Fx.Theme.amber, 0.9f);

            ICommand command = CapsuleCommands.Create(capsule.Kind, services.Player, settings,
                (text, color) => services.Announce(text, color, capsule.Position));
            services.Commands.Execute(command);
        }

        void Release(SalvageCapsule capsule)
        {
            if (capsule == null) return;

            capsule.gameObject.SetActive(false);
            spare.Push(capsule);
        }

        public void ClearAll()
        {
            for (int i = 0; i < live.Count; i++) Release(live[i]);
            live.Clear();
        }
    }
}
