using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000778 RID: 1912
	public struct CurrentNarrativeEventData
	{
		// Token: 0x06003BE0 RID: 15328 RVA: 0x0016AD40 File Offset: 0x00168F40
		public CurrentNarrativeEventData(TINarrativeEventTemplate eventTemplate, TIGameState actorState, TIGameState selectedTarget, TIGameState secondaryTarget, Dictionary<TIGameState, TIGameState> allTargetsandSeconds)
		{
			this.eventTemplateName = eventTemplate.dataName;
			this.actorState = actorState;
			this.selectedTarget = selectedTarget;
			this.secondaryTarget = secondaryTarget;
			this.allTargetsandSeconds = allTargetsandSeconds;
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x0016AD6C File Offset: 0x00168F6C
		public TINarrativeEventTemplate eventTemplate
		{
			get
			{
				return TemplateManager.Find<TINarrativeEventTemplate>(this.eventTemplateName, false);
			}
		}

		// Token: 0x040025CA RID: 9674
		public string eventTemplateName;

		// Token: 0x040025CB RID: 9675
		public TIGameState actorState;

		// Token: 0x040025CC RID: 9676
		public TIGameState selectedTarget;

		// Token: 0x040025CD RID: 9677
		public TIGameState secondaryTarget;

		// Token: 0x040025CE RID: 9678
		public Dictionary<TIGameState, TIGameState> allTargetsandSeconds;
	}
}
