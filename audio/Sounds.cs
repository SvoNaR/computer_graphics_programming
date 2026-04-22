using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal static class Sounds
    {
        private static readonly object WaveLock = new object();
        private static readonly Dictionary<string, SoundPlayer> WavePlayers = new Dictionary<string, SoundPlayer>(StringComparer.OrdinalIgnoreCase);

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, IntPtr returnValue, int returnLength, IntPtr winHandle);

        private static string ResolvePath(string baseName, out bool isMp3)
        {
            isMp3 = false;
            string[] roots =
            {
                Path.Combine(Application.StartupPath, "assets", "sounds"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "sounds")
            };

            foreach (string root in roots)
            {
                string mp3 = Path.Combine(root, baseName + ".mp3");
                if (File.Exists(mp3))
                {
                    isMp3 = true;
                    return mp3;
                }

                string wav = Path.Combine(root, baseName + ".wav");
                if (File.Exists(wav))
                    return wav;
            }

            return null;
        }

        private static bool TryPlayMci(string alias, string path)
        {
            try
            {
                mciSendString("close " + alias, IntPtr.Zero, 0, IntPtr.Zero);
                string full = Path.GetFullPath(path);
                if (!File.Exists(full))
                    return false;
                string q = "\"" + full + "\"";
                bool isMp3 = full.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase);
                string[] openCmds;
                if (isMp3)
                {
                    openCmds = new[]
                    {
                        "open " + q + " alias " + alias,
                        "open " + q + " type mpegvideo alias " + alias,
                        "open " + q + " type MPEGVideo alias " + alias,
                        "open " + q + " type MPEGAudio alias " + alias
                    };
                }
                else
                {
                    openCmds = new[]
                    {
                        "open " + q + " type waveaudio alias " + alias,
                        "open " + q + " alias " + alias
                    };
                }

                foreach (string openCmd in openCmds)
                {
                    mciSendString("close " + alias, IntPtr.Zero, 0, IntPtr.Zero);
                    if (mciSendString(openCmd, IntPtr.Zero, 0, IntPtr.Zero) != 0)
                        continue;
                    if (mciSendString("play " + alias, IntPtr.Zero, 0, IntPtr.Zero) != 0)
                    {
                        mciSendString("close " + alias, IntPtr.Zero, 0, IntPtr.Zero);
                        continue;
                    }

                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private static void TryPlayWave(string path)
        {
            try
            {
                lock (WaveLock)
                {
                    if (!WavePlayers.TryGetValue(path, out SoundPlayer sp))
                    {
                        sp = new SoundPlayer(path);
                        sp.Load();
                        WavePlayers[path] = sp;
                    }

                    sp.Play();
                }
            }
            catch
            {
            }
        }

        private static void PlayNamed(string baseName, string mciAlias)
        {
            string path = ResolvePath(baseName, out bool isMp3);
            if (path == null)
                return;
            if (isMp3 || !path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
            {
                if (TryPlayMci(mciAlias, path))
                    return;
            }

            if (File.Exists(path) && path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                TryPlayWave(path);
        }

        public static void PlayFlyCrow() => PlayNamed("fly_crow", "psr_fly_crow");

        public static void PlayCrow() => PlayNamed("crow", "psr_crow");

        public static void PlayKnock() => PlayNamed("knock", "psr_knock");
    }
}
