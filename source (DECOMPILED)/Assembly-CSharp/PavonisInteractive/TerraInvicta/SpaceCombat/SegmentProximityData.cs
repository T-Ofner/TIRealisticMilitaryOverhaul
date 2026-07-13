using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E6 RID: 2534
	public class SegmentProximityData
	{
		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06005FD4 RID: 24532 RVA: 0x002CA20F File Offset: 0x002C840F
		public int WaypointID { get; }

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06005FD5 RID: 24533 RVA: 0x002CA217 File Offset: 0x002C8417
		public float DistanceToSegment { get; }

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06005FD6 RID: 24534 RVA: 0x002CA21F File Offset: 0x002C841F
		public float FullSegmentDistance { get; }

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06005FD7 RID: 24535 RVA: 0x002CA227 File Offset: 0x002C8427
		public Vector3 PointOnSegment { get; }

		// Token: 0x06005FD9 RID: 24537 RVA: 0x002CA23B File Offset: 0x002C843B
		private SegmentProximityData()
			: this(-1, float.PositiveInfinity, float.PositiveInfinity, Vector3.positiveInfinity)
		{
		}

		// Token: 0x06005FDA RID: 24538 RVA: 0x002CA253 File Offset: 0x002C8453
		public SegmentProximityData(int waypointId, float distanceToSegment, float fullSegmentDistance, Vector3 pointOnSegment)
		{
			this.DistanceToSegment = distanceToSegment;
			this.WaypointID = waypointId;
			this.FullSegmentDistance = fullSegmentDistance;
			this.PointOnSegment = pointOnSegment;
		}

		// Token: 0x04004378 RID: 17272
		public static SegmentProximityData DefaultData = new SegmentProximityData();
	}
}
