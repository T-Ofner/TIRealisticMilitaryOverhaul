using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007AE RID: 1966
	public struct PreservedFleetRecord
	{
		// Token: 0x040027B0 RID: 10160
		public Dictionary<TIFactionState, string> namesByFaction;

		// Token: 0x040027B1 RID: 10161
		public FactionGoal_Fleet goal;

		// Token: 0x040027B2 RID: 10162
		public List<TISpaceShipState> ships;

		// Token: 0x040027B3 RID: 10163
		public TIHabState homeport;
	}
}
