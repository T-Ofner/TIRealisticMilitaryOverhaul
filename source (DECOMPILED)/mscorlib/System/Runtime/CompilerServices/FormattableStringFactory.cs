using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000849 RID: 2121
	public static class FormattableStringFactory
	{
		// Token: 0x060053F4 RID: 21492 RVA: 0x001270B9 File Offset: 0x001252B9
		public static FormattableString Create(string format, params object[] arguments)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			return new FormattableStringFactory.ConcreteFormattableString(format, arguments);
		}

		// Token: 0x0200084A RID: 2122
		private sealed class ConcreteFormattableString : FormattableString
		{
			// Token: 0x060053F5 RID: 21493 RVA: 0x001270DE File Offset: 0x001252DE
			internal ConcreteFormattableString(string format, object[] arguments)
			{
				this._format = format;
				this._arguments = arguments;
			}

			// Token: 0x17000EAA RID: 3754
			// (get) Token: 0x060053F6 RID: 21494 RVA: 0x001270F4 File Offset: 0x001252F4
			public override string Format
			{
				get
				{
					return this._format;
				}
			}

			// Token: 0x060053F7 RID: 21495 RVA: 0x001270FC File Offset: 0x001252FC
			public override object[] GetArguments()
			{
				return this._arguments;
			}

			// Token: 0x17000EAB RID: 3755
			// (get) Token: 0x060053F8 RID: 21496 RVA: 0x00127104 File Offset: 0x00125304
			public override int ArgumentCount
			{
				get
				{
					return this._arguments.Length;
				}
			}

			// Token: 0x060053F9 RID: 21497 RVA: 0x0012710E File Offset: 0x0012530E
			public override object GetArgument(int index)
			{
				return this._arguments[index];
			}

			// Token: 0x060053FA RID: 21498 RVA: 0x00127118 File Offset: 0x00125318
			public override string ToString(IFormatProvider formatProvider)
			{
				return string.Format(formatProvider, this._format, this._arguments);
			}

			// Token: 0x04002BA1 RID: 11169
			private readonly string _format;

			// Token: 0x04002BA2 RID: 11170
			private readonly object[] _arguments;
		}
	}
}
