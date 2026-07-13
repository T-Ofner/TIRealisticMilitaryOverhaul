using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B6 RID: 438
public class TIMissionCondition_ContactableTarget : TIMissionCondition
{
	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001C9B5 File Offset: 0x0001ABB5
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_ContactableTarget", "TIMissionCondition_ContactableTarget2", "TIMissionCondition_ContactableTarget3" };
		}
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (councilor.isAlien)
		{
			if (possibleTarget.ref_faction.CanContactAlien)
			{
				return "_Pass";
			}
			return this.feedback[0];
		}
		else if (possibleTarget.ref_councilor.isAlien)
		{
			if (councilor.faction.CanContactAlien)
			{
				return "_Pass";
			}
			return this.feedback[0];
		}
		else
		{
			if (councilor.faction == possibleTarget.ref_faction)
			{
				return this.feedback[1];
			}
			if (possibleTarget.ref_faction.ignoreContacts.Contains(councilor.faction))
			{
				return this.feedback[2];
			}
			return "_Pass";
		}
	}
}
