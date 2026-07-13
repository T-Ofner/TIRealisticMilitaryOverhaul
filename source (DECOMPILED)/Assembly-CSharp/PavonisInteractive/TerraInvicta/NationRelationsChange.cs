using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005DA RID: 1498
	public class NationRelationsChange : GameEvent
	{
		// Token: 0x060027D2 RID: 10194 RVA: 0x000D8CA8 File Offset: 0x000D6EA8
		public NationRelationsChange(TINationState nation)
		{
			this.nation = nation;
		}

		// Token: 0x04001D93 RID: 7571
		public TINationState nation;
	}
}
