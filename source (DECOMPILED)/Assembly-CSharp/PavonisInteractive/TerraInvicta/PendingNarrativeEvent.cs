using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200077C RID: 1916
	public struct PendingNarrativeEvent
	{
		// Token: 0x06003BE6 RID: 15334 RVA: 0x0016ADDB File Offset: 0x00168FDB
		public PendingNarrativeEvent(Prompt prompt, string dataName, Dictionary<TIGameState, TIGameState> allTargetsandSeconds)
		{
			this.prompt = prompt;
			this.dataName = dataName;
			this.allTargetsandSeconds = new Dictionary<TIGameState, TIGameState>(allTargetsandSeconds);
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x0016ADF7 File Offset: 0x00168FF7
		public TINarrativeEventTemplate narrativeEvent
		{
			get
			{
				return TemplateManager.Find<TINarrativeEventTemplate>(this.dataName, false);
			}
		}

		// Token: 0x040025D9 RID: 9689
		public Prompt prompt;

		// Token: 0x040025DA RID: 9690
		public string dataName;

		// Token: 0x040025DB RID: 9691
		public Dictionary<TIGameState, TIGameState> allTargetsandSeconds;
	}
}
