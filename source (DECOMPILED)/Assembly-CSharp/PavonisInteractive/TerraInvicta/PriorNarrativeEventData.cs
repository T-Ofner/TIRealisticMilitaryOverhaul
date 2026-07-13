using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000779 RID: 1913
	public struct PriorNarrativeEventData
	{
		// Token: 0x06003BE2 RID: 15330 RVA: 0x0016AD7A File Offset: 0x00168F7A
		public PriorNarrativeEventData(TINarrativeEventTemplate priorEvent, TIGameState actorState, TIGameState selectedTarget, TIGameState secondaryTarget, Dictionary<TIGameState, TIGameState> allTargetsandSeconds)
		{
			this.priorEventTemplateName = priorEvent.dataName;
			this.actorState = actorState;
			this.selectedTarget = selectedTarget;
			this.secondaryTarget = secondaryTarget;
			this.allTargetsandSeconds = allTargetsandSeconds;
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x0016ADA6 File Offset: 0x00168FA6
		public TINarrativeEventTemplate priorEventTemplate
		{
			get
			{
				return TemplateManager.Find<TINarrativeEventTemplate>(this.priorEventTemplateName, false);
			}
		}

		// Token: 0x040025CF RID: 9679
		public string priorEventTemplateName;

		// Token: 0x040025D0 RID: 9680
		public TIGameState actorState;

		// Token: 0x040025D1 RID: 9681
		public TIGameState selectedTarget;

		// Token: 0x040025D2 RID: 9682
		public TIGameState secondaryTarget;

		// Token: 0x040025D3 RID: 9683
		public Dictionary<TIGameState, TIGameState> allTargetsandSeconds;
	}
}
