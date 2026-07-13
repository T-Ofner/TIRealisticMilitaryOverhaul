using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.TIVirtualFleetState
{
	// Token: 0x02000956 RID: 2390
	public interface IMobileAsset : ITransferTarget
	{
		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06005ACC RID: 23244
		TIOrbitState ref_orbit { get; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06005ACD RID: 23245
		float cruiseAcceleration_mps2 { get; }

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06005ACE RID: 23246
		float currentDeltaV_mps { get; }

		// Token: 0x06005ACF RID: 23247
		TINaturalSpaceObjectState FindCommonBarycenter(TIGameState secondSpaceObject);

		// Token: 0x06005AD0 RID: 23248
		void SetAccelerationPhaseStatus(bool inPhase, bool forceRotation = false, bool forceStop = false);

		// Token: 0x06005AD1 RID: 23249
		void SetDecelerationPhaseStatus(bool inPhase, bool forceRotation = false, bool forceStop = false);

		// Token: 0x06005AD2 RID: 23250
		double meanAnomaly_Rad(TIDateTime time);

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06005AD3 RID: 23251
		TIDateTime epoch_DateTime { get; }

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06005AD4 RID: 23252
		TIFactionState faction { get; }

		// Token: 0x06005AD5 RID: 23253
		Vector3d GetGlobalPositionAtTime(TIDateTime time);

		// Token: 0x06005AD6 RID: 23254
		CartesianState ToGlobalCartesianStateAtTime(TIDateTime time);

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06005AD7 RID: 23255
		// (set) Token: 0x06005AD8 RID: 23256
		FleetTrajectoryData fleetTrajectoryData { get; set; }

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06005AD9 RID: 23257
		List<TISpaceShipState> ships { get; }

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06005ADA RID: 23258
		bool transferAssigned { get; }
	}
}
