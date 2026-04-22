using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public sealed class RasterLayer
    {
        private readonly DragonFractal _sandboxDragon = new DragonFractal();

        public void Draw(float scaleX, float scaleY, float offsetX, float offsetY, float swingPhase)
        {
            Textures.EnsureInitialized();
            float w = Layout2D.SceneWidth;
            float gy = Layout2D.GroundLineY;
            float h = Layout2D.SceneHeight;
            Gl.glPushMatrix();
            Gl.glTranslatef(offsetX, offsetY, 0f);
            Gl.glScalef(scaleX, scaleY, 1f);
            DrawSkySolid(w, gy);
            DrawTiledBand(0f, gy, w, h, Textures.Grass, 18f, 0.92f, 0.96f, 0.78f, 1f);
            DrawSunDisk();
            DrawHouseBlock();
            DrawTreeBlock();
            DrawSandboxBlock();
            _sandboxDragon.DrawEmbedded(false);
            DrawCloudPuffs(swingPhase, gy);
            Gl.glPopMatrix();
        }

        private static void DrawTiledBand(float x0, float y0, float x1, float y1, int texId, float tile, float cr, float cg, float cb, float ca)
        {
            if (texId < 0 || y1 <= y0 + 0.01f)
                return;
            float bw = x1 - x0;
            float bh = y1 - y0;
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, texId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_REPEAT);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_REPEAT);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(cr, cg, cb, ca);
            float u1 = bw / tile;
            float v1 = bh / tile;
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(0f, 0f);
            Gl.glVertex2f(x0, y0);
            Gl.glTexCoord2f(u1, 0f);
            Gl.glVertex2f(x1, y0);
            Gl.glTexCoord2f(u1, v1);
            Gl.glVertex2f(x1, y1);
            Gl.glTexCoord2f(0f, v1);
            Gl.glVertex2f(x0, y1);
            Gl.glEnd();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawTexRect(float x0, float y0, float x1, float y1, int texId, float u0, float v0, float u1, float v1, float cr, float cg, float cb, float ca)
        {
            if (texId < 0)
                return;
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, texId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(cr, cg, cb, ca);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(u0, v0);
            Gl.glVertex2f(x0, y0);
            Gl.glTexCoord2f(u1, v0);
            Gl.glVertex2f(x1, y0);
            Gl.glTexCoord2f(u1, v1);
            Gl.glVertex2f(x1, y1);
            Gl.glTexCoord2f(u0, v1);
            Gl.glVertex2f(x0, y1);
            Gl.glEnd();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawTexDisk(float cx, float cy, float r, int texId, float cr, float cg, float cb, float ca, int n)
        {
            DrawTexDiskRadial(cx, cy, r, texId, cr, cg, cb, cr, cg, cb, ca, n);
        }

        private static void DrawTexDiskRadial(
            float cx, float cy, float r, int texId,
            float crC, float cgC, float cbC,
            float crE, float cgE, float cbE, float ca, int n)
        {
            if (texId < 0 || r <= 0.01f)
                return;
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, texId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor4f(crC, cgC, cbC, ca);
            Gl.glTexCoord2f(0.5f, 0.5f);
            Gl.glVertex2f(cx, cy);
            Gl.glColor4f(crE, cgE, cbE, ca);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                float c = (float)Math.Cos(a);
                float s = (float)Math.Sin(a);
                Gl.glTexCoord2f(0.5f + 0.5f * c, 0.5f + 0.5f * s);
                Gl.glVertex2f(cx + r * c, cy + r * s);
            }

            Gl.glEnd();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawTexTriangle(
            float x0, float y0, float u0, float v0,
            float x1, float y1, float u1, float v1,
            float x2, float y2, float u2, float v2,
            int texId, float cr, float cg, float cb, float ca)
        {
            if (texId < 0)
                return;
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, texId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(cr, cg, cb, ca);
            Gl.glBegin(Gl.GL_TRIANGLES);
            Gl.glTexCoord2f(u0, v0);
            Gl.glVertex2f(x0, y0);
            Gl.glTexCoord2f(u1, v1);
            Gl.glVertex2f(x1, y1);
            Gl.glTexCoord2f(u2, v2);
            Gl.glVertex2f(x2, y2);
            Gl.glEnd();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawTexTrapezoid(
            float xBl, float yBl, float xBr, float yBr, float xTr, float yTr, float xTl, float yTl,
            float uBl, float vBl, float uBr, float vBr, float uTr, float vTr, float uTl, float vTl,
            int texId, float cr, float cg, float cb, float ca)
        {
            if (texId < 0)
                return;
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, texId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_LINEAR);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(cr, cg, cb, ca);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(uBl, vBl);
            Gl.glVertex2f(xBl, yBl);
            Gl.glTexCoord2f(uBr, vBr);
            Gl.glVertex2f(xBr, yBr);
            Gl.glTexCoord2f(uTr, vTr);
            Gl.glVertex2f(xTr, yTr);
            Gl.glTexCoord2f(uTl, vTl);
            Gl.glVertex2f(xTl, yTl);
            Gl.glEnd();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawSkySolid(float w, float gy)
        {
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glColor3f(
                Palette.DeepBrownR * 0.55f + Palette.SandBgR * 0.45f,
                Palette.DeepBrownG * 0.5f + Palette.SandBgG * 0.5f,
                Palette.DeepBrownB * 0.45f + Palette.SandBgB * 0.55f);
            Gl.glVertex2f(0f, 0f);
            Gl.glVertex2f(w, 0f);
            Gl.glColor3f(
                Palette.SandBgR * 0.92f + Palette.LightOchreR * 0.08f,
                Palette.SandBgG * 0.92f + Palette.LightOchreG * 0.08f,
                Palette.SandBgB * 0.92f + Palette.LightOchreB * 0.08f);
            Gl.glVertex2f(w, gy);
            Gl.glVertex2f(0f, gy);
            Gl.glEnd();
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawSunDisk()
        {
            float cx = Layout2D.SunCx;
            float cy = Layout2D.SunCy;
            float r = Layout2D.SunR;
            int n = 28;
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor3f(
                Palette.LightOchreR * 0.55f + Palette.SandBgR * 0.45f,
                Palette.LightOchreG * 0.55f + Palette.SandBgG * 0.45f,
                Palette.LightOchreB * 0.55f + Palette.SandBgB * 0.45f);
            Gl.glVertex2f(cx, cy);
            Gl.glColor3f(Palette.LightOchreR, Palette.LightOchreG, Palette.LightOchreB);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }

            Gl.glEnd();
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawCloudPuffs(float swingPhase, float groundY)
        {
            float bx = 108f + (float)Math.Sin(swingPhase * 0.55f) * 3f;
            float by = groundY * 0.26f + 6f;
            Gl.glDisable(Gl.GL_TEXTURE_2D);
            DrawCloudPuff(bx, by, 9f);
            DrawCloudPuff(bx + 10f, by + 2f, 7f);
            DrawCloudPuff(bx + 20f, by, 8f);
            Gl.glColor4f(1f, 1f, 1f, 1f);
        }

        private static void DrawCloudPuff(float cx, float cy, float r)
        {
            int n = 16;
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glColor3f(
                Palette.SandBgR * 0.85f + Palette.LightOchreR * 0.15f,
                Palette.SandBgG * 0.85f + Palette.LightOchreG * 0.15f,
                Palette.SandBgB * 0.85f + Palette.LightOchreB * 0.15f);
            Gl.glVertex2f(cx, cy);
            Gl.glColor3f(Palette.SandBgR, Palette.SandBgG, Palette.SandBgB);
            for (int i = 0; i <= n; i++)
            {
                float a = (float)(i * 2.0 * Math.PI / n);
                Gl.glVertex2f(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }

            Gl.glEnd();
        }

        private static void DrawHouseBlock()
        {
            float x = Layout2D.HouseLeft;
            float y = Layout2D.HouseTop;
            float bw = Layout2D.HouseW;
            float bh = Layout2D.HouseH;
            float yWall = y + bh * 0.35f;
            DrawTiledBand(x, yWall, x + bw, y + bh, Textures.Plank, 9f,
                Palette.LightOchreR * 0.98f, Palette.LightOchreG * 0.96f, Palette.LightOchreB * 0.9f, 1f);
            float xL = x - bw * 0.06f;
            float xR = x + bw * 1.06f;
            float xPeak = x + bw * 0.5f;
            DrawTexTriangle(
                xL, yWall, 0f, 1f,
                xPeak, y, 0.5f, 0f,
                xR, yWall, 1f, 1f,
                Textures.Roof,
                Palette.CrowAccentR * 1.05f, Palette.CrowAccentG * 1.02f, Palette.CrowAccentB * 0.98f, 1f);
            DrawTexRect(
                x + bw * 0.38f, y + bh * 0.55f, x + bw * 0.62f, y + bh * 0.88f,
                Textures.Metal, 0f, 0f, 1f, 1f,
                Palette.BucketVioletDeepR, Palette.BucketVioletDeepG, Palette.BucketVioletDeepB, 1f);
        }

        private static void DrawTreeBlock()
        {
            float lx = Layout2D.TreeTrunkLeft;
            float ty = Layout2D.TreeTrunkTop;
            float tw = Layout2D.TreeTrunkW;
            float th = Layout2D.TreeTrunkH;
            float yBot = ty + th;
            DrawTexTrapezoid(
                lx, yBot, lx + tw, yBot, lx + tw * 0.85f, ty, lx + tw * 0.15f, ty,
                0f, 1f, 1f, 1f, 0.85f, 0f, 0.15f, 0f,
                Textures.Bark,
                Palette.DeepBrownR * 1.02f, Palette.DeepBrownG * 1.02f, Palette.DeepBrownB * 1.02f, 1f);
            float ccx = Layout2D.TreeCrownCx;
            float ccy = Layout2D.TreeCrownCy;
            float[] rr = { 14f, 11f, 12f, 10f };
            float[] ox = { 0f, -10f, 8f, -4f };
            float[] oy = { 0f, 6f, -4f, 8f };
            const int crownSegs = 20;
            const float ca = 0.94f;
            for (int k = 0; k < 4; k++)
            {
                float cx = ccx + ox[k];
                float cy = ccy + oy[k];
                float r = rr[k];
                float t = (k & 1) == 0 ? 1f : 0.92f;
                DrawTexDiskRadial(
                    cx, cy, r, Textures.Foliage,
                    Palette.DarkOchreR * t, Palette.DarkOchreG * t, Palette.DarkOchreB * t,
                    Palette.BaseOchreR * 1.02f, Palette.BaseOchreG * 1.02f, Palette.BaseOchreB * 1.02f,
                    ca, crownSegs);
            }
        }

        private static void DrawSandboxBlock()
        {
            float x = Layout2D.SandboxOuterLeft;
            float y = Layout2D.SandboxOuterTop;
            float bw = Layout2D.SandboxOuterW;
            float bh = Layout2D.SandboxOuterH;
            float t = 2.8f;
            float fr = Palette.DeepBrownR * 1.15f;
            float fg = Palette.DeepBrownG * 1.12f;
            float fb = Palette.DeepBrownB * 1.08f;
            DrawTiledBand(x, y, x + bw, y + bh, Textures.Sand, 7f, 1f, 0.93f, 0.78f, 1f);
            DrawTexRect(x - t, y - t, x + bw + t, y, Textures.Plank, 0f, 0f, 1f, 0.4f, fr, fg, fb, 1f);
            DrawTexRect(x - t, y + bh, x + bw + t, y + bh + t, Textures.Plank, 0f, 0.4f, 1f, 1f, fr, fg, fb, 1f);
            DrawTexRect(x - t, y, x, y + bh, Textures.Plank, 0f, 0f, 0.4f, 1f, fr, fg, fb, 1f);
            DrawTexRect(x + bw, y, x + bw + t, y + bh, Textures.Plank, 0f, 0f, 0.4f, 1f, fr, fg, fb, 1f);
        }
    }
}
