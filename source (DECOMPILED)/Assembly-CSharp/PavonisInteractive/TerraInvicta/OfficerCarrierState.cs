using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007B6 RID: 1974
	public interface OfficerCarrierState
	{
		// Token: 0x060044A4 RID: 17572
		TIGameState GetState();

		// Token: 0x060044A5 RID: 17573
		List<TIOfficerState> GetOfficers();
	}
}
