using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000659 RID: 1625
	public class ObjectSelectedEvent : GameEvent
	{
		// Token: 0x06002853 RID: 10323 RVA: 0x000D95FC File Offset: 0x000D77FC
		public ObjectSelectedEvent(GameObject selectedObject)
		{
			this.selectedObject = selectedObject;
		}

		// Token: 0x04001E4A RID: 7754
		public GameObject selectedObject;
	}
}
