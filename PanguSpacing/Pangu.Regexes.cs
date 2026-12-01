using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PanguSpacing;

public static partial class Pangu {
	/// <summary>
	/// CJK is an acronym for Chinese, Japanese, and Korean.
	/// </summary>
	/// <remarks>
	/// <para>CJK includes the following Unicode blocks:</para>
	/// <list type="bullet">
	/// <item><term><c>\u2e80-\u2eff</c></term><description>CJK Radicals Supplement</description></item>
	/// <item><term><c>\u2f00-\u2fdf</c></term><description>Kangxi Radicals</description></item>
	/// <item><term><c>\u3040-\u309f</c></term><description>Hiragana</description></item>
	/// <item><term><c>\u30a0-\u30ff</c></term><description>Katakana</description></item>
	/// <item><term><c>\u3100-\u312f</c></term><description>Bopomofo</description></item>
	/// <item><term><c>\u3200-\u32ff</c></term><description>Enclosed CJK Letters and Months</description></item>
	/// <item><term><c>\u3400-\u4dbf</c></term><description>CJK Unified Ideographs Extension A</description></item>
	/// <item><term><c>\u4e00-\u9fff</c></term><description>CJK Unified Ideographs</description></item>
	/// <item><term><c>\uf900-\ufaff</c></term><description>CJK Compatibility Ideographs</description></item>
	/// </list>
	///
	/// <para>For more information about Unicode blocks, see</para>
	/// <list type="bullet">
	/// <item><see href="http://unicode-table.com/en/" /></item>
	/// <item><see href="https://github.com/vinta/pangu" /></item>
	/// </list>
	///
	/// <para>all J below does not include <c>\u30fb</c></para>
	/// </remarks>
	// language=regex
	private const string CJK = @"\p{IsCJKRadicalsSupplement}\p{IsKangxiRadicals}々-〇〡-〩〸-〺\p{IsHiragana}ァ-ヺー-ヿ\p{IsBopomofo}\p{IsKanbun}\p{IsBopomofoExtended}㇀-\u31ee\p{IsKatakanaPhoneticExtensions}\p{IsEnclosedCJKLettersandMonths}\p{IsCJKCompatibility}\p{IsCJKUnifiedIdeographsExtensionA}\p{IsCJKUnifiedIdeographs}\p{IsCJKCompatibilityIdeographs}";
	// Old: "\u2e80-\u2eff\u2f00-\u2fdf\u3040-\u309f\u30a0-\u30fa\u30fc-\u30ff\u3100-\u312f\u3200-\u32ff\u3400-\u4dbf\u4e00-\u9fff\uf900-\ufaff";
	// .NET Regex missing Unicode Block "IsCJKStrokes", this is because this block was released in Unicode 4.1, but .NET supports blocks based on Unicode 4.0.

	/// <summary>
	/// Math operators or math symbols, but except the midline horizontal ellipsis \u22ef.
	/// </summary>
	// language=regex
	private const string SM = @"(?!⋯)\p{Sm}";

	/// <summary>
	/// Any variation selectors or nothing, but except variation selector 2.
	/// </summary>
	// language=regex
	private const string NVS2 = @"(?!\ufe01)\p{IsVariationSelectors}?";

	private static readonly Regex
		// ANS is short for Alphabets, Numbers, and Symbols.
		//
		// A includes A-Za-z\u0370-\u03ff
		// N includes 0-9
		// S includes `~!@#$%^&*()-_=+[]{}\|;:'",<.>/?
		//
		// some S below does not include all symbols
		ANY_CJK = RE__ANY_CJK(),

		// the symbol part only includes ~ ! ; : , . ? but . only matches one character
		CONVERT_TO_FULLWIDTH_CJK_SYMBOLS_CJK = RE__CONVERT_TO_FULLWIDTH_CJK_SYMBOLS_CJK(),
		CONVERT_TO_FULLWIDTH_CJK_SYMBOLS = RE__CONVERT_TO_FULLWIDTH_CJK_SYMBOLS(),
		DOTS_CJK = RE__DOTS_CJK(),
		FIX_CJK_COLON_ANS = RE__FIX_CJK_COLON_ANS(),

