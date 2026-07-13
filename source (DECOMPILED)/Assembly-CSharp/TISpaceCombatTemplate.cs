using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003E7 RID: 999
public class TISpaceCombatTemplate : TIDataTemplate
{
	// Token: 0x060013C2 RID: 5058 RVA: 0x0005CCBC File Offset: 0x0005AEBC
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TISpaceCombatState>();
		}
		return tigameState;
	}
}
