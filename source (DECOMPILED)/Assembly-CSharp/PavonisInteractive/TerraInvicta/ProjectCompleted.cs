using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000620 RID: 1568
	public class ProjectCompleted : GameEvent
	{
		// Token: 0x06002818 RID: 10264 RVA: 0x000D916D File Offset: 0x000D736D
		public ProjectCompleted(TIFactionState council, TIProjectTemplate completedProjectTemplate)
		{
			this.council = council;
			this.completedProjectTemplate = completedProjectTemplate;
		}

		// Token: 0x04001DEC RID: 7660
		public TIFactionState council;

		// Token: 0x04001DED RID: 7661
		public TIProjectTemplate completedProjectTemplate;
	}
}
