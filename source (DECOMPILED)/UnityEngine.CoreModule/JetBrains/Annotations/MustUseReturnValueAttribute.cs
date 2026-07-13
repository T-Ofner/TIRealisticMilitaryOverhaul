using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000B4 RID: 180
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class MustUseReturnValueAttribute : Attribute
	{
		// Token: 0x060002FA RID: 762 RVA: 0x00002059 File Offset: 0x00000259
		public MustUseReturnValueAttribute()
		{
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00005793 File Offset: 0x00003993
		public MustUseReturnValueAttribute([NotNull] string justification)
		{
			this.Justification = justification;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000057A4 File Offset: 0x000039A4
		[CanBeNull]
		public string Justification { get; }
	}
}
