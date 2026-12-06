# Pangu.cs

[![NuGet](https://img.shields.io/nuget/v/PanguSpacing?logo=nuget&label=NuGet&color=%23004880)](https://www.nuget.org/packages/PanguSpacing)
[![GitHub](https://img.shields.io/nuget/vpre/PanguSpacing?logo=github&label=GitHub&color=%23181717)](https://github.com/otomad/pangu.cs)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)][license-url]

[license-url]: http://opensource.org/licenses/MIT

Paranoid text spacing for good readability, to automatically insert whitespace between CJK (Chinese, Japanese, Korean) and half-width characters (alphabetical letters, numerical digits and symbols).

## Supported Frameworks

This library multi-targets the following frameworks:

- .NET Standard 2.0
- .NET 7.0
- .NET 8.0
- .NET 9.0
- .NET 10.0

## Usage

### Basic Usage

```csharp
using PanguSpacing;

string newText = Pangu.Spacing("當你凝視著bug，bug也凝視著你");
Console.WriteLine(newText); // "當你凝視著 bug，bug 也凝視著你"
```

### Extension Methods

When you import the `PanguSpacing.Extensions` namespace, extension methods are added so that you can call
`SpacingText()` directly on a `string` instead of using the static method:

```csharp
using PanguSpacing.Extensions;

string newText = "與PM戰鬥的人，應當小心自己不要成為PM".SpacingText();
Console.WriteLine(newText); // "與 PM 戰鬥的人，應當小心自己不要成為 PM"
```

### Spacing a Byte Stream

Besides passing a string directly, you can also pass a `byte[]` that holds the text of a file. The encoding is
detected automatically, and a new byte stream with the spaced text is returned:

```csharp
byte[] bytes = File.ReadAllBytes("example.txt");
byte[] spacedBytes = Pangu.Spacing(bytes);
File.WriteAllBytes("example-spaced.txt", spacedBytes);
```

This overload throws a `FormatException` if the byte stream is not a text file.

### Modifying the Original Variable

There is also an overload that modifies the reference of the original string variable in place via `ref`:

```csharp
string text = "不能信任那些Terminal或Editor用白底的人";
Pangu.Spacing(ref text);
Console.WriteLine(text); // "不能信任那些 Terminal 或 Editor 用白底的人"
```

## Configuration

### Punctuation Space

By default, a punctuation space character (U+2008) is used that is narrower than THE SPACE character (U+0020) itself,
to avoid making the space look too wide.

If you do not like it, you can manually change it back to THE SPACE character itself, like this:

```csharp
Pangu.puncsp = " ";
```

## Performance

For targets .NET 7.0 and above, the regular expressions are compiled at build time using the `[GeneratedRegex()]`
source generator, which produces faster regular expression code.

For .NET Standard 2.0, the library automatically falls back to `new Regex(pattern, RegexOptions.Compiled)` to create
the regular expressions at runtime.

## Localized Documentation

The XML documentation comments are localized into Simplified Chinese (`zh-Hans`) and Traditional Chinese (`zh-Hant`).
In Visual Studio, users with a matching UI language see the translated documentation when hovering over methods and
properties, instead of the original English comments.

## Update Logs

### 1.2.0

- Add .NET 7.0, .NET 8.0, .NET 9.0 and .NET 10.0 as targets (previously only .NET Standard 2.0 was supported).
- Adopt the `[GeneratedRegex()]` source generator to create higher-performance, compile-time regular expressions for
  targets .NET 7.0 and above. For .NET Standard 2.0, it automatically falls back to
  `new Regex(pattern, RegexOptions.Compiled)` to create the regular expressions at runtime.
- In addition to accepting a string directly, `Pangu.Spacing()` now has two more overloads: one accepts a `byte[]` text
  byte stream, and the other modifies the reference of the original string variable in place via
  `void Pangu.Spacing(ref text)`.
- Add the `PanguSpacing.Extensions` namespace. Once this namespace is imported, extension methods are added so that you
  can use `string.SpacingText()` to do what the static method does.
- Add multilingual XML documentation comments, so that Simplified Chinese and Traditional Chinese users can see the
  translated documentation when hovering over methods and variables in their own Visual Studio, instead of the original
  English documentation.

### 1.1.6

- Supports fullwidth quotation marks (Unicode standard variation sequences).
- Exclude midline horizontal ellipsis from mathematical operators.

### 1.1.5

- Supports Mathematical Operators related Unicode blocks.

## License

pangu.cs is available under the [MIT License][license-url]. See the LICENSE file for more info.

## References
- [pangu.js](https://github.com/vinta/pangu.js) (JavaScript)
- [pangu.cs](https://github.com/Roger-WIN/pangu.cs) (C#, archived)
- [pangu.net](https://github.com/davidxuang/Pangu.NET) (C#, obsoleted)
- [pangu.go](https://github.com/vinta/pangu) (Go)
- [pangu.java](https://github.com/vinta/pangu.java) (Java)
- [pangu.py](https://github.com/vinta/pangu.py) (Python)
- [pangu.dart](https://github.com/SemonCat/pangu.dart)(Dart)
- [pangu.space](https://github.com/vinta/pangu.space) (Web API)
- [pangu.clj](https://github.com/coldnew/pangu.clj) (Clojure)
- [pangu.dart](https://github.com/SemonCat/pangu.dart) (Dart)
- [pangu.ex](https://github.com/cataska/pangu.ex) (Elixir)
- [pangu.objective-c](https://github.com/Cee/pangu.objective-c) (Objective-C)
- [pangu.php](https://github.com/Kunr/pangu.php) (PHP)
- [pangu.rb](https://github.com/dlackty/pangu.rb) (Ruby)
- [pangu.rs](https://github.com/airt/pangu.rs) (Rust)
- [pangu.swift](https://github.com/X140Yu/pangu.Swift) (Swift)
- [pangu.skill](https://github.com/shihyuho/pangu.skill) (Agent skill)
