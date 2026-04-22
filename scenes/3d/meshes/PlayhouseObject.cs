using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class PlayhouseObject
    {
        private const float Y0 = 0.12f;
        private const float RoofOverhang = 1.07f;
        private const float RoofThickHalf = 0.045f;
        public static void GetCollisionFootprint(out float ax, out float az, out float hw, out float hd)
        {
            float cx = Layout3D.HouseX;
            float cz = Layout3D.HouseZ;
            float m = Layout3D.MeshScale;
            float hx = Layout3D.HouseBodyHalf;
            float hz = Layout3D.HouseBodyHalf;
            float rx = hx * RoofOverhang;
            float rz = hz * RoofOverhang;
            ax = cx;
            hw = 2f * m * rx;
            float zBack = cz + m * (-rz);
            float zFront = cz + m * rz;
            az = (zBack + zFront) * 0.5f;
            hd = zFront - zBack;
        }

        public static void GetSlideCollisionFootprint(out float ax, out float az, out float hw, out float hd)
        {
            float m = Layout3D.MeshScale;
            float cx = Layout3D.HouseX;
            float cz = Layout3D.HouseZ;
            float hz = Layout3D.HouseBodyHalf;
            float yWall = Y0 + 2f * hz;
            float yPeak = yWall + 1.12f;
            GetGableSlideAnchor(cx, cz, hz, hz, yWall, yPeak, out float xTop, out _, out float zSlide);
            float zTopW = cz + m * (zSlide - cz);
            float zBotW = cz + m * ((cz + 0.14f * hz) - cz);
            float zMin = Math.Min(zTopW, zBotW) - m * 0.22f;
            float zMax = Math.Max(zTopW, zBotW) + m * 0.22f;
            float xTopW = cx + m * (xTop - cx);
            float xBotW = cx + m * (Layout3D.SlideFootX - cx);
            float minX = Math.Min(xTopW, xBotW);
            float maxX = Math.Max(xTopW, xBotW);
            float padX = m * 0.1f;
            float padZ = m * 0.07f;
            ax = (minX + maxX) * 0.5f;
            hw = maxX - minX + padX;
            az = (zMin + zMax) * 0.5f;
            hd = zMax - zMin + padZ;
        }

        public static void Draw()
        {
            float cx = Layout3D.HouseX;
            float cz = Layout3D.HouseZ;
            float hx = Layout3D.HouseBodyHalf;
            float hz = Layout3D.HouseBodyHalf;
            float y0 = Y0;
            float yWall = y0 + 2f * hx;
            float yPeak = yWall + 1.12f;
            float rx = hx * RoofOverhang;
            float rz = hz * RoofOverhang;
            float m = Layout3D.MeshScale;
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, y0, cz);
            Gl.glScalef(m, m, m);
            Gl.glTranslatef(-cx, -y0, -cz);
            DrawBodyBox(cx, cz, hx, hz, y0, yWall, m);
            DrawThickGableRoof(cx, cz, rx, rz, yWall, yPeak, m);
            DrawGableEndCaps(cx, cz, rx, rz, yWall, yPeak);
            DrawChimney(cx, cz, hx, hz, yWall, yPeak);
            DrawLeftGableWindowAndSlideLip(cx, cz, rx, rz, yWall, yPeak);
            DrawVolumetricOpenings(cx, cz, hx, hz, y0, yWall);
            DrawDecorativeDoor(cx, cz, hz, y0);
            GetGableSlideAnchor(cx, cz, hx, hz, yWall, yPeak, out float sx, out float sy, out float sz);
            DrawRoofSlide(sx, sy, sz, cx, cz, hz);
            Gl.glPopMatrix();
        }

        private static float GableUpperY(float z, float cz, float rz, float yWall, float yPeak)
        {
            float z0 = cz - rz;
            float z1 = cz + rz;
            if (z <= cz)
                return yWall + (yPeak - yWall) * (z - z0) / (cz - z0 + 1e-5f);
            return yWall + (yPeak - yWall) * (z1 - z) / (z1 - cz + 1e-5f);
        }

        private static void GetGableSlideAnchor(float cx, float cz, float hx, float hz, float yWall, float yPeak, out float xTop, out float yTop, out float zSlide)
        {
            float d = RoofThickHalf;
            float rx = hx * RoofOverhang;
            float rz = hz * RoofOverhang;
            float xl = cx - rx;
            zSlide = cz;
            xTop = xl - d - 0.048f;
            yTop = yWall + 0.062f;
        }

        private static void DrawLeftGableWindowAndSlideLip(float cx, float cz, float rx, float rz, float yWall, float yPeak)
        {
            float d = RoofThickHalf;
            float xl = cx - rx;
            float xFace = xl - d + 0.018f;
            float wz0 = cz - 0.14f * rz;
            float wz1 = cz + 0.14f * rz;
            float wy0 = yWall + 0.30f * (yPeak - yWall);
            float wy1 = yWall + 0.62f * (yPeak - yWall);
            float yCap = Math.Min(GableUpperY(wz0, cz, rz, yWall, yPeak), GableUpperY(wz1, cz, rz, yWall, yPeak)) - 0.07f;
            if (wy1 > yCap)
                wy1 = yCap;
            if (wy1 < wy0 + 0.14f)
                wy0 = wy1 - 0.26f * (yPeak - yWall);

            float darkR = Palette.DeepBrownR * 0.45f;
            float darkG = Palette.DeepBrownG * 0.42f;
            float darkB = Palette.DeepBrownB * 0.4f;
            EmitOpeningMinusX(wz0, wz1, wy0, wy1, xFace, 0.036f, 0.062f, darkR, darkG, darkB);

            float zs = cz;
            float hw = 0.3f;
            float yLip = yWall + 0.062f;
            float xOut = xl - d - 0.055f;
            Palette.GlColorLightOchre();
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glNormal3f(0f, 1f, 0f);
            Gl.glVertex3f(xOut, yLip, zs - hw);
            Gl.glVertex3f(xl - d - 0.002f, yLip, zs - hw);
            Gl.glVertex3f(xl - d - 0.002f, yLip, zs + hw);
            Gl.glVertex3f(xOut, yLip, zs + hw);
            Gl.glEnd();
        }

        private static void DrawBodyBox(float cx, float cz, float hx, float hz, float y0, float y1, float meshScale)
        {
            Palette.GlColorBaseOchre();
            if (Textures.Plank >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Plank);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                const float tile = 0.55f;
                Gl.glBegin(Gl.GL_QUADS);
                BoxQuads.EmitSolidQuadsTextured(cx - hx, y0, cz - hz, cx + hx, y1, cz + hz, tile, meshScale);
                Gl.glEnd();
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
            {
                Gl.glBegin(Gl.GL_QUADS);
                BoxQuads.EmitSolidQuads(cx - hx, y0, cz - hz, cx + hx, y1, cz + hz);
                Gl.glEnd();
            }
        }

        private static void DrawThickGableRoof(float cx, float cz, float rx, float rz, float yWall, float yPeak, float meshScale)
        {
            if (Textures.Roof >= 0)
            {
                Gl.glEnable(Gl.GL_TEXTURE_2D);
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, Textures.Roof);
                Gl.glTexEnvi(Gl.GL_TEXTURE_ENV, Gl.GL_TEXTURE_ENV_MODE, Gl.GL_MODULATE);
                Gl.glColor3f(0.92f, 0.88f, 0.82f);
                DrawExtrudedRoofQuad(cx - rx, yWall, cz + rz, cx + rx, yWall, cz + rz, cx + rx, yPeak, cz, cx - rx, yPeak, cz, RoofThickHalf, outwardSign: 1f, useRoofTexture: true, roofUvScale: meshScale);
                DrawExtrudedRoofQuad(cx - rx, yWall, cz - rz, cx - rx, yPeak, cz, cx + rx, yPeak, cz, cx + rx, yWall, cz - rz, RoofThickHalf, outwardSign: -1f, useRoofTexture: true, roofUvScale: meshScale);
                Gl.glDisable(Gl.GL_TEXTURE_2D);
            }
            else
            {
                Palette.GlColorDarkOchre();
                DrawExtrudedRoofQuad(cx - rx, yWall, cz + rz, cx + rx, yWall, cz + rz, cx + rx, yPeak, cz, cx - rx, yPeak, cz, RoofThickHalf, outwardSign: 1f, useRoofTexture: false, roofUvScale: 1f);
                DrawExtrudedRoofQuad(cx - rx, yWall, cz - rz, cx - rx, yPeak, cz, cx + rx, yPeak, cz, cx + rx, yWall, cz - rz, RoofThickHalf, outwardSign: -1f, useRoofTexture: false, roofUvScale: 1f);
            }
        }

        private static void DrawGableEndCaps(float cx, float cz, float rx, float rz, float yWall, float yPeak)
        {
            Palette.GlColorDarkOchre();
            float d = RoofThickHalf;
            float z0 = cz - rz;
            float z1 = cz + rz;
            float xl = cx - rx;
            float xr = cx + rx;
            Gl.glBegin(Gl.GL_TRIANGLES);
            Gl.glNormal3f(-1f, 0f, 0f);
            Gl.glVertex3f(xl - d, yWall, z0);
            Gl.glVertex3f(xl - d, yWall, z1);
            Gl.glVertex3f(xl - d, yPeak, cz);
            Gl.glNormal3f(1f, 0f, 0f);
            Gl.glVertex3f(xl + d, yPeak, cz);
            Gl.glVertex3f(xl + d, yWall, z1);
            Gl.glVertex3f(xl + d, yWall, z0);
            Gl.glNormal3f(1f, 0f, 0f);
            Gl.glVertex3f(xr + d, yWall, z0);
            Gl.glVertex3f(xr + d, yWall, z1);
            Gl.glVertex3f(xr + d, yPeak, cz);
            Gl.glNormal3f(-1f, 0f, 0f);
            Gl.glVertex3f(xr - d, yPeak, cz);
            Gl.glVertex3f(xr - d, yWall, z1);
            Gl.glVertex3f(xr - d, yWall, z0);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_QUADS);
            EmitSideQuad(xl - d, yWall, z0, xl - d, yPeak, cz, xl + d, yPeak, cz, xl + d, yWall, z0, false, 1f);
            EmitSideQuad(xl - d, yWall, z1, xl + d, yWall, z1, xl + d, yPeak, cz, xl - d, yPeak, cz, false, 1f);
            EmitSideQuad(xl - d, yWall, z0, xl + d, yWall, z0, xl + d, yWall, z1, xl - d, yWall, z1, false, 1f);
            EmitSideQuad(xr + d, yWall, z0, xr + d, yPeak, cz, xr - d, yPeak, cz, xr - d, yWall, z0, false, 1f);
            EmitSideQuad(xr + d, yWall, z1, xr - d, yWall, z1, xr - d, yPeak, cz, xr + d, yPeak, cz, false, 1f);
            EmitSideQuad(xr + d, yWall, z0, xr - d, yWall, z0, xr - d, yWall, z1, xr + d, yWall, z1, false, 1f);
            Gl.glEnd();
        }

        private static void DrawChimney(float cx, float cz, float hx, float hz, float yWall, float yPeak)
        {
            float x = cx + hx * 0.55f;
            float z = cz - hz * 0.48f;
            float baseY = yWall + 0.42f;
            float topY = yPeak - 0.08f;
            float t = 0.14f;
            Palette.GlColorDeepBrown();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x - t, baseY, z - t, x + t, topY, z + t);
            Gl.glEnd();
            Palette.GlColorDarkOchre();
            Meshes.DrawCylinderY(topY - 0.02f, topY + 0.17f, x, z, t * 1.05f, 10);
        }

        private static void DrawVolumetricOpenings(float cx, float cz, float hx, float hz, float y0, float yWall)
        {
            float zFace = cz + hz + 0.02f;
            float frameD = 0.075f;
            float frameT = 0.042f;
            float doorW = 0.74f;
            float doorH = 1.38f;
            float doorY0 = y0 + 0.1f;
            float doorY1 = doorY0 + doorH;
            float doorX0 = cx - doorW * 0.5f;
            float doorX1 = cx + doorW * 0.5f;
            float darkR = Palette.DeepBrownR * 0.45f;
            float darkG = Palette.DeepBrownG * 0.42f;
            float darkB = Palette.DeepBrownB * 0.4f;
            EmitOpeningPlusZ(doorX0, doorX1, doorY0, doorY1, zFace, frameT, frameD, darkR, darkG, darkB);
            float sideWinW = 0.62f;
            float sideWinH = 0.58f;
            float sideY0 = y0 + 0.95f;
            float sideY1 = sideY0 + sideWinH;
            float sz0 = cz - sideWinW * 0.5f;
            float sz1 = cz + sideWinW * 0.5f;
            float xL = cx - hx;
            float xR = cx + hx;
            EmitOpeningPlusX(sz0, sz1, sideY0, sideY1, xR, frameT, frameD, darkR, darkG, darkB);
        }

        private static void DrawDecorativeDoor(float cx, float cz, float hz, float y0)
        {
            float z = cz + hz + 0.034f;
            float doorW = 0.74f;
            float doorH = 1.38f;
            float doorY0 = y0 + 0.1f;
            float doorY1 = doorY0 + doorH;
            float x0 = cx - doorW * 0.5f;
            float x1 = cx + doorW * 0.5f;
            float archR = doorW * 0.42f;
            float archBaseY = doorY1;
            float archTopY = archBaseY + archR;
            Palette.GlColorDeepBrown();
            float pilW = 0.07f;
            float pilD = 0.028f;
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x0 - pilW, doorY0 - 0.06f, z, x0, archTopY + 0.04f, z + pilD);
            BoxQuads.EmitSolidQuads(x1, doorY0 - 0.06f, z, x1 + pilW, archTopY + 0.04f, z + pilD);
            BoxQuads.EmitSolidQuads(x0 - pilW, doorY0 - 0.06f, z + pilD, x1 + pilW, doorY0, z + pilD + 0.02f);
            Gl.glEnd();
            Gl.glBegin(Gl.GL_TRIANGLE_FAN);
            Gl.glNormal3f(0f, 0f, 1f);
            Gl.glVertex3f(cx, archBaseY, z + pilD + 0.01f);
            int n = 14;
            for (int i = 0; i <= n; i++)
            {
                float u = (float)i / n;
                float ang = (float)(Math.PI * (1.0 - u));
                float ax = cx + archR * (float)Math.Cos(ang);
                float ay = archBaseY + archR * (float)Math.Sin(ang);
                Gl.glVertex3f(ax, ay, z + pilD + 0.01f);
            }

            Gl.glEnd();
            Palette.GlColorLightOchre();
            float stepH = 0.07f;
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x0 - pilW - 0.02f, y0, z - 0.01f, x1 + pilW + 0.02f, y0 + stepH, z + pilD + 0.04f);
            Gl.glEnd();
            float panelInset = 0.09f;
            Palette.GlColorBaseOchre();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x0 + panelInset, doorY0 + 0.12f, z + 0.002f, cx - 0.03f, doorY1 - 0.1f, z + 0.002f);
            BoxQuads.EmitSolidQuads(cx + 0.03f, doorY0 + 0.12f, z + 0.002f, x1 - panelInset, doorY1 - 0.1f, z + 0.002f);
            BoxQuads.EmitSolidQuads(x0 + panelInset, doorY0 + 0.12f, z + 0.002f, x1 - panelInset, doorY0 + 0.38f, z + 0.002f);
            BoxQuads.EmitSolidQuads(x0 + panelInset, doorY0 + 0.42f, z + 0.002f, x1 - panelInset, doorY1 - 0.1f, z + 0.002f);
            Gl.glEnd();
            Gl.glColor3f(0.72f, 0.58f, 0.22f);
            Meshes.DrawSphereLow(cx + doorW * 0.28f, doorY0 + doorH * 0.52f, z + 0.045f, 0.055f, 6, 8);
            float lintelH = 0.055f;
            Palette.GlColorDeepBrown();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x0 - pilW * 0.5f, archTopY + 0.02f, z, x1 + pilW * 0.5f, archTopY + 0.02f + lintelH, z + pilD + 0.015f);
            Gl.glEnd();
        }

        private static void DrawRoofSlide(float xTop, float yTop, float zSlide, float cx, float cz, float hz)
        {
            float xBot = Layout3D.SlideFootX;
            float yBot = 0.28f;
            float halfW = 0.3f;
            float taper = 1.05f;
            float thick = 0.065f;
            float railH = 0.17f;
            float zBotC = cz + 0.14f * hz;
            float tlx = xTop;
            float tlz = zSlide - halfW;
            float trx = xTop;
            float trz = zSlide + halfW;
            float blx = xBot;
            float blz = zBotC - halfW * taper;
            float brx = xBot;
            float brz = zBotC + halfW * taper;
            Palette.GlColorLightOchre();
            DrawExtrudedQuadAsBeam(tlx, yTop, tlz, trx, yTop, trz, brx, yBot, brz, blx, yBot, blz, thick * 0.5f);
            float railW = 0.048f;
            float ro = 0.038f;
            Palette.GlColorDarkOchre();
            Gl.glBegin(Gl.GL_QUADS);
            EmitSlopedRail(tlx, yTop, tlz + ro, blx, yBot, blz + ro * taper, 0f, 1f, railW, railH * 0.92f);
            EmitSlopedRail(trx, yTop, trz - ro, brx, yBot, brz - ro * taper, 0f, -1f, railW, railH * 0.92f);
            Gl.glEnd();
        }

        private static void EmitOpeningPlusZ(float x0, float x1, float y0, float y1, float zFace, float frameT, float frameD, float darkR, float darkG, float darkB)
        {
            Palette.GlColorDeepBrown();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x0 - frameT, y0 - frameT, zFace, x1 + frameT, y0, zFace + frameD);
            BoxQuads.EmitSolidQuads(x0 - frameT, y1, zFace, x1 + frameT, y1 + frameT, zFace + frameD);
            BoxQuads.EmitSolidQuads(x0 - frameT, y0, zFace, x0, y1, zFace + frameD);
            BoxQuads.EmitSolidQuads(x1, y0, zFace, x1 + frameT, y1, zFace + frameD);
            Gl.glEnd();
            Gl.glColor3f(darkR, darkG, darkB);
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(x0, y0, zFace + frameD * 0.35f, x1, y1, zFace + frameD * 0.9f);
            Gl.glEnd();
        }

        private static void EmitOpeningMinusX(float z0, float z1, float y0, float y1, float xFace, float frameT, float frameD, float darkR, float darkG, float darkB)
        {
            float xOut = xFace - frameD;
            Palette.GlColorDeepBrown();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(xOut, y0 - frameT, z0 - frameT, xFace, y0, z1 + frameT);
            BoxQuads.EmitSolidQuads(xOut, y1, z0 - frameT, xFace, y1 + frameT, z1 + frameT);
            BoxQuads.EmitSolidQuads(xOut, y0, z0 - frameT, xFace, y1, z0);
            BoxQuads.EmitSolidQuads(xOut, y0, z1, xFace, y1, z1 + frameT);
            Gl.glEnd();
            Gl.glColor3f(darkR, darkG, darkB);
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(xOut + frameD * 0.35f, y0, z0, xFace - frameD * 0.08f, y1, z1);
            Gl.glEnd();
        }

        private static void EmitOpeningPlusX(float z0, float z1, float y0, float y1, float xFace, float frameT, float frameD, float darkR, float darkG, float darkB)
        {
            float xOut = xFace + frameD;
            Palette.GlColorDeepBrown();
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(xFace, y0 - frameT, z0 - frameT, xOut, y0, z1 + frameT);
            BoxQuads.EmitSolidQuads(xFace, y1, z0 - frameT, xOut, y1 + frameT, z1 + frameT);
            BoxQuads.EmitSolidQuads(xFace, y0, z0 - frameT, xOut, y1, z0);
            BoxQuads.EmitSolidQuads(xFace, y0, z1, xOut, y1, z1 + frameT);
            Gl.glEnd();
            Gl.glColor3f(darkR, darkG, darkB);
            Gl.glBegin(Gl.GL_QUADS);
            BoxQuads.EmitSolidQuads(xFace + frameD * 0.08f, y0, z0, xOut - frameD * 0.35f, y1, z1);
            Gl.glEnd();
        }

        private static void RoofUv(float x, float y, float z, float uvScale)
        {
            Gl.glTexCoord2f((x * 0.11f + z * 0.095f) * uvScale, y * 0.4f * uvScale);
        }

        private static void DrawExtrudedRoofQuad(float ax, float ay, float az, float bx, float by, float bz, float cxp, float cy, float cz, float dx, float dy, float dz, float halfThick, float outwardSign, bool useRoofTexture, float roofUvScale)
        {
            float ex = bx - ax, ey = by - ay, ez = bz - az;
            float fx = dx - ax, fy = dy - ay, fz = dz - az;
            float nx = ey * fz - ez * fy;
            float ny = ez * fx - ex * fz;
            float nz = ex * fy - ey * fx;
            float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
            if (len < 1e-5f)
                return;
            nx /= len;
            ny /= len;
            nz /= len;
            nx *= outwardSign;
            ny *= outwardSign;
            nz *= outwardSign;
            float ox = nx * halfThick, oy = ny * halfThick, oz = nz * halfThick;
            float a0x = ax - ox, a0y = ay - oy, a0z = az - oz;
            float b0x = bx - ox, b0y = by - oy, b0z = bz - oz;
            float c0x = cxp - ox, c0y = cy - oy, c0z = cz - oz;
            float d0x = dx - ox, d0y = dy - oy, d0z = dz - oz;
            float a1x = ax + ox, a1y = ay + oy, a1z = az + oz;
            float b1x = bx + ox, b1y = by + oy, b1z = bz + oz;
            float c1x = cxp + ox, c1y = cy + oy, c1z = cz + oz;
            float d1x = dx + ox, d1y = dy + oy, d1z = dz + oz;
            Gl.glBegin(Gl.GL_QUADS);
            NormalFromTriangle(a0x, a0y, a0z, b0x, b0y, b0z, c0x, c0y, c0z);
            if (useRoofTexture)
                RoofUv(a0x, a0y, a0z, roofUvScale);
            Gl.glVertex3f(a0x, a0y, a0z);
            if (useRoofTexture)
                RoofUv(b0x, b0y, b0z, roofUvScale);
            Gl.glVertex3f(b0x, b0y, b0z);
            if (useRoofTexture)
                RoofUv(c0x, c0y, c0z, roofUvScale);
            Gl.glVertex3f(c0x, c0y, c0z);
            if (useRoofTexture)
                RoofUv(d0x, d0y, d0z, roofUvScale);
            Gl.glVertex3f(d0x, d0y, d0z);
            NormalFromTriangle(a1x, a1y, a1z, d1x, d1y, d1z, c1x, c1y, c1z);
            if (useRoofTexture)
                RoofUv(a1x, a1y, a1z, roofUvScale);
            Gl.glVertex3f(a1x, a1y, a1z);
            if (useRoofTexture)
                RoofUv(d1x, d1y, d1z, roofUvScale);
            Gl.glVertex3f(d1x, d1y, d1z);
            if (useRoofTexture)
                RoofUv(c1x, c1y, c1z, roofUvScale);
            Gl.glVertex3f(c1x, c1y, c1z);
            if (useRoofTexture)
                RoofUv(b1x, b1y, b1z, roofUvScale);
            Gl.glVertex3f(b1x, b1y, b1z);
            EmitSideQuad(a0x, a0y, a0z, b0x, b0y, b0z, b1x, b1y, b1z, a1x, a1y, a1z, useRoofTexture, roofUvScale);
            EmitSideQuad(b0x, b0y, b0z, c0x, c0y, c0z, c1x, c1y, c1z, b1x, b1y, b1z, useRoofTexture, roofUvScale);
            EmitSideQuad(c0x, c0y, c0z, d0x, d0y, d0z, d1x, d1y, d1z, c1x, c1y, c1z, useRoofTexture, roofUvScale);
            EmitSideQuad(d0x, d0y, d0z, a0x, a0y, a0z, a1x, a1y, a1z, d1x, d1y, d1z, useRoofTexture, roofUvScale);
            Gl.glEnd();
        }

        private static void EmitSideQuad(float x0, float y0, float z0, float x1, float y1, float z1, float x2, float y2, float z2, float x3, float y3, float z3, bool useRoofTexture, float roofUvScale)
        {
            NormalFromTriangle(x0, y0, z0, x1, y1, z1, x2, y2, z2);
            if (useRoofTexture)
                RoofUv(x0, y0, z0, roofUvScale);
            Gl.glVertex3f(x0, y0, z0);
            if (useRoofTexture)
                RoofUv(x1, y1, z1, roofUvScale);
            Gl.glVertex3f(x1, y1, z1);
            if (useRoofTexture)
                RoofUv(x2, y2, z2, roofUvScale);
            Gl.glVertex3f(x2, y2, z2);
            if (useRoofTexture)
                RoofUv(x3, y3, z3, roofUvScale);
            Gl.glVertex3f(x3, y3, z3);
        }

        private static void NormalFromTriangle(float x0, float y0, float z0, float x1, float y1, float z1, float x2, float y2, float z2)
        {
            float ax = x1 - x0, ay = y1 - y0, az = z1 - z0;
            float bx = x2 - x0, by = y2 - y0, bz = z2 - z0;
            float nx = ay * bz - az * by;
            float ny = az * bx - ax * bz;
            float nz = ax * by - ay * bx;
            float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
            if (len > 1e-6f)
            {
                nx /= len;
                ny /= len;
                nz /= len;
            }

            Gl.glNormal3f(nx, ny, nz);
        }

        private static void DrawExtrudedQuadAsBeam(float ax, float ay, float az, float bx, float by, float bz, float cxp, float cy, float cz, float dx, float dy, float dz, float halfThick)
        {
            float ex = bx - ax, ey = by - ay, ez = bz - az;
            float fx = dx - ax, fy = dy - ay, fz = dz - az;
            float nx = ey * fz - ez * fy;
            float ny = ez * fx - ex * fz;
            float nz = ex * fy - ey * fx;
            float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
            if (len < 1e-5f)
                return;
            nx /= len;
            ny /= len;
            nz /= len;
            float ox = nx * halfThick, oy = ny * halfThick, oz = nz * halfThick;
            float a0x = ax - ox, a0y = ay - oy, a0z = az - oz;
            float b0x = bx - ox, b0y = by - oy, b0z = bz - oz;
            float c0x = cxp - ox, c0y = cy - oy, c0z = cz - oz;
            float d0x = dx - ox, d0y = dy - oy, d0z = dz - oz;
            float a1x = ax + ox, a1y = ay + oy, a1z = az + oz;
            float b1x = bx + ox, b1y = by + oy, b1z = bz + oz;
            float c1x = cxp + ox, c1y = cy + oy, c1z = cz + oz;
            float d1x = dx + ox, d1y = dy + oy, d1z = dz + oz;
            Gl.glBegin(Gl.GL_QUADS);
            EmitBeamFace(a0x, a0y, a0z, b0x, b0y, b0z, c0x, c0y, c0z, d0x, d0y, d0z);
            EmitBeamFace(a1x, a1y, a1z, d1x, d1y, d1z, c1x, c1y, c1z, b1x, b1y, b1z);
            EmitBeamFace(a0x, a0y, a0z, b0x, b0y, b0z, b1x, b1y, b1z, a1x, a1y, a1z);
            EmitBeamFace(b0x, b0y, b0z, c0x, c0y, c0z, c1x, c1y, c1z, b1x, b1y, b1z);
            EmitBeamFace(c0x, c0y, c0z, d0x, d0y, d0z, d1x, d1y, d1z, c1x, c1y, c1z);
            EmitBeamFace(d0x, d0y, d0z, a0x, a0y, a0z, a1x, a1y, a1z, d1x, d1y, d1z);
            Gl.glEnd();
        }

        private static void EmitBeamFace(float x0, float y0, float z0, float x1, float y1, float z1, float x2, float y2, float z2, float x3, float y3, float z3)
        {
            NormalFromTriangle(x0, y0, z0, x1, y1, z1, x2, y2, z2);
            Gl.glVertex3f(x0, y0, z0);
            Gl.glVertex3f(x1, y1, z1);
            Gl.glVertex3f(x2, y2, z2);
            Gl.glVertex3f(x3, y3, z3);
        }

        private static void EmitSlopedRail(float x0, float y0, float z0, float x1, float y1, float z1, float px, float pz, float w, float h)
        {
            float b0ax = x0 + px * w, b0az = z0 + pz * w;
            float b0bx = x0 - px * w, b0bz = z0 - pz * w;
            float b1ax = x1 + px * w, b1az = z1 + pz * w;
            float b1bx = x1 - px * w, b1bz = z1 - pz * w;
            float t0 = y0 + h;
            float t1 = y1 + h;
            NormalFromTriangle(b0ax, y0, b0az, b1ax, y1, b1az, b1ax, t1, b1az);
            Gl.glVertex3f(b0ax, y0, b0az);
            Gl.glVertex3f(b1ax, y1, b1az);
            Gl.glVertex3f(b1ax, t1, b1az);
            Gl.glVertex3f(b0ax, t0, b0az);
            NormalFromTriangle(b0bx, y0, b0bz, b0bx, t0, b0bz, b1bx, t1, b1bz);
            Gl.glVertex3f(b0bx, y0, b0bz);
            Gl.glVertex3f(b0bx, t0, b0bz);
            Gl.glVertex3f(b1bx, t1, b1bz);
            Gl.glVertex3f(b1bx, y1, b1bz);
            NormalFromTriangle(b0ax, y0, b0az, b0ax, t0, b0az, b0bx, t0, b0bz);
            Gl.glVertex3f(b0ax, y0, b0az);
            Gl.glVertex3f(b0ax, t0, b0az);
            Gl.glVertex3f(b0bx, t0, b0bz);
            Gl.glVertex3f(b0bx, y0, b0bz);
            NormalFromTriangle(b1ax, y1, b1az, b1bx, y1, b1bz, b1bx, t1, b1bz);
            Gl.glVertex3f(b1ax, y1, b1az);
            Gl.glVertex3f(b1bx, y1, b1bz);
            Gl.glVertex3f(b1bx, t1, b1bz);
            Gl.glVertex3f(b1ax, t1, b1az);
            NormalFromTriangle(b0ax, t0, b0az, b1ax, t1, b1az, b1bx, t1, b1bz);
            Gl.glVertex3f(b0ax, t0, b0az);
            Gl.glVertex3f(b1ax, t1, b1az);
            Gl.glVertex3f(b1bx, t1, b1bz);
            Gl.glVertex3f(b0bx, t0, b0bz);
        }
    }
}