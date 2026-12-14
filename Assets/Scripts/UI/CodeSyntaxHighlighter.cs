using System.Text.RegularExpressions;

namespace OopLab
{
    /// <summary>One lexical pass prevents markup inserted by one token from being parsed again.</summary>
    public static class CodeSyntaxHighlighter
    {
        private static readonly Regex Tokens = new Regex(
            "(?<comment>//[^\\r\\n]*)|(?<str>\"(?:\\\\.|[^\"\\\\])*\")|(?<keyword>\\b(?:class|interface|abstract|public|private|protected|internal|int|string|void|new|return|virtual|override|var|try|catch|throw|get|set|sealed|null)\\b)|(?<number>\\b\\d+\\b)",
            RegexOptions.Compiled);
        public static string Format(string code)
        {
            // Legacy uGUI parses only supported tags; escape angle brackets with visually equivalent glyphs.
            return Tokens.Replace((code ?? "").Replace("<", "\u2039").Replace(">", "\u203a"), m =>
            {
                string color = m.Groups["comment"].Success ? "7D9C83" : m.Groups["str"].Success ? "E6BD82" :
                    m.Groups["keyword"].Success ? "76C9FF" : "FFCF70";
                return "<color=#" + color + ">" + m.Value + "</color>";
            });
        }
    }
}
