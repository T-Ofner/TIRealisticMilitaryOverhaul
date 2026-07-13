using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000621 RID: 1569
	public class ProjectSelectedFromRemoteUI : GameEvent
	{
		// Token: 0x06002819 RID: 10265 RVA: 0x000D9183 File Offset: 0x000D7383
		public ProjectSelectedFromRemoteUI(TIFactionState council, TIProjectTemplate newProjectTemplate)
		{
			this.council = council;
			this.newProjectTemplate = newProjectTemplate;
		}

		// Token: 0x04001DEE RID: 7662
		public TIFactionState council;

		// Token: 0x04001DEF RID: 7663
		public TIProjectTemplate newProjectTemplate;
	}
}
