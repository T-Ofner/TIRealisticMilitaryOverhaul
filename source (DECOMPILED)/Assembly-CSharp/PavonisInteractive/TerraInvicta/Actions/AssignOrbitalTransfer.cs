using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A3E RID: 2622
	public class AssignOrbitalTransfer : PlayerAction
	{
		// Token: 0x0600645A RID: 25690 RVA: 0x002EE681 File Offset: 0x002EC881
		public AssignOrbitalTransfer(TISpaceFleetState fleet, IOrbitalTransfer transfer, TISpaceObjectState target)
		{
			this.fleetID = fleet.ID;
			this.transfer = transfer;
			this.targetID = target.ID;
		}

		// Token: 0x0600645B RID: 25691 RVA: 0x002EE6A8 File Offset: 0x002EC8A8
		public override void Execute()
		{
			TISpaceFleetState state = this.fleetID.GetState<TISpaceFleetState>(false);
			this.targetID.GetState<TISpaceObjectState>(true);
			state.barycenter = this.transfer.GetBarycenter();
			GameControl.eventManager.TriggerEvent(new OrbitChangedEvent(state), null, new object[] { state });
		}

		// Token: 0x0600645C RID: 25692 RVA: 0x002EE6FC File Offset: 0x002EC8FC
		private TIDateTime BinarySearchFindDateTime(IOrbitalTransfer transfer, TISpaceObjectState target, double targetDistance)
		{
			TIDateTime tidateTime = new TIDateTime(transfer.GetTransferEndTime());
			CartesianState cartesianState = transfer.ToCartesianStateAtTime(tidateTime);
			TIDateTime tidateTime2 = new TIDateTime(transfer.GetTransferEndTime());
			double num = -2.0 * targetDistance / cartesianState.velocity.magnitude;
			tidateTime2.AddSeconds(num);
			double num2;
			for (num2 = this.DeltaDistance(transfer, target, tidateTime2); num2 < targetDistance; num2 = this.DeltaDistance(transfer, target, tidateTime2))
			{
				num -= targetDistance / cartesianState.velocity.magnitude;
				tidateTime2.AddSeconds(-targetDistance / cartesianState.velocity.magnitude);
			}
			double num3 = num / 2.0;
			tidateTime.AddSeconds(num3);
			double num4 = 0.0;
			int num5 = 0;
			num2 = this.DeltaDistance(transfer, target, tidateTime);
			while (Mathd.Abs(num2 - targetDistance) > 1.0 && num4 - num > 0.0005 && num5++ < 100)
			{
				if (num2 > targetDistance)
				{
					num = num3;
				}
				else
				{
					num4 = num3;
				}
				num3 = (num + num4) / 2.0;
				tidateTime.CopyDateTime(transfer.GetTransferEndTime());
				tidateTime.AddSeconds(num3);
				num2 = this.DeltaDistance(transfer, target, tidateTime);
			}
			if (num5 >= 100)
			{
				Debug.LogError("Failure to converge in binary search for interception date time");
			}
			return tidateTime;
		}

		// Token: 0x0600645D RID: 25693 RVA: 0x002EE844 File Offset: 0x002ECA44
		private double DeltaDistance(IOrbitalTransfer transfer, TISpaceObjectState target, TIDateTime time)
		{
			ref CartesianState ptr = transfer.ToCartesianStateAtTime(time);
			CartesianState cartesianState = target.ToGlobalCartesianStateAtTime(time);
			return (ptr.position - cartesianState.position).magnitude;
		}

		// Token: 0x04004650 RID: 18000
		private GameStateID fleetID;

		// Token: 0x04004651 RID: 18001
		private GameStateID targetID;

		// Token: 0x04004652 RID: 18002
		private readonly IOrbitalTransfer transfer;
	}
}
