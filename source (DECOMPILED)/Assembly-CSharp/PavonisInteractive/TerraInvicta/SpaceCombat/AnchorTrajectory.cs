using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E7 RID: 2535
	public class AnchorTrajectory : BasicWaypoint, IPreviousTrajectory, ITrajectory, IPathDetail, IWaypoint
	{
		// Token: 0x06005FDB RID: 24539 RVA: 0x002CA278 File Offset: 0x002C8478
		public bool IsInBurn(TIDateTime time)
		{
			return this._nextTrajectory.IsInBurn(time);
		}

		// Token: 0x06005FDC RID: 24540 RVA: 0x002CA286 File Offset: 0x002C8486
		public bool IsAcceleratingRight(TIDateTime time)
		{
			return this._nextTrajectory.IsAcceleratingRight(time);
		}

		// Token: 0x06005FDD RID: 24541 RVA: 0x002CA294 File Offset: 0x002C8494
		public bool IsAcceleratingLeft(TIDateTime time)
		{
			return this._nextTrajectory.IsAcceleratingLeft(time);
		}

		// Token: 0x06005FDE RID: 24542 RVA: 0x002CA2A2 File Offset: 0x002C84A2
		public bool IsAcceleratingUp(TIDateTime time)
		{
			return this._nextTrajectory.IsAcceleratingUp(time);
		}

		// Token: 0x06005FDF RID: 24543 RVA: 0x002CA2B0 File Offset: 0x002C84B0
		public bool IsAcceleratingDown(TIDateTime time)
		{
			return this._nextTrajectory.IsAcceleratingDown(time);
		}

		// Token: 0x06005FE0 RID: 24544 RVA: 0x002CA2BE File Offset: 0x002C84BE
		public bool IsAcceleratingRollRight(TIDateTime time)
		{
			return this._nextTrajectory.IsAcceleratingRollRight(time);
		}

		// Token: 0x06005FE1 RID: 24545 RVA: 0x002CA2CC File Offset: 0x002C84CC
		public bool IsAcceleratingRollLeft(TIDateTime time)
		{
			return this._nextTrajectory.IsAcceleratingRollLeft(time);
		}

		// Token: 0x06005FE2 RID: 24546 RVA: 0x002CA2DA File Offset: 0x002C84DA
		public Vector3 PositionAt(TIDateTime time)
		{
			return this._nextTrajectory.PositionAt(time);
		}

		// Token: 0x06005FE3 RID: 24547 RVA: 0x002CA2E8 File Offset: 0x002C84E8
		public Vector3 VelocityAt(TIDateTime time)
		{
			return this._nextTrajectory.VelocityAt(time);
		}

		// Token: 0x06005FE4 RID: 24548 RVA: 0x002CA2F6 File Offset: 0x002C84F6
		public Vector3 AccelerationAt(TIDateTime time)
		{
			return this._nextTrajectory.AccelerationAt(time);
		}

		// Token: 0x06005FE5 RID: 24549 RVA: 0x002CA304 File Offset: 0x002C8504
		public float AngularVelocityAt_Rad(TIDateTime time)
		{
			return this._nextTrajectory.AngularVelocityAt_Rad(time);
		}

		// Token: 0x06005FE6 RID: 24550 RVA: 0x002CA312 File Offset: 0x002C8512
		public Vector3 HeadingAt(TIDateTime time)
		{
			return this._nextTrajectory.HeadingAt(time);
		}

		// Token: 0x06005FE7 RID: 24551 RVA: 0x002CA320 File Offset: 0x002C8520
		public Quaternion RotationAt(TIDateTime time)
		{
			return this._nextTrajectory.RotationAt(time);
		}

		// Token: 0x06005FE8 RID: 24552 RVA: 0x002CA32E File Offset: 0x002C852E
		public ITrajectory TrajectoryAt(TIDateTime time)
		{
			return this._nextTrajectory.TrajectoryAt(time);
		}

		// Token: 0x06005FE9 RID: 24553 RVA: 0x002CA33C File Offset: 0x002C853C
		public AnchorTrajectory(IWaypoint waypoint)
			: base(waypoint)
		{
		}

		// Token: 0x06005FEA RID: 24554 RVA: 0x002CA345 File Offset: 0x002C8545
		public void UpdatePathNodes(TIDateTime timingStart, Camera cam, Vector3 shipPosition)
		{
			this._nextTrajectory.UpdatePathNodes(timingStart, cam, shipPosition);
		}

		// Token: 0x06005FEB RID: 24555 RVA: 0x002CA355 File Offset: 0x002C8555
		public void SetNextTrajectory(ITrajectory nextTrajectory)
		{
			this._nextTrajectory = nextTrajectory;
		}

		// Token: 0x06005FEC RID: 24556 RVA: 0x002CA35E File Offset: 0x002C855E
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		public List<ValueTuple<TIDateTime, bool>> GetBurnTimings()
		{
			return this._nextTrajectory.GetBurnTimings();
		}

		// Token: 0x0400437D RID: 17277
		private ITrajectory _nextTrajectory;
	}
}