		// the symbol part does not include '
		CJK_QUOTE = RE__CJK_QUOTE(),
		QUOTE_CJK = RE__QUOTE_CJK(),
		FIX_QUOTE_ANY_QUOTE = RE__FIX_QUOTE_ANY_QUOTE(),

		CJK_SINGLE_QUOTE_BUT_POSSESSIVE = RE__CJK_SINGLE_QUOTE_BUT_POSSESSIVE(),
		SINGLE_QUOTE_CJK = RE__SINGLE_QUOTE_CJK(),
		FIX_POSSESSIVE_SINGLE_QUOTE = RE__FIX_POSSESSIVE_SINGLE_QUOTE(),

		HASH_ANS_CJK_HASH = RE__HASH_ANS_CJK_HASH(),
		CJK_HASH = RE__CJK_HASH(),
		HASH_CJK = RE__HASH_CJK(),

		// the symbol part only includes + - * / = & | < >
		CJK_OPERATOR_ANS = RE__CJK_OPERATOR_ANS(),
		ANS_OPERATOR_CJK = RE__ANS_OPERATOR_CJK(),

		FIX_SLASH_AS = RE__FIX_SLASH_AS(),
		FIX_SLASH_AS_SLASH = RE__FIX_SLASH_AS_SLASH(),

		// the bracket part only includes ( ) [ ] { } < > “ ” ‘ ’
		// except fullwidth quotes
		CJK_LEFT_BRACKET = RE__CJK_LEFT_BRACKET(),
		RIGHT_BRACKET_CJK = RE__RIGHT_BRACKET_CJK(),
		FIX_LEFT_BRACKET_ANY_RIGHT_BRACKET = RE__FIX_LEFT_BRACKET_ANY_RIGHT_BRACKET(),
		ANS_CJK_LEFT_BRACKET_ANY_RIGHT_BRACKET = RE__ANS_CJK_LEFT_BRACKET_ANY_RIGHT_BRACKET(),
		LEFT_BRACKET_ANY_RIGHT_BRACKET_ANS_CJK = RE__LEFT_BRACKET_ANY_RIGHT_BRACKET_ANS_CJK(),

		AN_LEFT_BRACKET = RE__AN_LEFT_BRACKET(),
		RIGHT_BRACKET_AN = RE__RIGHT_BRACKET_AN(),

		CJK_ANS = RE__CJK_ANS(),
		ANS_CJK = RE__ANS_CJK(),

		S_A = RE__S_A(),

		MIDDLE_DOT = RE__MIDDLE_DOT();

