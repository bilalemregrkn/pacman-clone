using UnityEngine;

namespace CMP.Scripts.Helper
{
    public static class MapTextureGenerator
    {
        private static Texture2D _cached;

        public static Texture2D Generate(GridData gridData, MapVisualSettings settings)
        {
            if (_cached != null)
            {
                Object.Destroy(_cached);
                _cached = null;
            }

            var pixelsPerCell = Mathf.Max(1, settings.pixelsPerCell);
            var texWidth = gridData.Width * pixelsPerCell;
            var texHeight = gridData.Height * pixelsPerCell;

            var tex = new Texture2D(texWidth, texHeight, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Point
            };

            var pixels = new Color[texWidth * texHeight];
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = settings.backgroundColor;

            for (var y = 0; y < gridData.Height; y++)
            {
                for (var x = 0; x < gridData.Width; x++)
                {
                    switch (gridData.GetCellAt(x, y))
                    {
                        case CellType.Wall:
                            DrawWallCell(pixels, texWidth, gridData, settings, x, y);
                            break;
                        case CellType.AiGate:
                            DrawGateCell(pixels, texWidth, settings, x, y);
                            break;
                    }
                }
            }

            if (settings.drawOuterBorder)
                DrawOuterBorder(pixels, texWidth, texHeight, settings);

            tex.SetPixels(pixels);
            tex.Apply();

            _cached = tex;
            return tex;
        }

        private static void DrawWallCell(Color[] pixels, int texWidth, GridData data, MapVisualSettings settings, int cellX, int cellY)
        {
            var ppc = settings.pixelsPerCell;
            var baseX = cellX * ppc;
            var baseY = cellY * ppc;
            var t = Mathf.Clamp(settings.wallThickness, 1, ppc);

            if (!IsWall(data, cellX, cellY + 1)) DrawHorizontal(pixels, texWidth, baseX, baseY + ppc - t, ppc, t, settings.wallColor);
            if (!IsWall(data, cellX, cellY - 1)) DrawHorizontal(pixels, texWidth, baseX, baseY, ppc, t, settings.wallColor);
            if (!IsWall(data, cellX - 1, cellY)) DrawVertical(pixels, texWidth, pixels.Length / texWidth, baseX, baseY, t, ppc, settings.wallColor);
            if (!IsWall(data, cellX + 1, cellY)) DrawVertical(pixels, texWidth, pixels.Length / texWidth, baseX + ppc - t, baseY, t, ppc, settings.wallColor);
        }

        private static bool IsWall(GridData data, int x, int y)
        {
            if (x < 0 || y < 0 || x >= data.Width || y >= data.Height) return false;
            return data.GetCellAt(x, y) == CellType.Wall;
        }

        private static void DrawGateCell(Color[] pixels, int texWidth, MapVisualSettings settings, int cellX, int cellY)
        {
            var ppc = settings.pixelsPerCell;
            var baseX = cellX * ppc;
            var baseY = cellY * ppc;
            var t = Mathf.Clamp(settings.gateThickness, 1, ppc);
            var midY = baseY + ppc / 2 - t / 2;
            DrawHorizontal(pixels, texWidth, baseX, midY, ppc, t, settings.gateColor);
        }

        private static void DrawOuterBorder(Color[] pixels, int texWidth, int texHeight, MapVisualSettings settings)
        {
            var t = Mathf.Clamp(settings.outerBorderThickness, 1, Mathf.Min(texWidth, texHeight));
            DrawHorizontal(pixels, texWidth, 0, 0, texWidth, t, settings.outerBorderColor);
            DrawHorizontal(pixels, texWidth, 0, texHeight - t, texWidth, t, settings.outerBorderColor);
            DrawVertical(pixels, texWidth, texHeight, 0, 0, t, texHeight, settings.outerBorderColor);
            DrawVertical(pixels, texWidth, texHeight, texWidth - t, 0, t, texHeight, settings.outerBorderColor);
        }

        private static void DrawHorizontal(Color[] pixels, int texWidth, int startX, int startY, int length, int thickness, Color c)
        {
            var texHeight = pixels.Length / texWidth;
            for (var y = 0; y < thickness; y++)
            {
                var py = startY + y;
                if (py < 0 || py >= texHeight) continue;
                for (var x = 0; x < length; x++)
                {
                    var px = startX + x;
                    if (px < 0 || px >= texWidth) continue;
                    pixels[py * texWidth + px] = c;
                }
            }
        }

        private static void DrawVertical(Color[] pixels, int texWidth, int texHeight, int startX, int startY, int thickness, int length, Color c)
        {
            for (var x = 0; x < thickness; x++)
            {
                var px = startX + x;
                if (px < 0 || px >= texWidth) continue;
                for (var y = 0; y < length; y++)
                {
                    var py = startY + y;
                    if (py < 0 || py >= texHeight) continue;
                    pixels[py * texWidth + px] = c;
                }
            }
        }
    }
}
