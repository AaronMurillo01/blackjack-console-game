using System;
using System.Threading;

#pragma warning disable CA1416 // Validate platform compatibility
namespace BlackjackGame
{
    // Audio feedback system using console beeps with musical sequences
    public static class SoundEffects
    {
        private static bool _enabled = true;
        
        // Global toggle for all sound effects (configurable)
        public static bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }
        
        // Quick beep for card dealing action
        public static void PlayCardDeal()
        {
            if (!_enabled) return;
            try
            {
                // High-pitched short beep for crisp card sound
                Console.Beep(800, 100);
            }
            catch { /* Platform may not support beep - fail silently */ }
        }
        
        // Musical sequence for win celebration
        public static void PlayWin()
        {
            if (!_enabled) return;
            try
            {
                // Victory fanfare using musical notes (C major chord progression)
                Console.Beep(523, 150); // C5
                Thread.Sleep(50);
                Console.Beep(659, 150); // E
                Thread.Sleep(50);
                Console.Beep(784, 150); // G
                Thread.Sleep(50);
                Console.Beep(1047, 300); // High C
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayBlackjack()
        {
            if (!_enabled) return;
            try
            {
                // Special victory sound
                Console.Beep(523, 100); // C
                Console.Beep(659, 100); // E
                Console.Beep(784, 100); // G
                Console.Beep(1047, 200); // High C
                Thread.Sleep(100);
                Console.Beep(1047, 100); // High C
                Thread.Sleep(50);
                Console.Beep(1047, 300); // High C
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayLose()
        {
            if (!_enabled) return;
            try
            {
                // Descending tones
                Console.Beep(800, 200);
                Thread.Sleep(50);
                Console.Beep(600, 200);
                Thread.Sleep(50);
                Console.Beep(400, 300);
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayBust()
        {
            if (!_enabled) return;
            try
            {
                // Sharp descending sound
                Console.Beep(1000, 100);
                Console.Beep(300, 300);
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayPush()
        {
            if (!_enabled) return;
            try
            {
                // Neutral sound
                Console.Beep(600, 150);
                Thread.Sleep(50);
                Console.Beep(600, 150);
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayChipSound()
        {
            if (!_enabled) return;
            try
            {
                // Quick high-pitched clicks
                Console.Beep(1200, 50);
                Thread.Sleep(30);
                Console.Beep(1400, 50);
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayShuffle()
        {
            if (!_enabled) return;
            try
            {
                // Rapid ascending and descending tones
                for (int i = 0; i < 5; i++)
                {
                    Console.Beep(400 + i * 100, 50);
                }
                for (int i = 4; i >= 0; i--)
                {
                    Console.Beep(400 + i * 100, 50);
                }
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayMenuSelect()
        {
            if (!_enabled) return;
            try
            {
                Console.Beep(800, 100);
            }
            catch { /* Ignore if beep is not supported */ }
        }
        public static void PlayError()
        {
            if (!_enabled) return;
            try
            {
                Console.Beep(200, 300);
            }
            catch { /* Ignore if beep is not supported */ }
        }
    }
}
#pragma warning restore CA1416
