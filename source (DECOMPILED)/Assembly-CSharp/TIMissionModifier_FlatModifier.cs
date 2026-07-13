using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F5 RID: 501
public class TIMissionModifier_FlatModifier : TIMissionModifier
{
	// Token: 0x060006D8 RID: 1752 RVA: 0x000219D7 File Offset: 0x0001FBD7
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return this.flatModifier;
	}

	// Token: 0x04000605 RID: 1541
	public float flatModifier;
}
