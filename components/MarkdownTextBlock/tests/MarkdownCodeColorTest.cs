// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using CommunityToolkit.WinUI.Controls.TextElements;

namespace MarkdownTextBlockTests;

[TestClass]
public class MarkdownCodeColorTest
{
    [TestMethod]
    [DataRow("x--; return 42; // comment", "csharp", "return,42,// comment")]
    [DataRow("return 6 // 2 # comment", "python", "return,6,2,# comment")]
    [DataRow("select 1; -- comment", "sql", "select,1,-- comment")]
    [DataRow("class 42", "unknown", "")]
    [DataRow("", "csharp", "")]
    public void TokenizePreservesEveryCharacter(string line, string language, string colored)
    {
        int offset = 0;
        var highlighted = new System.Collections.Generic.List<string>();
        foreach (var token in MarkdownCodeColor.Tokenize(line, language))
        {
            Assert.AreEqual(offset, token.Start);
            Assert.IsTrue(token.Length > 0);
            if (token.Color != CodeColor.Plain)
            {
                highlighted.Add(line.Substring(token.Start, token.Length));
            }

            offset += token.Length;
        }

        Assert.AreEqual(line.Length, offset);
        Assert.AreEqual(colored, string.Join(",", highlighted));
    }
}
