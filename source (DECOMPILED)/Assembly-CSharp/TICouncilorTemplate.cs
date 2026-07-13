using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000178 RID: 376
public class TICouncilorTemplate : TIDataTemplate
{
	// Token: 0x06000586 RID: 1414 RVA: 0x00019CBC File Offset: 0x00017EBC
	public override TIGameState CreateGameState()
	{
		if (this.randomized)
		{
			return null;
		}
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TICouncilorState>();
		}
		return tigameState;
	}

	// Token: 0x0400054C RID: 1356
	public string personalName;

	// Token: 0x0400054D RID: 1357
	public string familyName;

	// Token: 0x0400054E RID: 1358
	public string type;

	// Token: 0x0400054F RID: 1359
	public bool debugOnly;

	// Token: 0x04000550 RID: 1360
	public string debugStartingCouncil;

	// Token: 0x04000551 RID: 1361
	public string debugStartingNation;

	// Token: 0x04000552 RID: 1362
	public int? yearBorn = new int?(1970);

	// Token: 0x04000553 RID: 1363
	public int? monthBorn = new int?(1);

	// Token: 0x04000554 RID: 1364
	public int? dayBorn = new int?(1);

	// Token: 0x04000555 RID: 1365
	public string regionBorn;

	// Token: 0x04000556 RID: 1366
	public string mapRegionBorn;

	// Token: 0x04000557 RID: 1367
	public string strGender;

	// Token: 0x04000558 RID: 1368
	public string strAncestry;

	// Token: 0x04000559 RID: 1369
	public string appearanceTemplateName;

	// Token: 0x0400055A RID: 1370
	public string voiceTemplateName;

	// Token: 0x0400055B RID: 1371
	public int? persuasion;

	// Token: 0x0400055C RID: 1372
	public int? espionage;

	// Token: 0x0400055D RID: 1373
	public int? command;

	// Token: 0x0400055E RID: 1374
	public int? investigation;

	// Token: 0x0400055F RID: 1375
	public int? science;

	// Token: 0x04000560 RID: 1376
	public int? administration;

	// Token: 0x04000561 RID: 1377
	public int? security;

	// Token: 0x04000562 RID: 1378
	public int? loyalty;

	// Token: 0x04000563 RID: 1379
	public bool randomizeTraits = true;

	// Token: 0x04000564 RID: 1380
	public bool allowRandomOnlyTraits;

	// Token: 0x04000565 RID: 1381
	public string[] traits;

	// Token: 0x04000566 RID: 1382
	public bool randomized;

	// Token: 0x04000567 RID: 1383
	public bool alien;

	// Token: 0x04000568 RID: 1384
	public FactionIdeology[] allowedIdeologies;
}
