using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CarInforMation.Design
{
    public static class FontManager
    {
        private static readonly PrivateFontCollection pfc = new();
        private static readonly Dictionary<FontType, FontFamily> loadedFonts = new();

        [DllImport("gdi32.dll")]
        private static extern IntPtr AddFontMemResourceEx(
            IntPtr pbFont,
            uint cbFont,
            IntPtr pdv,
            [In] ref uint pcFonts);

        public static Font GetFont(FontType type, float size)
        {
            if (!loadedFonts.ContainsKey(type))
                loadedFonts[type] = LoadFont(type);

            return new Font(loadedFonts[type], size);
        }

        private static FontFamily LoadFont(FontType type)
        {
            byte[] fontData = type switch
            {
                FontType.Light => Properties.Resources.Vazir_light,
                FontType.Regular => Properties.Resources.Vazir_Thin,
                FontType.Medium => Properties.Resources.Vazir_medium,
                FontType.Bold => Properties.Resources.Vazir_Bold,
                _ => Properties.Resources.Vazir_Thin
            };

            IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);

            try
            {
                Marshal.Copy(fontData, 0, fontPtr, fontData.Length);

                uint dummy = 0;
                AddFontMemResourceEx(
                    fontPtr,
                    (uint)fontData.Length,
                    IntPtr.Zero,
                    ref dummy);

                pfc.AddMemoryFont(fontPtr, fontData.Length);

                return pfc.Families[pfc.Families.Length - 1];
            }
            finally
            {
                Marshal.FreeCoTaskMem(fontPtr);
            }
        }
    }
}
