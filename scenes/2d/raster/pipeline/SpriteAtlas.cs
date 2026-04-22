using System;
using System.IO;

namespace project_PRI122_Smirnov
{
    public sealed class SpriteAtlas
    {
        private static readonly Textures.TexLoader Loader = new Textures.TexLoader();
        private bool _ready;

        public int BoyIdle { get; private set; } = -1;
        public int BoyWalk0 { get; private set; } = -1;
        public int BoyWalk1 { get; private set; } = -1;
        public int BoyWalk2 { get; private set; } = -1;

        public void EnsureLoaded()
        {
            if (_ready)
                return;
            _ready = true;
            BoyIdle = TrySpriteAny("sprite.png");
            BoyWalk0 = TrySpriteAny("sprite1.png");
            BoyWalk1 = TrySpriteAny("sprite2.png");
            BoyWalk2 = TrySpriteAny("sprite3.png");
        }

        public bool BoyOk => BoyIdle >= 0;

        public bool WalkCycleOk => BoyWalk0 >= 0 && BoyWalk1 >= 0 && BoyWalk2 >= 0;

        public int BoyWalkFrame(int index)
        {
            switch (index % 3)
            {
                case 0: return BoyWalk0;
                case 1: return BoyWalk1;
                default: return BoyWalk2;
            }
        }

        private static int TrySpriteAny(params string[] fileNames)
        {
            foreach (string name in fileNames)
            {
                string path = ResolveSpritePath(name);
                if (path == null)
                    continue;
                if (Loader.TryLoadTexture(path, out int id, repeat: false))
                    return id;
            }

            return -1;
        }

        private static string ResolveSpritePath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory ?? ".";
            string[] candidates =
            {
                Path.GetFullPath(Path.Combine(baseDir, "assets", "sprites", fileName))
            };
            foreach (string p in candidates)
            {
                if (File.Exists(p))
                    return p;
            }

            return null;
        }
    }
}
