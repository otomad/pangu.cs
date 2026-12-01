using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

namespace PanguSpacing;

/// <summary>
/// Automatically insert white spaces between all CJK characters and halfwidth letters,
/// numbers, and symbols in the text, making the text look beautiful and attractive.
/// </summary>
/// <remarks>
/// Sinologists refer to this space as the "Spacing of Pangu" because it splits the chaos
/// between fullwidth and halfwidth characters.
/// </remarks>
/// <see href="https://github.com/vinta/pangu.js/blob/master/src/shared/core.js">Convert from js to cs.</see>
public static partial class Pangu {
	/// <summary>
	/// Unicode <b>Punctuation Space</b>
	/// </summary>
	/// <remarks>
	/// Space equal to narrow punctuation of a front.
	/// </remarks>
	public const char PUNCSP = '\u2008';

	/// <remarks>
	/// <para>By default, a punctuation space character (U+2008) is used that is narrower than THE SPACE character (U+0020) itself,
	/// to avoid making the space look too wide.</para>
	/// <para>If you don't like it, you can manually restore it to THE SPACE character itself, like this:</para>
	/// <code>
	/// Pangu.puncsp = " ";
	/// </code>
	/// </remarks>
	[SuppressMessage("Style", "IDE1006")]
	public static char puncsp { get; set; } = PUNCSP;

	private static string ConvertToFullwidth(string symbols) => symbols
		.Replace('~', '～')
		.Replace('!', '！')
		.Replace(';', '；')
		.Replace(':', '：')
		.Replace(',', '，')
		.Replace('.', '。')
		.Replace('?', '？');

	/// <summary>
	/// Spacing the text.
	/// </summary>
	public static string Spacing(string text) {
		if (text.Length <= 1 || !ANY_CJK.IsMatch(text))
			return text;

		string newText = text;

		newText = newText.Replace(CONVERT_TO_FULLWIDTH_CJK_SYMBOLS_CJK, match => {
			string leftCjk = match.Groups[1].Value,
				symbols = match.Groups[2].Value,
				rightCjk = match.Groups[3].Value;
			string fullwidthSymbols = ConvertToFullwidth(symbols);
			return $"{leftCjk}{fullwidthSymbols}{rightCjk}";
		});

		newText = newText.Replace(CONVERT_TO_FULLWIDTH_CJK_SYMBOLS, match => {
			string cjk = match.Groups[1].Value,
				symbols = match.Groups[2].Value;
			string fullwidthSymbols = ConvertToFullwidth(symbols);
			return $"{cjk}{fullwidthSymbols}";
		});

		newText = newText.Replace(DOTS_CJK, $"$1{puncsp}$2");
		newText = newText.Replace(FIX_CJK_COLON_ANS, "$1：$2");

		newText = newText.Replace(CJK_QUOTE, $"$1{puncsp}$2");
		newText = newText.Replace(QUOTE_CJK, $"$1{puncsp}$2");
		newText = newText.Replace(FIX_QUOTE_ANY_QUOTE, "$1$2$3");

		newText = newText.Replace(CJK_SINGLE_QUOTE_BUT_POSSESSIVE, $"$1{puncsp}$2");
		newText = newText.Replace(SINGLE_QUOTE_CJK, $"$1{puncsp}$2");
		newText = newText.Replace(FIX_POSSESSIVE_SINGLE_QUOTE, "$1's");

		newText = newText.Replace(HASH_ANS_CJK_HASH, $"$1{puncsp}$2$3$4{puncsp}$5");
		newText = newText.Replace(CJK_HASH, $"$1{puncsp}$2");
		newText = newText.Replace(HASH_CJK, $"$1{puncsp}$3");

		newText = newText.Replace(CJK_OPERATOR_ANS, $"$1{puncsp}$2{puncsp}$3");
		newText = newText.Replace(ANS_OPERATOR_CJK, $"$1{puncsp}$2{puncsp}$3");

		newText = newText.Replace(FIX_SLASH_AS, "$1$2");
		newText = newText.Replace(FIX_SLASH_AS_SLASH, "$1$2$3");

		newText = newText.Replace(CJK_LEFT_BRACKET, $"$1{puncsp}$2");
		newText = newText.Replace(RIGHT_BRACKET_CJK, $"$1{puncsp}$2");
		newText = newText.Replace(FIX_LEFT_BRACKET_ANY_RIGHT_BRACKET, "$1$2$3");
		newText = newText.Replace(ANS_CJK_LEFT_BRACKET_ANY_RIGHT_BRACKET, $"$1{puncsp}$2$3$4");
		newText = newText.Replace(LEFT_BRACKET_ANY_RIGHT_BRACKET_ANS_CJK, $"$1$2$3{puncsp}$4");

		newText = newText.Replace(AN_LEFT_BRACKET, "$1 $2");
		newText = newText.Replace(RIGHT_BRACKET_AN, "$1 $2");

		newText = newText.Replace(CJK_ANS, $"$1{puncsp}$2");
		newText = newText.Replace(ANS_CJK, $"$1{puncsp}$2");

		newText = newText.Replace(S_A, "$1 $2");

		newText = newText.Replace(MIDDLE_DOT, "・");

		return newText;
	}

	/// <summary>
	/// Spacing the byte stream.
	/// </summary>
	/// <exception cref="FormatException">Throws if the file is not a text file.</exception>
	public static byte[] Spacing(byte[] bytes) {
		if (!EncodingManager.IsTextFile(bytes)) // The file that generated the byte stream is not a text file.
			throw new FormatException("This file is not a text file and cannot be converted");
		Encoding encoding = EncodingManager.GetEncodingType(bytes); // Get the encoding of the byte stream.
		string originalText = encoding.GetString(bytes); // Convert byte stream to string.
		string targetText = Spacing(originalText); // Add Pangu to the string.
		return encoding.GetBytes(targetText); // Convert the converted string back into a byte stream.
	}

	public static void Spacing(ref string text) {
		text = Spacing(text);
	}
}
