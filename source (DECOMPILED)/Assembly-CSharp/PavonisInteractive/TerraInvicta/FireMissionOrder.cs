using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000634 RID: 1588
	public class FireMissionOrder : GameEvent
	{
		// Token: 0x0600282C RID: 10284 RVA: 0x000D92F4 File Offset: 0x000D74F4
		public FireMissionOrder(TISpaceShipState ship, TIGameState target, ModuleDataEntry moduleData, Vector3 targetDisplayPosition, float targetLongitude, float targetLatitude, Transform parentSpaceBody, TIDateTime time, bool doNotVisualize = false)
		{
			this.ship = ship;
			this.target = target;
			this.moduleData = new ModuleDataEntry(moduleData.moduleTemplate, moduleData.slotIndex);
			this.targetDisplayPosition = targetDisplayPosition;
			this.targetLongitude = targetLongitude;
			this.targetLatitude = targetLatitude;
			this.parentSpaceBody = parentSpaceBody;
			this.time = time;
			this.doNotVisualize = doNotVisualize;
		}

		// Token: 0x04001E0D RID: 7693
		public TISpaceShipState ship;

		// Token: 0x04001E0E RID: 7694
		public TIGameState target;

		// Token: 0x04001E0F RID: 7695
		public ModuleDataEntry moduleData;

		// Token: 0x04001E10 RID: 7696
		public Vector3 targetDisplayPosition;

		// Token: 0x04001E11 RID: 7697
		public float targetLongitude;

		// Token: 0x04001E12 RID: 7698
		public float targetLatitude;

		// Token: 0x04001E13 RID: 7699
		public Transform parentSpaceBody;

		// Token: 0x04001E14 RID: 7700
		public SphereCollider parentCollider;

		// Token: 0x04001E15 RID: 7701
		public TIDateTime time;

		// Token: 0x04001E16 RID: 7702
		public bool doNotVisualize;
	}
}
