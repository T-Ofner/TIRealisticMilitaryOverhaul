using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003F8 RID: 1016
public class TIPlayerTemplate : TIDataTemplate
{
	// Token: 0x17000319 RID: 793
	// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00065BBD File Offset: 0x00063DBD
	public string name
	{
		get
		{
			return base.dataName;
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00065BC5 File Offset: 0x00063DC5
	public new string displayName
	{
		get
		{
			return base.dataName;
		}
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x00065BCD File Offset: 0x00063DCD
	public TIPlayerTemplate(string name, string council)
		: base(name)
	{
		this.council = council;
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x00065BE0 File Offset: 0x00063DE0
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIPlayerState>();
		}
		return tigameState;
	}

	// Token: 0x04001237 RID: 4663
	public string council;
}
