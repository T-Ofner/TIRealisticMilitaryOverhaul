using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B06 RID: 2822
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class EventAttribute : Attribute
	{
		// Token: 0x06006588 RID: 25992 RVA: 0x0014D88F File Offset: 0x0014BA8F
		public EventAttribute(int eventId)
		{
			this.EventId = eventId;
			this.Level = EventLevel.Informational;
			this.m_opcodeSet = false;
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06006589 RID: 25993 RVA: 0x0014D8AC File Offset: 0x0014BAAC
		// (set) Token: 0x0600658A RID: 25994 RVA: 0x0014D8B4 File Offset: 0x0014BAB4
		public int EventId { get; private set; }

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x0600658B RID: 25995 RVA: 0x0014D8BD File Offset: 0x0014BABD
		// (set) Token: 0x0600658C RID: 25996 RVA: 0x0014D8C5 File Offset: 0x0014BAC5
		public EventLevel Level { get; set; }

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x0600658D RID: 25997 RVA: 0x0014D8CE File Offset: 0x0014BACE
		// (set) Token: 0x0600658E RID: 25998 RVA: 0x0014D8D6 File Offset: 0x0014BAD6
		public EventKeywords Keywords { get; set; }

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x0600658F RID: 25999 RVA: 0x0014D8DF File Offset: 0x0014BADF
		// (set) Token: 0x06006590 RID: 26000 RVA: 0x0014D8E7 File Offset: 0x0014BAE7
		public EventOpcode Opcode
		{
			get
			{
				return this.m_opcode;
			}
			set
			{
				this.m_opcode = value;
				this.m_opcodeSet = true;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06006591 RID: 26001 RVA: 0x0014D8F7 File Offset: 0x0014BAF7
		internal bool IsOpcodeSet
		{
			get
			{
				return this.m_opcodeSet;
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06006592 RID: 26002 RVA: 0x0014D8FF File Offset: 0x0014BAFF
		// (set) Token: 0x06006593 RID: 26003 RVA: 0x0014D907 File Offset: 0x0014BB07
		public EventTask Task { get; set; }

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06006594 RID: 26004 RVA: 0x0014D910 File Offset: 0x0014BB10
		// (set) Token: 0x06006595 RID: 26005 RVA: 0x0014D918 File Offset: 0x0014BB18
		public EventChannel Channel { get; set; }

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06006596 RID: 26006 RVA: 0x0014D921 File Offset: 0x0014BB21
		// (set) Token: 0x06006597 RID: 26007 RVA: 0x0014D929 File Offset: 0x0014BB29
		public byte Version { get; set; }

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06006598 RID: 26008 RVA: 0x0014D932 File Offset: 0x0014BB32
		// (set) Token: 0x06006599 RID: 26009 RVA: 0x0014D93A File Offset: 0x0014BB3A
		public string Message { get; set; }

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x0600659A RID: 26010 RVA: 0x0014D943 File Offset: 0x0014BB43
		// (set) Token: 0x0600659B RID: 26011 RVA: 0x0014D94B File Offset: 0x0014BB4B
		public EventTags Tags { get; set; }

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x0600659C RID: 26012 RVA: 0x0014D954 File Offset: 0x0014BB54
		// (set) Token: 0x0600659D RID: 26013 RVA: 0x0014D95C File Offset: 0x0014BB5C
		public EventActivityOptions ActivityOptions { get; set; }

		// Token: 0x0400328F RID: 12943
		private EventOpcode m_opcode;

		// Token: 0x04003290 RID: 12944
		private bool m_opcodeSet;
	}
}
