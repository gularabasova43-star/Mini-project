using System;
using System.Media;

namespace MiniProject
{
    public static class SoundService
    {
        // Sadə beep səsi
        public static void PlayBeep(int frequency = 800, int duration = 500)
        {
            Console.Beep(frequency, duration);
        }

        // WAV faylını çalmaq
        public static void PlayWav(string path)
        {
            try
            {
                using (SoundPlayer player = new SoundPlayer(path))
                {
                    player.Play();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Səs çalınarkən xəta baş verdi: " + ex.Message);
            }
        }
    }
}