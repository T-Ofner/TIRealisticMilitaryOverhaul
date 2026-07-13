using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002AB RID: 683
public interface IPolicyOption
{
	// Token: 0x06000969 RID: 2409
	string templateName();

	// Token: 0x0600096A RID: 2410
	string GetDisplayName();

	// Token: 0x0600096B RID: 2411
	string GetDescription();

	// Token: 0x0600096C RID: 2412
	string GetTargetSelectionHeaderText();

	// Token: 0x0600096D RID: 2413
	string GetResponsePrompt(TINationState policyNation, TINationState respondingNation, TIGameState policyTarget);

	// Token: 0x0600096E RID: 2414
	IList<TIGameState> GetPossibleTargets(TINationState policyTarget);

	// Token: 0x0600096F RID: 2415
	void OnPassage(TINationState enactingNation, TIGameState policyTarget);

	// Token: 0x06000970 RID: 2416
	bool Allowed(TINationState nation);

	// Token: 0x06000971 RID: 2417
	bool RequiresTargets();

	// Token: 0x06000972 RID: 2418
	bool RequiresTargetConfirm();

	// Token: 0x06000973 RID: 2419
	void OnConfirm(TINationState enactingNation, TIGameState policyTarget);

	// Token: 0x06000974 RID: 2420
	int Importance(TINationState enactingNation, TIGameState policyTarget);

	// Token: 0x06000975 RID: 2421
	bool HandledAtFactionLevel();

	// Token: 0x06000976 RID: 2422
	bool ImprovesRelations();

	// Token: 0x06000977 RID: 2423
	bool DegradesRelations();

	// Token: 0x06000978 RID: 2424
	bool WeakensNation();
}
