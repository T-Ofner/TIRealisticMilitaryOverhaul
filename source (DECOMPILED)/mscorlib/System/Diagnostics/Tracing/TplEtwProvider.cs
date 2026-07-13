using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AF5 RID: 2805
	[EventSource(Name = "Microsoft.Tasks.Nuget")]
	internal class TplEtwProvider : EventSource
	{
		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x0600650A RID: 25866 RVA: 0x0014B8EA File Offset: 0x00149AEA
		public bool Debug
		{
			get
			{
				return base.IsEnabled(EventLevel.Verbose, (EventKeywords)1L);
			}
		}

		// Token: 0x0600650B RID: 25867 RVA: 0x0014B8F5 File Offset: 0x00149AF5
		public void DebugFacilityMessage(string Facility, string Message)
		{
			base.WriteEvent(1, Facility, Message);
		}

		// Token: 0x0600650C RID: 25868 RVA: 0x0014B900 File Offset: 0x00149B00
		public void DebugFacilityMessage1(string Facility, string Message, string Arg)
		{
			base.WriteEvent(2, Facility, Message, Arg);
		}

		// Token: 0x0600650D RID: 25869 RVA: 0x0014B90C File Offset: 0x00149B0C
		public void SetActivityId(Guid Id)
		{
			base.WriteEvent(3, new object[] { Id });
		}

		// Token: 0x0400322B RID: 12843
		public static TplEtwProvider Log = new TplEtwProvider();

		// Token: 0x02000AF6 RID: 2806
		public class Keywords
		{
			// Token: 0x0400322C RID: 12844
			public const EventKeywords Debug = (EventKeywords)1L;
		}
	}
}
