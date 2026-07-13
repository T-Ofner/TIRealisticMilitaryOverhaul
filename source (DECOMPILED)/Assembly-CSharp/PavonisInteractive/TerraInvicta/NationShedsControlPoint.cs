using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005FB RID: 1531
	public class NationShedsControlPoint : GameEvent
	{
		// Token: 0x060027F3 RID: 10227 RVA: 0x000D8ED0 File Offset: 0x000D70D0
		public NationShedsControlPoint(TINationState nation)
		{
			this.nation = nation;
		}

		// Token: 0x04001DBC RID: 7612
		public TINationState nation;
	}
}
