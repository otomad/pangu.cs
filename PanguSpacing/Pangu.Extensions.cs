using System;
using System.Collections.Generic;
using System.Text;

using PanguSpacing;

namespace PanguSpacing.Extensions;

public static class Extensions {
	extension(string text) {
		public string SpacingText() {
			return Pangu.Spacing(text);
		}
	}
}
