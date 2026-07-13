using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AA9 RID: 2729
	public struct EventSourceOptions
	{
		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06006329 RID: 25385 RVA: 0x00142FFE File Offset: 0x001411FE
		// (set) Token: 0x0600632A RID: 25386 RVA: 0x00143006 File Offset: 0x00141206
		public EventLevel Level
		{
			get
			{
				return (EventLevel)this.level;
			}
			set
			{
				this.level = checked((byte)value);
				this.valuesSet |= 4;
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x0600632B RID: 25387 RVA: 0x0014301F File Offset: 0x0014121F
		// (set) Token: 0x0600632C RID: 25388 RVA: 0x00143027 File Offset: 0x00141227
		public EventOpcode Opcode
		{
			get
			{
				return (EventOpcode)this.opcode;
			}
			set
			{
				this.opcode = checked((byte)value);
				this.valuesSet |= 8;
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x0600632D RID: 25389 RVA: 0x00143040 File Offset: 0x00141240
		internal bool IsOpcodeSet
		{
			get
			{
				return (this.valuesSet & 8) > 0;
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x0600632E RID: 25390 RVA: 0x0014304D File Offset: 0x0014124D
		// (set) Token: 0x0600632F RID: 25391 RVA: 0x00143055 File Offset: 0x00141255
		public EventKeywords Keywords
		{
			get
			{
				return this.keywords;
			}
			set
			{
				this.keywords = value;
				this.valuesSet |= 1;
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06006330 RID: 25392 RVA: 0x0014306D File Offset: 0x0014126D
		// (set) Token: 0x06006331 RID: 25393 RVA: 0x00143075 File Offset: 0x00141275
		public EventTags Tags
		{
			get
			{
				return this.tags;
			}
			set
			{
				this.tags = value;
				this.valuesSet |= 2;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06006332 RID: 25394 RVA: 0x0014308D File Offset: 0x0014128D
		// (set) Token: 0x06006333 RID: 25395 RVA: 0x00143095 File Offset: 0x00141295
		public EventActivityOptions ActivityOptions
		{
			get
			{
				return this.activityOptions;
			}
			set
			{
				this.activityOptions = value;
				this.valuesSet |= 16;
			}
		}

		// Token: 0x04003165 RID: 12645
		internal EventKeywords keywords;

		// Token: 0x04003166 RID: 12646
		internal EventTags tags;

		// Token: 0x04003167 RID: 12647
		internal EventActivityOptions activityOptions;

		// Token: 0x04003168 RID: 12648
		internal byte level;

		// Token: 0x04003169 RID: 12649
		internal byte opcode;

		// Token: 0x0400316A RID: 12650
		internal byte valuesSet;

		// Token: 0x0400316B RID: 12651
		internal const byte keywordsSet = 1;

		// Token: 0x0400316C RID: 12652
		internal const byte tagsSet = 2;

		// Token: 0x0400316D RID: 12653
		internal const byte levelSet = 4;

		// Token: 0x0400316E RID: 12654
		internal const byte opcodeSet = 8;

		// Token: 0x0400316F RID: 12655
		internal const byte activityOptionsSet = 16;
	}
}
