using System;
using System.Text.RegularExpressions;

namespace PanguSpacing {
#if !NET7_0_OR_GREATER
	// 1. 在 .NET Standard 2.0 中，偽造一個同名的 GeneratedRegexAttribute
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
	internal sealed class GeneratedRegexAttribute : Attribute {
		public string Pattern { get; }
		public RegexOptions Options { get; }
		public int MatchTimeoutMilliseconds { get; }

		public GeneratedRegexAttribute(string pattern)
			: this(pattern, RegexOptions.None, -1) { }

		public GeneratedRegexAttribute(string pattern, RegexOptions options)
			: this(pattern, options, -1) { }

		public GeneratedRegexAttribute(string pattern, RegexOptions options, int matchTimeoutMilliseconds) {
			Pattern = pattern;
			Options = options;
			MatchTimeoutMilliseconds = matchTimeoutMilliseconds;
		}
	}

	// 2. 提供給 .NET Standard 2.0 用的快取建立輔助方法
	internal static class FallbackRegexHelper {
		public static Regex Create(string pattern, RegexOptions options = RegexOptions.None) {
			// 自動加上 Compiled 提升效能
			return new Regex(pattern, options | RegexOptions.Compiled);
		}
	}
#endif
}
