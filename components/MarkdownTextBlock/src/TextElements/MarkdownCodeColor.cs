// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CommunityToolkit.WinUI.Controls.TextElements;

internal enum CodeColor { Plain, Comment, String, Number, Keyword, Tag }
internal readonly record struct CodeToken(int Start, int Length, CodeColor Color);

internal static class MarkdownCodeColor
{
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "abstract", "and", "as", "async", "await", "base", "bool", "boolean", "break", "byte",
        "case", "catch", "char", "class", "const", "continue", "def", "default", "del", "do",
        "double", "elif", "else", "enum", "except", "export", "extends", "false", "final",
        "finally", "float", "fn", "for", "foreach", "from", "func", "function", "if", "implements",
        "import", "in", "int", "interface", "internal", "is", "let", "long", "match", "mod",
        "namespace", "new", "None", "not", "null", "object", "or", "override", "package",
        "pass", "private", "protected", "public", "raise", "readonly", "record", "return",
        "self", "short", "static", "string", "struct", "super", "switch", "this", "throw",
        "trait", "true", "try", "type", "typeof", "undefined", "unsafe", "use", "using", "var",
        "virtual", "void", "while", "with", "yield", "True", "False", "SELECT", "FROM", "WHERE",
        "INSERT", "UPDATE", "DELETE", "CREATE", "TABLE", "NULL", "JOIN", "ON", "AS", "ORDER",
        "GROUP", "BY", "HAVING", "VALUES", "INTO", "AND", "OR", "NOT"
    };

    private static readonly HashSet<string> SlashLanguages = new(StringComparer.OrdinalIgnoreCase)
    { "cs", "csharp", "c", "cpp", "c++", "java", "js", "javascript", "ts", "typescript", "tsx", "jsx", "go", "rust", "rs", "swift", "kotlin", "kt", "css", "php" };
    private static readonly HashSet<string> HashLanguages = new(StringComparer.OrdinalIgnoreCase)
    { "py", "python", "bash", "sh", "shell", "ps1", "powershell", "yaml", "yml", "toml", "rb", "ruby" };

    private const RegexOptions LexerOptions = RegexOptions.CultureInvariant | RegexOptions.NonBacktracking;
    private static Regex CreateLexer(string? comment = null) => new(
        """(?<literal>"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|`(?:\\.|[^`\\])*`)|""" +
        (comment is null ? "" : "(?<comment>" + comment + ")|") +
        """(?<number>\b(?:0[xX][\dA-Fa-f]+|\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)\b)|(?<word>[\p{L}_][\p{L}\p{N}_]*)""",
        LexerOptions);

    private static readonly Regex SlashLexer = CreateLexer("""//.*|/\*.*?(?:\*/|$)""");
    private static readonly Regex CssLexer = CreateLexer("""/\*.*?(?:\*/|$)""");
    private static readonly Regex PhpLexer = CreateLexer("""//.*|/\*.*?(?:\*/|$)|\#.*""");
    private static readonly Regex HashLexer = CreateLexer("""\#.*""");
    private static readonly Regex SqlLexer = CreateLexer("""--.*|/\*.*?(?:\*/|$)""");
    private static readonly Regex JsonLexer = CreateLexer();
    private static readonly Regex MarkupLexer = new(
        """(?<literal>"[^"]*"|'[^']*')|(?<tag></?[a-zA-Z_:][\w:.-]*|/?>)|(?<comment><!--.*?(?:-->|$))""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    internal static IEnumerable<CodeToken> Tokenize(string line, string? language)
    {
        if (line.Length == 0) yield break;
        bool slash = SlashLanguages.Contains(language ?? "");
        bool hash = HashLanguages.Contains(language ?? "");
        bool sql = string.Equals(language, "sql", StringComparison.OrdinalIgnoreCase);
        bool markup = (language ?? "").ToLowerInvariant() is "html" or "xml" or "xaml" or "svg";
        bool json = string.Equals(language, "json", StringComparison.OrdinalIgnoreCase);
        if (!(slash || hash || sql || markup || json) || line.Length > 16384)
        {
            yield return new CodeToken(0, line.Length, CodeColor.Plain);
            yield break;
        }

        int index = 0;
        var lexer = markup ? MarkupLexer : sql ? SqlLexer : hash ? HashLexer
            : json ? JsonLexer : string.Equals(language, "css", StringComparison.OrdinalIgnoreCase) ? CssLexer
            : string.Equals(language, "php", StringComparison.OrdinalIgnoreCase) ? PhpLexer : SlashLexer;
        foreach (Match match in lexer.Matches(line))
        {
            CodeColor color = match.Groups["literal"].Success ? CodeColor.String
                : match.Groups["tag"].Success ? CodeColor.Tag
                : match.Groups["number"].Success ? CodeColor.Number
                : match.Groups["word"].Success && (json ? match.Value is "true" or "false" or "null"
                    : Keywords.Contains(sql ? match.Value.ToUpperInvariant() : match.Value)) ? CodeColor.Keyword
                : match.Groups["comment"].Success ? CodeColor.Comment : CodeColor.Plain;
            if (color == CodeColor.Plain) continue;
            if (match.Index > index) yield return new CodeToken(index, match.Index - index, CodeColor.Plain);
            yield return new CodeToken(match.Index, match.Length, color);
            index = match.Index + match.Length;
        }
        if (index < line.Length) yield return new CodeToken(index, line.Length - index, CodeColor.Plain);
    }
}
