using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A9 RID: 1449
	public interface IOrbitalTransfer
	{
		// Token: 0x0600274E RID: 10062
		TIDateTime GetTransferStartTime();

		// Token: 0x0600274F RID: 10063
		TIDateTime GetTransferEndTime();

		// Token: 0x06002750 RID: 10064
		OrbitalElementsState GetPostTransferOrbitalElements();

		// Token: 0x06002751 RID: 10065
		double GetDeltaVToExecute();

		// Token: 0x06002752 RID: 10066
		double GetDesiredOrbitAltitude();

		// Token: 0x06002753 RID: 10067
		TINaturalSpaceObjectState GetBarycenter();

		// Token: 0x06002754 RID: 10068
		CartesianState ToCartesianStateAtTime(TIDateTime time);

		// Token: 0x06002755 RID: 10069
		List<Vector3d> GetOrbitTrailForTransfer(int numSegments = 90);

		// Token: 0x06002756 RID: 10070
		List<Vector3d> GetOrbitTrailDuringTransfer(TIDateTime currentTime, int numSegments = 90);
	}
}
