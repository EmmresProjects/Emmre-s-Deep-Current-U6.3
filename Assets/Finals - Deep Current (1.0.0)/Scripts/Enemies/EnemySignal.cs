using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The colour a kind shows: its telegraph ring, its death burst and its sheet in the briefing all read from here, so a contact is never two colours at once.
    public static class EnemySignal
    {
        public static Color Of(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Angler: return Theme.Hex(0x3DF2CF);
                case EnemyKind.Spitter: return Theme.Hex(0x9DFF8A);
                case EnemyKind.Elite: return Theme.Hex(0xFFC24B);
                default: return Theme.Hex(0xFF8A5C);
            }
        }
    }
}
