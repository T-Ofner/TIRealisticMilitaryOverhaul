using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200074E RID: 1870
	public abstract class FactionGoal_FleetCouncilorGoal : FactionGoal_Fleet
	{
		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x00106927 File Offset: 0x00104B27
		public override bool FleetCouncilorGoal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x0010692A File Offset: 0x00104B2A
		// (set) Token: 0x060030AC RID: 12460 RVA: 0x00106932 File Offset: 0x00104B32
		public TIGameState councilorDestination { get; protected set; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x0010693B File Offset: 0x00104B3B
		public virtual bool WantsAdditionalCouncilors
		{
			get
			{
				return this.GetUltimateMissionOptions().Any<TIMissionTemplate>();
			}
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x00106948 File Offset: 0x00104B48
		public virtual bool ShouldUnassignCouncilor(TICouncilorState councilor)
		{
			if (councilor == null || !councilor.active || councilor.archived)
			{
				return true;
			}
			IEnumerable<TIMissionTemplate> possibleMissionList = councilor.GetPossibleMissionList(false, false, true, null, false);
			IEnumerable<TIMissionTemplate> ultimateMissionOptions = this.GetUltimateMissionOptions();
			return !possibleMissionList.Intersect<TIMissionTemplate>(ultimateMissionOptions).Any<TIMissionTemplate>();
		}

		// Token: 0x060030AF RID: 12463 RVA: 0x00106994 File Offset: 0x00104B94
		public virtual TIGameState WhereShouldThisCouncilorBe(TICouncilorState councilor)
		{
			TIGameState tigameState = this.target();
			if (tigameState.ref_region != null)
			{
				return tigameState.ref_region;
			}
			if (tigameState.ref_fleet != null)
			{
				return tigameState.ref_fleet;
			}
			if (tigameState.ref_hab != null)
			{
				return tigameState.ref_hab;
			}
			return tigameState;
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x001069E8 File Offset: 0x00104BE8
		public virtual IEnumerable<TIMissionTemplate> GetUltimateMissionOptions()
		{
			return Enumerable.Empty<TIMissionTemplate>();
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x001069EF File Offset: 0x00104BEF
		public virtual TIGameState GetMissionTarget(TIMissionTemplate mission)
		{
			return this.target();
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x001069F8 File Offset: 0x00104BF8
		[return: TupleElementNames(new string[] { "Mission", "Target" })]
		public virtual IEnumerable<ValueTuple<TIMissionTemplate, TIGameState>> GetMissionOptions(TICouncilorState councilor)
		{
			IEnumerable<ValueTuple<TIMissionTemplate, TIGameState>> enumerable = Enumerable.Empty<ValueTuple<TIMissionTemplate, TIGameState>>();
			TIGameState tigameState = this.WhereShouldThisCouncilorBe(councilor);
			if (councilor.location == tigameState || (councilor.OnEarth && tigameState.ref_region != null))
			{
				enumerable = (from x in this.GetUltimateMissionOptions()
					select new ValueTuple<TIMissionTemplate, TIGameState>(x, this.GetMissionTarget(x))).Where<ValueTuple<TIMissionTemplate, TIGameState>>(delegate([TupleElementNames(new string[] { "Mission", "Target" })] ValueTuple<TIMissionTemplate, TIGameState> x)
				{
					List<string> list = x.Item1.target.ValidateSingleTarget(x.Item1, councilor, x.Item2);
					return x.Item1.target.ValidTarget(list);
				});
			}
			else if (councilor.OnEarth)
			{
				IList<TIGameState> validTargets = TIFactionState.orbitMission.GetValidTargets(councilor);
				if (validTargets.Contains(tigameState))
				{
					enumerable = enumerable.Append(new ValueTuple<TIMissionTemplate, TIGameState>(TIFactionState.orbitMission, tigameState));
				}
				else if (base.assignedFleet != null && validTargets.Contains(base.assignedFleet))
				{
					enumerable = enumerable.Append(new ValueTuple<TIMissionTemplate, TIGameState>(TIFactionState.orbitMission, base.assignedFleet));
				}
			}
			return enumerable;
		}

		// Token: 0x040021F6 RID: 8694
		public List<TICouncilorState> assignedCouncilors = new List<TICouncilorState>();
	}
}
