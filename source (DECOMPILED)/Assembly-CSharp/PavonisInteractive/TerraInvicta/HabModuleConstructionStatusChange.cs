using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000644 RID: 1604
	public class HabModuleConstructionStatusChange : GameEvent
	{
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x000D948B File Offset: 0x000D768B
		public TISectorState sector
		{
			get
			{
				return this.habModule.sector;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600283D RID: 10301 RVA: 0x000D9498 File Offset: 0x000D7698
		public TIHabState hab
		{
			get
			{
				return this.habModule.hab;
			}
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000D94A5 File Offset: 0x000D76A5
		public HabModuleConstructionStatusChange(TIHabModuleState habModule)
		{
			this.habModule = habModule;
		}

		// Token: 0x04001E31 RID: 7729
		public TIHabModuleState habModule;
	}
}
