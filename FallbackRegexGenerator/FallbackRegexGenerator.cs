using System.Linq;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

[Generator]
public class FallbackRegexGenerator : IIncrementalGenerator {
	public void Initialize(IncrementalGeneratorInitializationContext context) {
		// 僅在沒有定義 NET7_0_OR_GREATER 時才產生 Fallback 程式碼
		var isLegacyTarget = context.ParseOptionsProvider.Select((opts, _) =>
			!opts.PreprocessorSymbolNames.Contains("NET7_0_OR_GREATER"));

		var methods = context.SyntaxProvider.CreateSyntaxProvider(
			predicate: (node, _) => node is MethodDeclarationSyntax m && m.AttributeLists.Count > 0,
			transform: (ctx, _) => {
				var methodSymbol = ctx.SemanticModel.GetDeclaredSymbol(ctx.Node) as IMethodSymbol;
				var attr = methodSymbol?.GetAttributes()
					.FirstOrDefault(a => a.AttributeClass?.Name == "GeneratedRegexAttribute");
				return (methodSymbol, attr);
			})
			.Where(x => x.attr != null);

		var combined = methods.Combine(isLegacyTarget);

		context.RegisterSourceOutput(combined, (spc, source) => {
			var ((method, attr), shouldGenerate) = source;
			if (!shouldGenerate || method == null || attr == null) return;

			var pattern = attr.ConstructorArguments[0].Value?.ToString() ?? "";
			var options = attr.ConstructorArguments.Length > 1 ? (int)(attr.ConstructorArguments[1].Value ?? 0) : 0;

			var ns = method.ContainingNamespace.ToDisplayString();
			var className = method.ContainingType.Name;
			var methodName = method.Name;
			var accessibility = method.DeclaredAccessibility.ToString().ToLower();

			// 轉義雙引號
			var escapedPattern = pattern.Replace("\"", "\"\"");

			var code = $$"""
				using System.Text.RegularExpressions;

				namespace {{ns}}
				{
					partial class {{className}}
					{
						private static readonly Regex _cached_{{methodName}} = new Regex(@"{{escapedPattern}}", (RegexOptions){{options}} | RegexOptions.Compiled);
						{{accessibility}} static partial Regex {{methodName}}() => _cached_{{methodName}};
					}
				}
				""";
			spc.AddSource($"{className}_{methodName}.g.cs", code);
		});
	}
}
