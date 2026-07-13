using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000942 RID: 2370
	public interface IPolicyResponseSelectionStrategy
	{
		// Token: 0x06005A5C RID: 23132
		bool SelectPolicyReply(TINationState promptingNation, TINationState respondingNation, TIPolicyOptionWithConfirm policy);

		// Token: 0x06005A5D RID: 23133
		bool SelectPolicyReply(TINationState promptingNation, TINationState respondingNation, TIWarState war, TIPolicyOptionWithConfirm policy);

		// Token: 0x06005A5E RID: 23134
		bool SelectPolicyReply(TINationState promptingNation, TINationState respondingNation, TIPolicyOptionWithConfirm policy, TIRegionState region);
	}
}
