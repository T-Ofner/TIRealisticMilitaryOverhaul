using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AF8 RID: 2808
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	internal struct EventDescriptor
	{
		// Token: 0x06006511 RID: 25873 RVA: 0x0014B930 File Offset: 0x00149B30
		public EventDescriptor(int traceloggingId, byte level, byte opcode, long keywords)
		{
			this.m_id = 0;
			this.m_version = 0;
			this.m_channel = 0;
			this.m_traceloggingId = traceloggingId;
			this.m_level = level;
			this.m_opcode = opcode;
			this.m_task = 0;
			this.m_keywords = keywords;
		}

		// Token: 0x06006512 RID: 25874 RVA: 0x0014B96C File Offset: 0x00149B6C
		public EventDescriptor(int id, byte version, byte channel, byte level, byte opcode, int task, long keywords)
		{
			if (id < 0)
			{
				throw new ArgumentOutOfRangeException("id", Environment.GetResourceString("Non-negative number required."));
			}
			if (id > 65535)
			{
				throw new ArgumentOutOfRangeException("id", Environment.GetResourceString("The ID parameter must be in the range {0} through {1}.", new object[] { 1, ushort.MaxValue }));
			}
			this.m_traceloggingId = 0;
			this.m_id = (ushort)id;
			this.m_version = version;
			this.m_channel = channel;
			this.m_level = level;
			this.m_opcode = opcode;
			this.m_keywords = keywords;
			if (task < 0)
			{
				throw new ArgumentOutOfRangeException("task", Environment.GetResourceString("Non-negative number required."));
			}
			if (task > 65535)
			{
				throw new ArgumentOutOfRangeException("task", Environment.GetResourceString("The ID parameter must be in the range {0} through {1}.", new object[] { 1, ushort.MaxValue }));
			}
			this.m_task = (ushort)task;
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06006513 RID: 25875 RVA: 0x0014BA5D File Offset: 0x00149C5D
		public int EventId
		{
			get
			{
				return (int)this.m_id;
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06006514 RID: 25876 RVA: 0x0014BA65 File Offset: 0x00149C65
		public byte Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06006515 RID: 25877 RVA: 0x0014BA6D File Offset: 0x00149C6D
		public byte Channel
		{
			get
			{
				return this.m_channel;
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06006516 RID: 25878 RVA: 0x0014BA75 File Offset: 0x00149C75
		public byte Level
		{
			get
			{
				return this.m_level;
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06006517 RID: 25879 RVA: 0x0014BA7D File Offset: 0x00149C7D
		public byte Opcode
		{
			get
			{
				return this.m_opcode;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06006518 RID: 25880 RVA: 0x0014BA85 File Offset: 0x00149C85
		public int Task
		{
			get
			{
				return (int)this.m_task;
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06006519 RID: 25881 RVA: 0x0014BA8D File Offset: 0x00149C8D
		public long Keywords
		{
			get
			{
				return this.m_keywords;
			}
		}

		// Token: 0x0600651A RID: 25882 RVA: 0x0014BA95 File Offset: 0x00149C95
		public override bool Equals(object obj)
		{
			return obj is EventDescriptor && this.Equals((EventDescriptor)obj);
		}

		// Token: 0x0600651B RID: 25883 RVA: 0x0014BAAD File Offset: 0x00149CAD
		public override int GetHashCode()
		{
			return (int)(this.m_id ^ (ushort)this.m_version ^ (ushort)this.m_channel ^ (ushort)this.m_level ^ (ushort)this.m_opcode ^ this.m_task) ^ (int)this.m_keywords;
		}

		// Token: 0x0600651C RID: 25884 RVA: 0x0014BAE0 File Offset: 0x00149CE0
		public bool Equals(EventDescriptor other)
		{
			return this.m_id == other.m_id && this.m_version == other.m_version && this.m_channel == other.m_channel && this.m_level == other.m_level && this.m_opcode == other.m_opcode && this.m_task == other.m_task && this.m_keywords == other.m_keywords;
		}

		// Token: 0x0600651D RID: 25885 RVA: 0x0014BB52 File Offset: 0x00149D52
		public static bool operator ==(EventDescriptor event1, EventDescriptor event2)
		{
			return event1.Equals(event2);
		}

		// Token: 0x0600651E RID: 25886 RVA: 0x0014BB5C File Offset: 0x00149D5C
		public static bool operator !=(EventDescriptor event1, EventDescriptor event2)
		{
			return !event1.Equals(event2);
		}

		// Token: 0x04003232 RID: 12850
		[FieldOffset(0)]
		private int m_traceloggingId;

		// Token: 0x04003233 RID: 12851
		[FieldOffset(0)]
		private ushort m_id;

		// Token: 0x04003234 RID: 12852
		[FieldOffset(2)]
		private byte m_version;

		// Token: 0x04003235 RID: 12853
		[FieldOffset(3)]
		private byte m_channel;

		// Token: 0x04003236 RID: 12854
		[FieldOffset(4)]
		private byte m_level;

		// Token: 0x04003237 RID: 12855
		[FieldOffset(5)]
		private byte m_opcode;

		// Token: 0x04003238 RID: 12856
		[FieldOffset(6)]
		private ushort m_task;

		// Token: 0x04003239 RID: 12857
		[FieldOffset(8)]
		private long m_keywords;
	}
}
