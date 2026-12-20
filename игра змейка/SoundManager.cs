using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace игра_змейка
{
    public static class SoundManager
    {
        public static bool MusicEnabled = true;
        public static bool SoundEnabled = true;
        private static SoundPlayer musicMenu;
        private static SoundPlayer musicGame;
        private static SoundPlayer eat;
        private static SoundPlayer crash;
        private static SoundPlayer click;

        static SoundManager()
        {
            string dir = Application.StartupPath;
            musicMenu = Load(dir, "menu.wav");
            musicGame = Load(dir, "game.wav");
            eat = Load(dir, "eat.wav");
            crash = Load(dir, "crash.wav");
            click = Load(dir, "click.wav");
        }
        private static SoundPlayer Load(string dir, string file)
        {
            string path = Path.Combine(dir, file);
            if (!File.Exists(path)) return null;
            var p = new SoundPlayer(path);
            p.Load();
            return p;
        }
        public static void PlayMenuMusic()
        {
            if (!MusicEnabled) return;
            musicGame?.Stop();
            musicMenu?.PlayLooping();
        }
        public static void PlayGameMusic()
        {
            if (!MusicEnabled) return;
            musicMenu?.Stop();
            musicGame?.PlayLooping();
        }
        public static void StopMusic()
        {
            musicMenu?.Stop();
            musicGame?.Stop();
        }
        public static void PlayEat()
        {
            if (!SoundEnabled) return;
            eat?.Play();
            if (MusicEnabled && musicGame != null)
                musicGame.PlayLooping();
        }
        public static void PlayCrash()
        {
            if (SoundEnabled) crash?.Play();
        }
        public static void PlayClick()
        { 
            if (SoundEnabled) click?.Play(); 
        }
    }
}