using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000945 RID: 2373
	public class StratCalledAllyResponseSelector : ICalledAllyResponseSelectionStrategy
	{
		// Token: 0x06005A61 RID: 23137 RVA: 0x002AFA54 File Offset: 0x002ADC54
		public bool SelectCalledAllyReply(TINationState respondingNation, TINationState enemyNation)
		{
			return true;
		}
	}
}
