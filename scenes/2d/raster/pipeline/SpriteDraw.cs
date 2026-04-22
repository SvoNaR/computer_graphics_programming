using System;
using Tao.OpenGl;

namespace project_PRI122_Smirnov
{
    public static class SpriteDraw
    {
        public static void DrawBottomCenter(
            int textureId,
            float anchorSceneX,
            float anchorSceneY,
            float halfWScene,
            float halfHScene,
            bool flipU,
            float scaleX,
            float scaleY,
            float offsetX,
            float offsetY)
        {
            if (textureId < 0)
                return;
            float hw = halfWScene * scaleX;
            float hh = halfHScene * scaleY;
            float cx = offsetX + anchorSceneX * scaleX;
            float cy = offsetY + (anchorSceneY - halfHScene) * scaleY;
            cx = (float)Math.Round(cx);
            cy = (float)Math.Round(cy);
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, textureId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_NEAREST);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_NEAREST);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(1f, 1f, 1f, 1f);
            float u0 = flipU ? 1f : 0f;
            float u1 = flipU ? 0f : 1f;
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, cy, 0f);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(u0, 0f);
            Gl.glVertex2f(-hw, -hh);
            Gl.glTexCoord2f(u1, 0f);
            Gl.glVertex2f(hw, -hh);
            Gl.glTexCoord2f(u1, 1f);
            Gl.glVertex2f(hw, hh);
            Gl.glTexCoord2f(u0, 1f);
            Gl.glVertex2f(-hw, hh);
            Gl.glEnd();
            Gl.glPopMatrix();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
        }

        public static void DrawCenter(
            int textureId,
            float cxScene,
            float cyScene,
            float halfWScene,
            float halfHScene,
            bool flipU,
            float scaleX,
            float scaleY,
            float offsetX,
            float offsetY)
        {
            if (textureId < 0)
                return;
            float hw = halfWScene * scaleX;
            float hh = halfHScene * scaleY;
            float cx = offsetX + cxScene * scaleX;
            float cy = offsetY + cyScene * scaleY;
            cx = (float)Math.Round(cx);
            cy = (float)Math.Round(cy);
            Gl.glEnable(Gl.GL_TEXTURE_2D);
            Gl.glBindTexture(Gl.GL_TEXTURE_2D, textureId);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MIN_FILTER, Gl.GL_NEAREST);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_MAG_FILTER, Gl.GL_NEAREST);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_S, Gl.GL_CLAMP);
            Gl.glTexParameteri(Gl.GL_TEXTURE_2D, Gl.GL_TEXTURE_WRAP_T, Gl.GL_CLAMP);
            Gl.glEnable(Gl.GL_BLEND);
            Gl.glBlendFunc(Gl.GL_SRC_ALPHA, Gl.GL_ONE_MINUS_SRC_ALPHA);
            Gl.glColor4f(1f, 1f, 1f, 1f);
            float u0 = flipU ? 1f : 0f;
            float u1 = flipU ? 0f : 1f;
            Gl.glPushMatrix();
            Gl.glTranslatef(cx, cy, 0f);
            Gl.glBegin(Gl.GL_QUADS);
            Gl.glTexCoord2f(u0, 0f);
            Gl.glVertex2f(-hw, -hh);
            Gl.glTexCoord2f(u1, 0f);
            Gl.glVertex2f(hw, -hh);
            Gl.glTexCoord2f(u1, 1f);
            Gl.glVertex2f(hw, hh);
            Gl.glTexCoord2f(u0, 1f);
            Gl.glVertex2f(-hw, hh);
            Gl.glEnd();
            Gl.glPopMatrix();
            Gl.glDisable(Gl.GL_BLEND);
            Gl.glDisable(Gl.GL_TEXTURE_2D);
        }
    }
}
