using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000A5 RID: 165
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Delegate)]
	public sealed class StringFormatMethodAttribute : Attribute
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x00005626 File Offset: 0x00003826
		public StringFormatMethodAttribute([NotNull] string formatParameterName)
		{
			this.FormatParameterName = formatParameterName;
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00005637 File Offset: 0x00003837
		[NotNull]
		public string FormatParameterName { get; }
	}
}
