using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001EE RID: 494
public interface IMissionModifier
{
	// Token: 0x060006C6 RID: 1734
	float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None);
}
