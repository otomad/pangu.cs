// <see href="https://github.com/vinta/pangu.js/blob/master/src/shared/core.js">Convert from js to cs.</see>

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

namespace PanguSpacing;

#if DOCS_ZH_HANS
/// <summary>
/// 自动在文字中的所有中日韩字符与半角字母、数字、符号之间插入空白，使文字看起来美观大方。
/// </summary>
/// <remarks>
/// 汉学家称这个空白字符为“︁盘古之白”︁，因为它劈开了全角字和半角字之间的混沌。
/// </remarks>
#elif DOCS_ZH_HANT
/// <summary>
/// 自動在文字中的所有中日韓字元與半形字母、數字、符號之間插入空白，使文字看起來美觀大方。
/// </summary>
/// <remarks>
/// 漢學家稱這個空白字元為「盤古之白」，因為它劈開了全形字和半形字之間的混沌。
/// </remarks>
#else
/// <summary>
/// Automatically insert white spaces between all CJK characters and halfwidth letters,
/// numbers, and symbols in the text, making the text look beautiful and attractive.
/// </summary>
/// <remarks>
/// Sinologists refer to this space as the "Spacing of Pangu" because it splits the chaos
/// between fullwidth and halfwidth characters.
/// </remarks>
#endif
public static partial class Pangu {
#if DOCS_ZH_HANS
	/// <summary>
	/// Unicode <b>标点空格</b>
	/// </summary>
	/// <remarks>
	/// 与前置窄标点符号间距等宽的空格。
	/// </remarks>
#elif DOCS_ZH_HANT
	/// <summary>
	/// Unicode <b>標點空格</b>
	/// </summary>
	/// <remarks>
	/// 與前置窄標點符號間距等寬的空格。
	/// </remarks>
#else
	/// <summary>
	/// Unicode <b>Punctuation Space</b>
	/// </summary>
	/// <remarks>
	/// Space equal to narrow punctuation of a front.
	/// </remarks>
#endif
	public const char PUNCSP = '\u2008';

#if DOCS_ZH_HANS
	/// <summary>
	/// 更改东亚字符与非东亚字符之间的空白字符。
	/// </summary>
	/// <remarks>
	/// <para>默认会使用“︁标点空格”︁（U+2008），其宽度比一般的空格（U+2008）更窄，以避免间距看起来过宽。</para>
	/// <para>如果不喜欢，你可以手动将其还原为“︁空格”︁字符本身，就像这样：</para>
	/// <code>
	/// Pangu.puncsp = " ";
	/// </code>
	/// </remarks>
#elif DOCS_ZH_HANT
	/// <summary>
	/// 更改東亞字元與非東亞字元之間的空白字元。
	/// </summary>
	/// <remarks>
	/// <para>預設會使用「標點空格」（U+2008），其寬度比一般的空格（U+2008）更窄，以避免間距看起來過寬。</para>
	/// <para>如果不喜歡，你可以手動將其還原為「空格」字元本身，就像這樣：</para>
	/// <code>
	/// Pangu.puncsp = " ";
	/// </code>
	/// </remarks>
#else
	/// <summary>
	/// Modify the whitespace character between East Asian and non-East Asian characters.
	/// </summary>
	/// <remarks>
	/// <para>By default, a punctuation space character (U+2008) is used that is narrower than THE SPACE character (U+0020) itself,
	/// to avoid making the space look too wide.</para>
	/// <para>If you don't like it, you can manually restore it to THE SPACE character itself, like this:</para>
	/// <code>
	/// Pangu.puncsp = " ";
	/// </code>
	/// </remarks>
#endif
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

#if DOCS_ZH_HANS
	/// <summary>
	/// 为文本添加间距，并返回添加间距后的新文本。
	/// </summary>
	/// <param name="text">要添加间距的文本。</param>
	/// <returns>添加间距后的新文本。</returns>
#elif DOCS_ZH_HANT
	/// <summary>
	/// 為文字加入間距，並傳回加入間距後的新文字。
	/// </summary>
	/// <param name="text">要加入間距的文字。</param>
	/// <returns>加入間距後的新文字。</returns>
#else
	/// <summary>
	/// Spacing the text, and return the spaced new text.
	/// </summary>
	/// <param name="text">The text to be spaced.</param>
	/// <returns>The spaced new text.</returns>
#endif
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

#if DOCS_ZH_HANS
	/// <summary>
	/// 在字节流中的文本添加间距，并返回包含添加间距后文本的新字节流。
	/// </summary>
	/// <param name="bytes">要为文本添加间距的字节流。</param>
	/// <returns>包含添加间距后文本的新字节流。</returns>
	/// <exception cref="FormatException">若指向文件的流并非文本文件，则会抛出异常。</exception>
#elif DOCS_ZH_HANT
	/// <summary>
	/// 在位元組串流中的文字加入間距，並傳回包含加入間距後文字的新位元組串流。
	/// </summary>
	/// <param name="bytes">要為文字加入間距的位元組串流。</param>
	/// <returns>包含加入間距後文字的新位元組串流。</returns>
	/// <exception cref="FormatException">若指向檔案的串流並非文字檔，則會拋出例外。</exception>
#else
	/// <summary>
	/// Spacing the byte stream of a text, and return a new byte stream of the spaced text.
	/// </summary>
	/// <param name="bytes">The byte stream of the text to be spaced.</param>
	/// <returns>A new byte stream of the spaced text.</returns>
	/// <exception cref="FormatException">Throws if the stream to the file is not a text file.</exception>
#endif
	public static byte[] Spacing(byte[] bytes) {
		if (!EncodingManager.IsTextFile(bytes)) // The file that generated the byte stream is not a text file.
			throw new FormatException("This file is not a text file and cannot be converted");
		Encoding encoding = EncodingManager.GetEncodingType(bytes); // Get the encoding of the byte stream.
		string originalText = encoding.GetString(bytes); // Convert byte stream to string.
		string targetText = Spacing(originalText); // Add Pangu to the string.
		return encoding.GetBytes(targetText); // Convert the converted string back into a byte stream.
	}

#if DOCS_ZH_HANS
	/// <summary>
	/// 为文本添加间距，并更改原始文本变量的引用。
	/// </summary>
	/// <param name="text">要添加间距的文本。</param>
#elif DOCS_ZH_HANT
	/// <summary>
	/// 為文字加入間距，並更改原始文字變數的參照。
	/// </summary>
	/// <param name="text">要加入間距的文字。</param>
#else
	/// <summary>
	/// Spacing the text, and also modify the reference of the original text variable.
	/// </summary>
	/// <param name="text">The text to be spaced.</param>
#endif
	public static void Spacing(ref string text) {
		text = Spacing(text);
	}
}
