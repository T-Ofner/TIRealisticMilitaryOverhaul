using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D2 RID: 1490
	public class RecruitScreenRequested : GameEvent
	{
		// Token: 0x060027CA RID: 10186 RVA: 0x000D8C05 File Offset: 0x000D6E05
		public RecruitScreenRequested(TIFactionState council, GameObject callingObject)
		{
			this.council = council;
			this.callingObject = callingObject;
		}

		// Token: 0x04001D85 RID: 7557
		public TIFactionState council;

		// Token: 0x04001D86 RID: 7558
		public GameObject callingObject;
	}
}
