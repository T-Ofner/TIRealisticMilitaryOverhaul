using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E5 RID: 1509
	public class CustomPriorityPresetsChanged : GameEvent
	{
		// Token: 0x060027DD RID: 10205 RVA: 0x000D8D38 File Offset: 0x000D6F38
		public CustomPriorityPresetsChanged(TIFactionState faction)
		{
			this.faction = faction;
		}

		// Token: 0x04001D9B RID: 7579
		public TIFactionState faction;
	}
}
