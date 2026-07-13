using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200093F RID: 2367
	public interface ICalledAllyResponseSelectionStrategy
	{
		// Token: 0x06005A56 RID: 23126
		bool SelectCalledAllyReply(TINationState respondingNation, TINationState enemyNation);
	}
}
