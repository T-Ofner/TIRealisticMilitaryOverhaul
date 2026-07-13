using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000753 RID: 1875
	public class LearnedPerformanceRequirements
	{
		// Token: 0x06003124 RID: 12580 RVA: 0x001080B4 File Offset: 0x001062B4
		public void GiveChaseAccelerationLowerBound(float newChaseAccelerationLowerBound_mps2)
		{
			this.minimumChaseAcceleration_mps2 = Mathf.Max(this.minimumChaseAcceleration_mps2, newChaseAccelerationLowerBound_mps2);
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x001080C8 File Offset: 0x001062C8
		public void GiveChaseDVLowerBound(float newChaseDVLowerBound_kps)
		{
			this.minimumChaseDV_kps = Mathf.Max(this.minimumChaseDV_kps, newChaseDVLowerBound_kps);
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x001080DC File Offset: 0x001062DC
		public void ClearChaseRequirements()
		{
			this.minimumChaseAcceleration_mps2 = 0f;
			this.minimumChaseDV_kps = 0f;
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x001080F4 File Offset: 0x001062F4
		public bool MeetsRequirements(float dv_kps, float acceleration_mps2, TISpaceGameState location)
		{
			location = this.GetAdjustedLocation(location);
			float num;
			float num2;
			if (this.minimumDVByLocation_kps.TryGetValue(location, out num))
			{
				if (dv_kps < num)
				{
					return false;
				}
				num2 = dv_kps - num;
			}
			else
			{
				num2 = dv_kps * 0.33f;
			}
			bool flag = acceleration_mps2 >= this.minimumChaseAcceleration_mps2;
			bool flag2 = num2 >= this.minimumChaseDV_kps;
			return flag || flag2;
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x0010814F File Offset: 0x0010634F
		public bool MeetsRequirements(TISpaceShipTemplate shipTemplate, TISpaceGameState location)
		{
			return this.MeetsRequirements(shipTemplate.baseCruiseDeltaV_kps(false), shipTemplate.basePursuitAcceleration_mps2(false), location);
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x00108166 File Offset: 0x00106366
		public bool MeetsRequirements(TISpaceShipState ship, TISpaceGameState location = null)
		{
			if (location == null)
			{
				location = ship.fleet.location;
			}
			return this.MeetsRequirements(ship.currentDeltaV_kps, ship.pursuitAcceleration_mps2, location);
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x00108191 File Offset: 0x00106391
		public bool MeetsRequirements(TISpaceFleetState fleet, TISpaceGameState location = null)
		{
			if (location == null)
			{
				location = fleet.location;
			}
			return this.MeetsRequirements(fleet.currentDeltaV_kps, fleet.pursuitAcceleration_mps2, location);
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x001081B8 File Offset: 0x001063B8
		private TISpaceGameState GetAdjustedLocation(TISpaceGameState location)
		{
			if (location.ref_habSite != null || (location.isSpaceBodyState && location.ref_spaceBody.orbits.Count > 0))
			{
				return location.ref_spaceBody.orbits.MinBy<TIOrbitState, double>((TIOrbitState x) => x.altitude_km);
			}
			return location;
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x0010821F File Offset: 0x0010641F
		public void RegisterDVRequirement(TISpaceGameState location, float requiredDV_kps)
		{
			location = this.GetAdjustedLocation(location);
			this.minimumDVByLocation_kps[location] = Mathf.Max(this.GetMinimumDV_kps(location), requiredDV_kps);
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x00108244 File Offset: 0x00106444
		public float GetMinimumDV_kps(TISpaceGameState location)
		{
			location = this.GetAdjustedLocation(location);
			float num;
			if (this.minimumDVByLocation_kps.TryGetValue(location, out num))
			{
				return num;
			}
			return 0f;
		}

		// Token: 0x04002202 RID: 8706
		private Dictionary<TISpaceGameState, float> minimumDVByLocation_kps = new Dictionary<TISpaceGameState, float>();

		// Token: 0x04002203 RID: 8707
		private float minimumChaseAcceleration_mps2;

		// Token: 0x04002204 RID: 8708
		private float minimumChaseDV_kps;
	}
}
