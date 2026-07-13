using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009EF RID: 2543
	public interface IRenderPath
	{
		// Token: 0x0600611F RID: 24863
		void SubmitPathToRender(List<Vector3> points, Color pathColor, int waypointID);

		// Token: 0x06006120 RID: 24864
		void SubmitPathToRender(List<Vector3> points, Color pathColor, Vector2 alphaBlend, int waypointID);
	}
}
