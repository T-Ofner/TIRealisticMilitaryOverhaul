using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000941 RID: 2369
	public interface INarrativeResponseSelectionStrategy
	{
		// Token: 0x06005A5A RID: 23130
		int SelectOption(TIFactionState faction, TIGameState target, TIGameState secondary, TINarrativeEventTemplate eventTemplate);

		// Token: 0x06005A5B RID: 23131
		int SelectOption(TINationState nation, TIGameState target, TIGameState secondary, TINarrativeEventTemplate eventTemplate);
	}
}
