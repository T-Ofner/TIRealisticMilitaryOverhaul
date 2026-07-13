using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000661 RID: 1633
	public class MultiSelectArmiesSelected : GameEvent
	{
		// Token: 0x0600285B RID: 10331 RVA: 0x000D9674 File Offset: 0x000D7874
		public MultiSelectArmiesSelected(List<TIArmyState> armies)
		{
			this.armies = armies;
		}

		// Token: 0x04001E52 RID: 7762
		public List<TIArmyState> armies;
	}
}
