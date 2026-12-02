using System.Text.RegularExpressions;

namespace PanguSpacing;

internal static class InternalExtensions {
	extension(string input) {
		/// <inheritdoc cref="Regex.Replace(string, string, string)"/>
		internal string Replace(Regex pattern, string replacement) =>
			pattern.Replace(input, replacement);

		/// <inheritdoc cref="Regex.Replace(string, string, MatchEvaluator)"/>
		internal string Replace(Regex pattern, MatchEvaluator evaluator) =>
			pattern.Replace(input, evaluator);
	}
}
