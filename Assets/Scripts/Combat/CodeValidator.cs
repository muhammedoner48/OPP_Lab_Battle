using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace OopLab
{
    /// <summary>Bounded lexical validation of C# fragments; submitted text is never executed.</summary>
    public static class CodeValidator
    {
        public const int MaxCodeLength = 2000;
        private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(50);
        private static readonly Regex Lexer = new Regex(
            @"/\*[\s\S]*?\*/|""(?:\\.|[^""\\])*""|@?[\p{L}_][\p{L}\p{N}_]*|\d+(?:\.\d+)?[mMdDfF]?|\+\+|--|\+=|-=|\*=|/=|%=|==|!=|<=|>=|=>|&&|\|\||[{}()\[\];:.,=+*/<>!?%&\-]",
            RegexOptions.CultureInvariant, Timeout);
        private static readonly Dictionary<string, Regex> Cache = new Dictionary<string, Regex>();
        public static bool TryNormalize(string code, out string normalized)
        {
            normalized = "";
            if (string.IsNullOrWhiteSpace(code) || code.Length > MaxCodeLength) return false;
            var tokens = new List<string>(); int end = 0;
            try
            {
                code = code.Normalize(NormalizationForm.FormC);
                foreach (Match match in Lexer.Matches(code))
                {
                    if (match.Value.StartsWith("\"") && (match.Value.IndexOf('\r') >= 0 || match.Value.IndexOf('\n') >= 0)) return false;
                    for (int i = end; i < match.Index; i++) if (!char.IsWhiteSpace(code[i])) return false;
                    end = match.Index + match.Length;
                    if (!match.Value.StartsWith("/*", StringComparison.Ordinal)) tokens.Add(match.Value);
                }
                for (int i = end; i < code.Length; i++) if (!char.IsWhiteSpace(code[i])) return false;
            }
            catch (RegexMatchTimeoutException) { return false; }
            catch (ArgumentException) { return false; }
            normalized = string.Join(" ", tokens); return tokens.Count > 0;
        }
        public static string ExactPattern(string example)
        {
            if (!TryNormalize(example, out string normalized)) throw new ArgumentException("Geçersiz örnek kod.");
            return Regex.Escape(normalized);
        }
        private static Regex Compile(string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern) || pattern.Length > 4000) return null;
            if (Cache.TryGetValue(pattern, out Regex result)) return result;
            try { result = new Regex(@"\A(?:" + pattern + @")\z", RegexOptions.CultureInvariant, Timeout); }
            catch (ArgumentException) { return null; }
            if (Cache.Count >= 256) Cache.Clear();
            Cache[pattern] = result; return result;
        }
        public static bool ArePatternsValid(string[] patterns)
        {
            if (patterns == null || patterns.Length == 0 || patterns.Length > 32) return false;
            foreach (string pattern in patterns) if (Compile(pattern) == null) return false;
            return true;
        }
        public static bool Validate(CodingQuestionSO question, string code)
        {
            if (question == null || !question.IsValid || string.IsNullOrWhiteSpace(code) || code.Length > MaxCodeLength)
                return false;
            if (question.Kind == QuestionKind.Output)
            {
                string actual = code.Trim().Replace("\r\n", "\n");
                foreach (string output in question.AcceptedExamples)
                    if (string.Equals(actual, output, StringComparison.Ordinal)) return true;
                return false;
            }
            if (question.Kind == QuestionKind.Complete)
            {
                code = code.Trim();
                if (code.EndsWith(";") && question.CodeSnippet?.Contains("___;") == true)
                    code = code.Substring(0, code.Length - 1);
            }
            if (!TryNormalize(code, out string normalized)) return false;
            foreach (string pattern in question.ValidationPatterns)
            {
                var regex = Compile(pattern);
                try { if (regex != null && regex.IsMatch(normalized)) return true; }
                catch (RegexMatchTimeoutException) { return false; }
            }
            return false;
        }
    }
}
