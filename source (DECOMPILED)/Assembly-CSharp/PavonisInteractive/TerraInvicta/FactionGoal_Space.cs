using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000732 RID: 1842
	public abstract class FactionGoal_Space : FactionGoal_Fleet
	{
		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002EB3 RID: 11955
		public abstract List<Type> spaceOperations { get; }
	}
}
