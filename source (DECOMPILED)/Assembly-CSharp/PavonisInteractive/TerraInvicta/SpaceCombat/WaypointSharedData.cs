using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F1 RID: 2545
	public class WaypointSharedData
	{
		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x0600612F RID: 24879 RVA: 0x002D306B File Offset: 0x002D126B
		public float WaypointTimeDelta { get; }

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06006130 RID: 24880 RVA: 0x002D3073 File Offset: 0x002D1273
		// (set) Token: 0x06006131 RID: 24881 RVA: 0x002D307B File Offset: 0x002D127B
		public float LinearAcceleration { get; private set; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06006132 RID: 24882 RVA: 0x002D3084 File Offset: 0x002D1284
		// (set) Token: 0x06006133 RID: 24883 RVA: 0x002D308C File Offset: 0x002D128C
		public float CruiseAcceleration { get; private set; }

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06006134 RID: 24884 RVA: 0x002D3095 File Offset: 0x002D1295
		// (set) Token: 0x06006135 RID: 24885 RVA: 0x002D309D File Offset: 0x002D129D
		public float MaxAngularVelocity { get; private set; }

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06006136 RID: 24886 RVA: 0x002D30A6 File Offset: 0x002D12A6
		// (set) Token: 0x06006137 RID: 24887 RVA: 0x002D30AE File Offset: 0x002D12AE
		public float AngularAccelerationRads { get; private set; }

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06006138 RID: 24888 RVA: 0x002D30B7 File Offset: 0x002D12B7
		public Transform WaypointPrefab { get; }

		// Token: 0x06006139 RID: 24889 RVA: 0x002D30BF File Offset: 0x002D12BF
		public WaypointSharedData(Transform waypointPrefab, float waypointTimeDelta, float linearAcceleration, float cruiseAcceleration, float angularAccelerationRads, float maxAngularVelocity)
		{
			this.WaypointPrefab = waypointPrefab;
			this.WaypointTimeDelta = waypointTimeDelta;
			this.LinearAcceleration = linearAcceleration;
			this.CruiseAcceleration = cruiseAcceleration;
			this.AngularAccelerationRads = angularAccelerationRads;
			this.MaxAngularVelocity = maxAngularVelocity;
		}

		// Token: 0x0600613A RID: 24890 RVA: 0x002D30F4 File Offset: 0x002D12F4
		public void UpdatePropulsionValues(float linearAcceleration, float cruiseAcceleration, float angularAccelerationRads, float maxAngularVelocity)
		{
			this.LinearAcceleration = linearAcceleration;
			this.CruiseAcceleration = this.CruiseAcceleration;
			this.AngularAccelerationRads = angularAccelerationRads;
			this.MaxAngularVelocity = maxAngularVelocity;
		}
	}
}
