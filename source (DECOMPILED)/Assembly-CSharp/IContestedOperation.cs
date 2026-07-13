using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000333 RID: 819
public interface IContestedOperation
{
	// Token: 0x06000E00 RID: 3584
	float GetSuccessChance(TIGameState actor, TIGameState defender);
}