	[GeneratedRegex(@"(%)([A-Za-z])")]
	private static partial Regex RE__S_A();
	[GeneratedRegex(@"([ ]*)([·•‧])([ ]*)")]
	private static partial Regex RE__MIDDLE_DOT();
	[GeneratedRegex($@"[{CJK}]")]
	private static partial Regex RE__ANY_CJK();
	[GeneratedRegex($@"([{CJK}])[ ]*([:]+|\.)[ ]*([{CJK}])")]
	private static partial Regex RE__CONVERT_TO_FULLWIDTH_CJK_SYMBOLS_CJK();
	[GeneratedRegex($@"([{CJK}])[ ]*([~!;,\?]+)[ ]*")]
	private static partial Regex RE__CONVERT_TO_FULLWIDTH_CJK_SYMBOLS();
	[GeneratedRegex($@"([\.]{{2,}}|…)([{CJK}])")]
	private static partial Regex RE__DOTS_CJK();
	[GeneratedRegex($@"([{CJK}]):([A-Z0-9\(\)])")]
	private static partial Regex RE__FIX_CJK_COLON_ANS();
	[GeneratedRegex($@"([{CJK}])([`""״])")]
	private static partial Regex RE__CJK_QUOTE();
	[GeneratedRegex($@"([`""״])([{CJK}])")]
	private static partial Regex RE__QUOTE_CJK();
	[GeneratedRegex($@"([`""״]+)[ ]* (.+?)[ ]* ([`""״]+)")]
	private static partial Regex RE__FIX_QUOTE_ANY_QUOTE();
	[GeneratedRegex($@"([{CJK}])('[^s])")]
	private static partial Regex RE__CJK_SINGLE_QUOTE_BUT_POSSESSIVE();
	[GeneratedRegex($@"(')([{CJK}])")]
	private static partial Regex RE__SINGLE_QUOTE_CJK();
	[GeneratedRegex($@"([A-Za-z0-9{CJK}])( )('s)")]
	private static partial Regex RE__FIX_POSSESSIVE_SINGLE_QUOTE();
	[GeneratedRegex($@"([{CJK}])(#)([{CJK}]+)(#)([{CJK}])")]
	private static partial Regex RE__HASH_ANS_CJK_HASH();
	[GeneratedRegex($@"([{CJK}])(#([^ ]))")]
	private static partial Regex RE__CJK_HASH();
	[GeneratedRegex($@"(([^ ])#)([{CJK}])")]
	private static partial Regex RE__HASH_CJK();
	[GeneratedRegex($@"([{CJK}])([\+\-\*\/=&\|<>]|{SM})([A-Za-z0-9])")]
	private static partial Regex RE__CJK_OPERATOR_ANS();
	[GeneratedRegex($@"([A-Za-z0-9])([\+\-\*\/=&\|<>]|{SM})([{CJK}])")]
	private static partial Regex RE__ANS_OPERATOR_CJK();
	[GeneratedRegex(@"([/]) ([a-z\-_\./]+)")]
	private static partial Regex RE__FIX_SLASH_AS();
	[GeneratedRegex(@"([/\.])([A-Za-z\-_\./]+) ([/])")]
	private static partial Regex RE__FIX_SLASH_AS_SLASH();
	[GeneratedRegex($@"([{CJK}])([\(\[\{{<>]|[“‘]{NVS2})")]
	private static partial Regex RE__CJK_LEFT_BRACKET();
	[GeneratedRegex($@"([\)\]\}}<>]|[”’]{NVS2})([{CJK}])")]
	private static partial Regex RE__RIGHT_BRACKET_CJK();
	[GeneratedRegex($@"((?:[\(\[\{{<]|[“‘]{NVS2})+)[ ]*(.+?)[ ]*((?:[\)\]\}}>]|[”’]{NVS2})+)")]
	private static partial Regex RE__FIX_LEFT_BRACKET_ANY_RIGHT_BRACKET();
	[GeneratedRegex($@"([A-Za-z0-9{CJK}])[ ]*([“‘]{NVS2})([A-Za-z0-9{CJK}\-_ ]+)([”’]{NVS2})")]
	private static partial Regex RE__ANS_CJK_LEFT_BRACKET_ANY_RIGHT_BRACKET();
	[GeneratedRegex($@"([“‘]{NVS2})([A-Za-z0-9{CJK}\-_ ]+)([”’]{NVS2})[ ]*([A-Za-z0-9{CJK}])")]
	private static partial Regex RE__LEFT_BRACKET_ANY_RIGHT_BRACKET_ANS_CJK();
	[GeneratedRegex(@"([A-Za-z0-9])([\(\[\{])")]
	private static partial Regex RE__AN_LEFT_BRACKET();
	[GeneratedRegex(@"([\)\]\}])([A-Za-z0-9])")]
	private static partial Regex RE__RIGHT_BRACKET_AN();
	[GeneratedRegex($@"([{CJK}])([A-Za-zͰ-Ͽ0-9@\$%\^&\*\-\+\\=\|/¡-ÿ⅐-\u218f✀—➿]|{SM})")]
	private static partial Regex RE__CJK_ANS();
	[GeneratedRegex($@"([A-Za-zͰ-Ͽ0-9~\$%\^&\*\-\+\\=\|/!;:,\.\?¡-ÿ⅐-\u218f✀—➿]|{SM})([{CJK}])")]
	private static partial Regex RE__ANS_CJK();
}
