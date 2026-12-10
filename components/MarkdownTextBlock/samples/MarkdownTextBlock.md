---
title: MarkdownTextBlock
author: nerocui
description: A control for displaying markdown natively.
keywords: MarkdownTextBlock, Control, Layout
dev_langs:
  - csharp
category: Controls
subcategory: StatusAndInfo
experimental: true
discussion-id: 0
issue-id: 0
icon: Assets/MarkdownTextBlock.png
---

<!-- To know about all the available Markdown syntax, Check out https://docs.microsoft.com/contribute/markdown-reference -->
<!-- Ensure you remove all comments before submission, to ensure that there are no formatting issues when displaying this page.  -->
<!-- It is recommended to check how the Documentation will look in the sample app, before Merging a PR -->
<!-- **Note:** All links to other docs.microsoft.com pages should be relative without locale, i.e. for the one above would be /contribute/markdown-reference -->
<!-- Included images should be optimized for size and not include any Intellectual Property references. -->

<!-- Be sure to update the discussion/issue numbers above with your Labs discussion/issue id numbers in order for UI links to them from the sample app to work. -->

# MarkdownTextBlock

MarkdownTextBlock is a evolution of the existing MarkdownTextBlock in the community toolkit. This new implementation uses the popular [Markdig](https://github.com/xoofx/markdig) library for parsing. This solves some long standing bugs and feature gaps in our existing implementation.

## Feature Showcase
See all the markdown features and syntax supported by the control:

> [!Sample MarkdownTextBlockExampleSample]

## Interactive Live Editor
Try typing markdown and see it rendered in real-time:

> [!Sample MarkdownTextBlockLiveEditorSample]

## Fenced code syntax highlighting

Set `MarkdownConfig.UseCodeSyntaxHighlighting` to `true` to apply native syntax colors to supported fenced languages, such as C#, JavaScript, Python, SQL, JSON and XAML. The colors follow the code block theme. Unknown and unlabelled languages still display as plain text.

    markdownTextBlock.Config = new MarkdownConfig { UseCodeSyntaxHighlighting = true };

## Custom theme sample
Try different styling options for all markdown elements with a custom theme:

> [!Sample MarkdownTextBlockCustomThemeSample]

## Theme resources
The properties of `MarkdownThemes` are dependency properties, so they support bindings and theme resources. The brushes that are not set explicitly default to the theme resources of the control, so they follow the light and dark themes of the app. The control renders its content again when any of the properties changes, or when its theme changes:

> [!Sample MarkdownTextBlockThemeResourceSample]