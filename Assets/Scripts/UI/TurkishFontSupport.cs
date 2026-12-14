using System;
using UnityEngine;

namespace OopLab
{
    /// <summary>All generated UI and world text share Unity's bundled dynamic Latin font.</summary>
    public static class TurkishFontSupport
    {
        public const string RequiredCharacters = "çÇğĞıİöÖşŞüÜ";
        public static Font DefaultFont()
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (!SupportsTurkish(font)) throw new InvalidOperationException("Türkçe karakterleri destekleyen bir UI yazı tipi gerekli.");
            return font;
        }
        public static bool SupportsTurkish(Font font)
        {
            if (font == null) return false;
            if (font.dynamic) font.RequestCharactersInTexture(RequiredCharacters, 24, FontStyle.Normal);
            foreach (char c in RequiredCharacters) if (!font.HasCharacter(c)) return false;
            return true;
        }
    }
}
