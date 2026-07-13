using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Security;
using Unity;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B04 RID: 2820
	public class EventWrittenEventArgs : EventArgs
	{
		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x0600656A RID: 25962 RVA: 0x0014D5CD File Offset: 0x0014B7CD
		// (set) Token: 0x0600656B RID: 25963 RVA: 0x0014D604 File Offset: 0x0014B804
		public string EventName
		{
			get
			{
				if (this.m_eventName != null || this.EventId < 0)
				{
					return this.m_eventName;
				}
				return this.m_eventSource.m_eventData[this.EventId].Name;
			}
			internal set
			{
				this.m_eventName = value;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x0600656C RID: 25964 RVA: 0x0014D60D File Offset: 0x0014B80D
		// (set) Token: 0x0600656D RID: 25965 RVA: 0x0014D615 File Offset: 0x0014B815
		public int EventId { get; internal set; }

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x0600656E RID: 25966 RVA: 0x0014D61E File Offset: 0x0014B81E
		public Guid ActivityId
		{
			[SecurityCritical]
			get
			{
				return EventSource.CurrentThreadActivityId;
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x0600656F RID: 25967 RVA: 0x0014D625 File Offset: 0x0014B825
		// (set) Token: 0x06006570 RID: 25968 RVA: 0x0014D62D File Offset: 0x0014B82D
		public Guid RelatedActivityId
		{
			[SecurityCritical]
			get;
			internal set; }

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06006571 RID: 25969 RVA: 0x0014D636 File Offset: 0x0014B836
		// (set) Token: 0x06006572 RID: 25970 RVA: 0x0014D63E File Offset: 0x0014B83E
		public ReadOnlyCollection<object> Payload { get; internal set; }

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06006573 RID: 25971 RVA: 0x0014D648 File Offset: 0x0014B848
		// (set) Token: 0x06006574 RID: 25972 RVA: 0x0014D6B1 File Offset: 0x0014B8B1
		public ReadOnlyCollection<string> PayloadNames
		{
			get
			{
				if (this.m_payloadNames == null)
				{
					List<string> list = new List<string>();
					foreach (ParameterInfo parameterInfo in this.m_eventSource.m_eventData[this.EventId].Parameters)
					{
						list.Add(parameterInfo.Name);
					}
					this.m_payloadNames = new ReadOnlyCollection<string>(list);
				}
				return this.m_payloadNames;
			}
			internal set
			{
				this.m_payloadNames = value;
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06006575 RID: 25973 RVA: 0x0014D6BA File Offset: 0x0014B8BA
		public EventSource EventSource
		{
			get
			{
				return this.m_eventSource;
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06006576 RID: 25974 RVA: 0x0014D6C2 File Offset: 0x0014B8C2
		public EventKeywords Keywords
		{
			get
			{
				if (this.EventId < 0)
				{
					return this.m_keywords;
				}
				return (EventKeywords)this.m_eventSource.m_eventData[this.EventId].Descriptor.Keywords;
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06006577 RID: 25975 RVA: 0x0014D6F6 File Offset: 0x0014B8F6
		public EventOpcode Opcode
		{
			get
			{
				if (this.EventId < 0)
				{
					return this.m_opcode;
				}
				return (EventOpcode)this.m_eventSource.m_eventData[this.EventId].Descriptor.Opcode;
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06006578 RID: 25976 RVA: 0x0014D72A File Offset: 0x0014B92A
		public EventTask Task
		{
			get
			{
				if (this.EventId < 0)
				{
					return EventTask.None;
				}
				return (EventTask)this.m_eventSource.m_eventData[this.EventId].Descriptor.Task;
			}
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06006579 RID: 25977 RVA: 0x0014D759 File Offset: 0x0014B959
		public EventTags Tags
		{
			get
			{
				if (this.EventId < 0)
				{
					return this.m_tags;
				}
				return this.m_eventSource.m_eventData[this.EventId].Tags;
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x0600657A RID: 25978 RVA: 0x0014D788 File Offset: 0x0014B988
		// (set) Token: 0x0600657B RID: 25979 RVA: 0x0014D7B7 File Offset: 0x0014B9B7
		public string Message
		{
			get
			{
				if (this.EventId < 0)
				{
					return this.m_message;
				}
				return this.m_eventSource.m_eventData[this.EventId].Message;
			}
			internal set
			{
				this.m_message = value;
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x0600657C RID: 25980 RVA: 0x0014D7C0 File Offset: 0x0014B9C0
		public EventChannel Channel
		{
			get
			{
				if (this.EventId < 0)
				{
					return EventChannel.None;
				}
				return (EventChannel)this.m_eventSource.m_eventData[this.EventId].Descriptor.Channel;
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x0600657D RID: 25981 RVA: 0x0014D7EF File Offset: 0x0014B9EF
		public byte Version
		{
			get
			{
				if (this.EventId < 0)
				{
					return 0;
				}
				return this.m_eventSource.m_eventData[this.EventId].Descriptor.Version;
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600657E RID: 25982 RVA: 0x0014D81E File Offset: 0x0014BA1E
		public EventLevel Level
		{
			get
			{
				if (this.EventId < 0)
				{
					return EventLevel.LogAlways;
				}
				return (EventLevel)this.m_eventSource.m_eventData[this.EventId].Descriptor.Level;
			}
		}

		// Token: 0x0600657F RID: 25983 RVA: 0x0014D84D File Offset: 0x0014BA4D
		internal EventWrittenEventArgs(EventSource eventSource)
		{
			this.m_eventSource = eventSource;
		}

		// Token: 0x06006580 RID: 25984 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal EventWrittenEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400327C RID: 12924
		private string m_message;

		// Token: 0x0400327D RID: 12925
		private string m_eventName;

		// Token: 0x0400327E RID: 12926
		private EventSource m_eventSource;

		// Token: 0x0400327F RID: 12927
		private ReadOnlyCollection<string> m_payloadNames;

		// Token: 0x04003280 RID: 12928
		internal EventTags m_tags;

		// Token: 0x04003281 RID: 12929
		internal EventOpcode m_opcode;

		// Token: 0x04003282 RID: 12930
		internal EventKeywords m_keywords;
	}
}
