using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000AA RID: 170
	[AttributeUsage(AttributeTargets.All)]
	public sealed class LocalizationRequiredAttribute : Attribute
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x000056A5 File Offset: 0x000038A5
		public LocalizationRequiredAttribute()
			: this(true)
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000056B0 File Offset: 0x000038B0
		public LocalizationRequiredAttribute(bool required)
		{
			this.Required = required;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x000056C1 File Offset: 0x000038C1
		public bool Required { get; }
	}
}
