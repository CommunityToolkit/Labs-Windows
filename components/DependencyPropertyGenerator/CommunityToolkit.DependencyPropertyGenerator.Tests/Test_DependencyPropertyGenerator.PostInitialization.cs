// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CommunityToolkit.GeneratedDependencyProperty.Tests.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CommunityToolkit.GeneratedDependencyProperty.Tests;

partial class Test_DependencyPropertyGenerator
{
    [TestMethod]
    [DataRow("EmbeddedAttribute")]
    [DataRow("GeneratedDependencyProperty")]
    [DataRow("GeneratedDependencyPropertyAttribute")]
    public void SingleProperty_String_WithNoCaching_PostInitializationSources(string typeName)
    {
        const string source = """
            using Windows.UI.Xaml;
            using CommunityToolkit.WinUI;

            namespace MyNamespace;

            public partial class MyControl : DependencyObject
            {
                [GeneratedDependencyProperty]
                public partial string? Name { get; set; }
            }
            """;

        string fileName = $"{typeName}.g.cs";
        string sourceText;

        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(fileName)!)
        using (StreamReader reader = new(stream))
        {
            sourceText = reader.ReadToEnd();
        }

        string updatedSourceText = sourceText
            .Replace("<GENERATOR_NAME>", "CommunityToolkit.WinUI.DependencyPropertyGenerator")
            .Replace("<ASSEMBLY_VERSION>", typeof(DependencyPropertyGenerator).Assembly.GetName().Version!.ToString());

        CSharpGeneratorTest<DependencyPropertyGenerator>.VerifySources(source, (fileName, updatedSourceText), languageVersion: LanguageVersion.CSharp13);
    }

    [TestMethod]
    [DataRow(false, false)]
    [DataRow(true, false)]
    [DataRow(false, true)]
    [DataRow(true, true)]
    public void EmbeddedMode_GeneratedTypesAreAnnotatedWithEmbeddedAttribute(bool attributeMode, bool helperMode)
    {
        List<string> symbols = [];

        if (attributeMode)
        {
            symbols.Add("GENERATED_DEPENDENCY_PROPERTY_ATTRIBUTE_EMBEDDED_MODE");
        }

        if (helperMode)
        {
            symbols.Add("GENERATED_DEPENDENCY_PROPERTY_EMBEDDED_MODE");
        }

        Compilation compilation = XamlFrameworkTest.RunGenerator(
            "class C { }",
            XamlFrameworkTest.CreateFrameworkReference("Framework", isInterface: false),
            preprocessorSymbols: [.. symbols]);

        XamlFrameworkTest.AssertEmits(compilation);

        INamedTypeSymbol? embeddedAttribute = compilation.GetTypeByMetadataName("Microsoft.CodeAnalysis.EmbeddedAttribute");
        INamedTypeSymbol? generatedDependencyPropertyAttribute = compilation.GetTypeByMetadataName("CommunityToolkit.WinUI.GeneratedDependencyPropertyAttribute");
        INamedTypeSymbol? generatedDependencyProperty = compilation.GetTypeByMetadataName("CommunityToolkit.WinUI.GeneratedDependencyProperty");

        // The '[Embedded]' type is only emitted when at least one embedded type is enabled
        Assert.AreEqual(attributeMode || helperMode, embeddedAttribute is not null);
        Assert.AreEqual(attributeMode, generatedDependencyPropertyAttribute is not null);
        Assert.AreEqual(helperMode, generatedDependencyProperty is not null);

        foreach (INamedTypeSymbol? type in new[] { generatedDependencyPropertyAttribute, generatedDependencyProperty })
        {
            if (type is not null)
            {
                Assert.IsTrue(type.GetAttributes().Any(attribute => SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, embeddedAttribute)));
            }
        }
    }

    [TestMethod]
    public void EmbeddedMode_EmbeddedTypesFromInternalsVisibleToAssembly_DoNotConflict()
    {
        PortableExecutableReference frameworkReference = XamlFrameworkTest.CreateFrameworkReference("Framework", isInterface: false);

        const string librarySource = """
            using System.Runtime.CompilerServices;
            using CommunityToolkit.WinUI;
            using Microsoft.UI.Xaml;

            [assembly: InternalsVisibleTo("App")]

            namespace Library;

            public partial class LibraryControl : DependencyObject
            {
                [GeneratedDependencyProperty]
                public partial int Value { get; set; }
            }
            """;

        Compilation libraryCompilation = XamlFrameworkTest.RunGenerator(librarySource, frameworkReference, assemblyName: "Library");

        using MemoryStream stream = new();

        Assert.IsTrue(libraryCompilation.Emit(stream).Success);

        const string appSource = """
            using CommunityToolkit.WinUI;
            using Microsoft.UI.Xaml;

            namespace App;

            public partial class AppControl : DependencyObject
            {
                [GeneratedDependencyProperty(DefaultValue = GeneratedDependencyProperty.UnsetValue)]
                public partial int Value { get; set; }
            }
            """;

        Compilation appCompilation = XamlFrameworkTest.RunGenerator(
            appSource,
            frameworkReference,
            additionalReferences: [MetadataReference.CreateFromImage(stream.ToArray())]);

        // Embedded types in a referenced assembly (with internals visible) must be ignored, not conflict with the local ones
        string[] conflicts = [.. appCompilation.GetDiagnostics().Where(static diagnostic => diagnostic.Id is "CS0436" or "CS0433").Select(static diagnostic => diagnostic.ToString())];

        Assert.AreEqual(0, conflicts.Length, string.Join(Environment.NewLine, conflicts));

        XamlFrameworkTest.AssertEmits(appCompilation);
    }

    [TestMethod]
    public void EmbeddedMode_EmbeddedAttributeMergesWithOtherDeclarations()
    {
        // Another generator (eg. PolySharp) can emit its own partial declaration of the same type
        const string source = """
            namespace Microsoft.CodeAnalysis
            {
                [global::System.AttributeUsage(global::System.AttributeTargets.All)]
                [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
                internal sealed partial class EmbeddedAttribute : global::System.Attribute { }
            }
            """;

        Compilation compilation = XamlFrameworkTest.RunGenerator(source, XamlFrameworkTest.CreateFrameworkReference("Framework", isInterface: false));

        XamlFrameworkTest.AssertEmits(compilation);
    }
}
