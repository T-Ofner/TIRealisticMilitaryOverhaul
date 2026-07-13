using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AA0 RID: 2720
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
	public class EventDataAttribute : Attribute
	{
		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060062E9 RID: 25321 RVA: 0x001429D0 File Offset: 0x00140BD0
		// (set) Token: 0x060062EA RID: 25322 RVA: 0x001429D8 File Offset: 0x00140BD8
		public string Name { get; set; }

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060062EB RID: 25323 RVA: 0x001429E1 File Offset: 0x00140BE1
		// (set) Token: 0x060062EC RID: 25324 RVA: 0x001429E9 File Offset: 0x00140BE9
		internal EventLevel Level
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060062ED RID: 25325 RVA: 0x001429F2 File Offset: 0x00140BF2
		// (set) Token: 0x060062EE RID: 25326 RVA: 0x001429FA File Offset: 0x00140BFA
		internal EventOpcode Opcode
		{
			get
			{
				return this.opcode;
			}
			set
			{
				this.opcode = value;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060062EF RID: 25327 RVA: 0x00142A03 File Offset: 0x00140C03
		// (set) Token: 0x060062F0 RID: 25328 RVA: 0x00142A0B File Offset: 0x00140C0B
		internal EventKeywords Keywords { get; set; }

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060062F1 RID: 25329 RVA: 0x00142A14 File Offset: 0x00140C14
		// (set) Token: 0x060062F2 RID: 25330 RVA: 0x00142A1C File Offset: 0x00140C1C
		internal EventTags Tags { get; set; }

		// Token: 0x04003144 RID: 12612
		private EventLevel level = (EventLevel)(-1);

		// Token: 0x04003145 RID: 12613
		private EventOpcode opcode = (EventOpcode)(-1);
	}
}
