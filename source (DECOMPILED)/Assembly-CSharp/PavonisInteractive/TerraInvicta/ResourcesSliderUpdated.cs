using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000686 RID: 1670
	public class ResourcesSliderUpdated : GameEvent
	{
		// Token: 0x06002881 RID: 10369 RVA: 0x000D9961 File Offset: 0x000D7B61
		public ResourcesSliderUpdated(float newSetting, TIGameState target)
		{
			this.newSetting = newSetting;
			this.target = target;
		}

		// Token: 0x04001E7A RID: 7802
		public float newSetting;

		// Token: 0x04001E7B RID: 7803
		public TIGameState target;
	}
}
