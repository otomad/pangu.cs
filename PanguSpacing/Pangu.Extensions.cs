using System;
using System.Collections.Generic;
using System.Text;

using PanguSpacing;

namespace PanguSpacing.Extensions;

#if DOCS_ZH_HANS
/// <summary>
/// 一个将“︁盘古之白”︁间距排版方法添加到 <see cref="string" /> 的扩展类。
/// </summary>
#elif DOCS_ZH_HANT
/// <summary>
/// 一個將「盤古之白」間距排版方法套用至 <see cref="string" /> 的擴充類別。
/// </summary>
#else
/// <summary>
/// An extension to add the Pangu spacing text method to the <see cref="string" />.
/// </summary>
#endif
public static class PanguExtensions {
	extension(string text) {
		/// <inheritdoc cref="Pangu.Spacing(string)" />
		public string SpacingText() {
			return Pangu.Spacing(text);
		}
	}
}
