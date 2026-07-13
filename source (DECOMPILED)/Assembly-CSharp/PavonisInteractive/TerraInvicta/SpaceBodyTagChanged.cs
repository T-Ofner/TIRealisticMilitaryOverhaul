using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005BF RID: 1471
	public class SpaceBodyTagChanged : GameEvent
	{
		// Token: 0x060027B7 RID: 10167 RVA: 0x000D8AF6 File Offset: 0x000D6CF6
		public SpaceBodyTagChanged(TISpaceBodyState body)
		{
			this.body = body;
		}

		// Token: 0x04001D74 RID: 7540
		public TISpaceBodyState body;
	}
}
