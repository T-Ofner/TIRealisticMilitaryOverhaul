using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200065B RID: 1627
	public class NationStateSelected : GameEvent
	{
		// Token: 0x06002855 RID: 10325 RVA: 0x000D961A File Offset: 0x000D781A
		public NationStateSelected(TINationState nation)
		{
			this.nation = nation;
		}

		// Token: 0x04001E4C RID: 7756
		public TINationState nation;
	}
}
