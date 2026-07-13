using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000B8 RID: 184
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter, AllowMultiple = true)]
	public sealed class MacroAttribute : Attribute
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000057C5 File Offset: 0x000039C5
		// (set) Token: 0x06000303 RID: 771 RVA: 0x000057CD File Offset: 0x000039CD
		[CanBeNull]
		public string Expression { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000057D6 File Offset: 0x000039D6
		// (set) Token: 0x06000305 RID: 773 RVA: 0x000057DE File Offset: 0x000039DE
		public int Editable { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000057E7 File Offset: 0x000039E7
		// (set) Token: 0x06000307 RID: 775 RVA: 0x000057EF File Offset: 0x000039EF
		[CanBeNull]
		public string Target { get; set; }
	}
}
