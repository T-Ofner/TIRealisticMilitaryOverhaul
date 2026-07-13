using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000CE RID: 206
public class TIGlobalCondition_bWaveOfFearEligible : TIGlobalCondition
{
	// Token: 0x060003A2 RID: 930 RVA: 0x000131C7 File Offset: 0x000113C7
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x000131D0 File Offset: 0x000113D0
	public override bool PassesCondition(TIGameState state)
	{
		bool flag;
		if (!GameStateManager.AlienFaction().councilors.Any<TICouncilorState>((TICouncilorState x) => x.OnEarth) && !GameStateManager.AlienNation().extant)
		{
			if (!GameStateManager.AlienFaction().habs.Any<TIHabState>((TIHabState x) => x.ref_naturalSpaceObject.inEarthSystem))
			{
				if (!GameStateManager.AlienFaction().fleets.Any<TISpaceFleetState>(delegate(TISpaceFleetState x)
				{
					TINaturalSpaceObjectState ref_naturalSpaceObject = x.ref_naturalSpaceObject;
					return ref_naturalSpaceObject != null && ref_naturalSpaceObject.inEarthSystem;
				}))
				{
					flag = GameStateManager.AlienFaction().fleets.Any<TISpaceFleetState>(delegate(TISpaceFleetState x)
					{
						if (x.transferAssigned)
						{
							TISpaceGameState destination = x.trajectory.destination;
							bool? flag3;
							if (destination == null)
							{
								flag3 = null;
							}
							else
							{
								TINaturalSpaceObjectState ref_naturalSpaceObject2 = destination.ref_naturalSpaceObject;
								flag3 = ((ref_naturalSpaceObject2 != null) ? new bool?(ref_naturalSpaceObject2.inEarthSystem) : null);
							}
							bool? flag4 = flag3;
							return flag4.GetValueOrDefault();
						}
						return false;
					});
					goto IL_00D3;
				}
			}
		}
		flag = true;
		IL_00D3:
		bool flag2 = flag;
		return TICondition.PassesComparison(this.sign, flag2, TIUtilities.GetBoolValue(this.strValue));
	}
}
