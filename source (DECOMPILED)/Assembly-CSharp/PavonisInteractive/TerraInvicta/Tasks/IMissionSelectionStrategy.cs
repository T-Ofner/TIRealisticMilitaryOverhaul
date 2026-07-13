using System;
using PavonisInteractive.TerraInvicta.Entities;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000940 RID: 2368
	public interface IMissionSelectionStrategy
	{
		// Token: 0x06005A57 RID: 23127
		TIMissionTemplate SelectMission(Councilor councilor);

		// Token: 0x06005A58 RID: 23128
		TIGameState SelectTarget(Councilor councilor, TIMissionTemplate mission);

		// Token: 0x06005A59 RID: 23129
		float SelectResources(Councilor councilor, TIMissionTemplate mission, TIGameState target);
	}
}
