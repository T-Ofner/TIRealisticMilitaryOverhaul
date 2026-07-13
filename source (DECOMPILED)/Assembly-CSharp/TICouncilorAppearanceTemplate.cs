using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000177 RID: 375
public class TICouncilorAppearanceTemplate : TIDataTemplate
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x0600057E RID: 1406 RVA: 0x00019A44 File Offset: 0x00017C44
	public List<TICouncilorTypeTemplate> allowedJobs
	{
		get
		{
			List<TICouncilorTypeTemplate> list = new List<TICouncilorTypeTemplate>();
			if (this.allowedJobNames == null || this.allowedJobNames.Count == 0 || this.allowedJobNames[0].ToLowerInvariant() == "all")
			{
				list.AddRange(TemplateManager.IterateByClass<TICouncilorTypeTemplate>(true));
			}
			else
			{
				foreach (string text in this.allowedJobNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TICouncilorTypeTemplate ticouncilorTypeTemplate = TemplateManager.Find<TICouncilorTypeTemplate>(text, false);
						if (ticouncilorTypeTemplate != null && text != "all")
						{
							list.Add(ticouncilorTypeTemplate);
						}
						else
						{
							Log.Error("Bad allowed job entry " + text + " in councilor appearance template " + base.dataName, Array.Empty<object>());
						}
					}
				}
			}
			return list;
		}
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x00019B20 File Offset: 0x00017D20
	public string idleVideo(TICouncilorState councilor)
	{
		if (!councilor.useOldPortrait)
		{
			return this.idleVideoYoung;
		}
		return this.idleVideoOld;
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x00019B37 File Offset: 0x00017D37
	public string portrait(TICouncilorState councilor)
	{
		if (!councilor.useOldPortrait)
		{
			return this.portraitYoung;
		}
		return this.portraitOld;
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x00019B4E File Offset: 0x00017D4E
	public string icon(TICouncilorState councilor)
	{
		if (!councilor.useOldPortrait)
		{
			return this.iconYoung;
		}
		return this.iconOld;
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x00019B68 File Offset: 0x00017D68
	public bool ValidForCharacter(TICouncilorState councilorState, int gameYear, bool requireJobAlignment, bool requireAncestryAlignment, bool requireNotDuplicated)
	{
		if (!this.enable)
		{
			return false;
		}
		if (this.specific_person)
		{
			return false;
		}
		if (councilorState.isAlien && !this.allowedAncestries.Contains(CouncilorAncestry.Alien))
		{
			return false;
		}
		if (!councilorState.isAlien && this.allowedAncestries.Contains(CouncilorAncestry.Alien))
		{
			return false;
		}
		if (!this.allowedGenders.Contains(councilorState.gender))
		{
			return false;
		}
		if (requireJobAlignment && !this.allowedJobs.Contains(councilorState.typeTemplate))
		{
			return false;
		}
		if (requireAncestryAlignment && !this.allowedAncestries.Contains(councilorState.ancestry))
		{
			return false;
		}
		if (gameYear > 0)
		{
			int? num = this.year;
			if ((gameYear < num.GetValueOrDefault()) & (num != null))
			{
				return false;
			}
		}
		if (requireNotDuplicated && TICouncilorAppearanceTemplate.AppearanceTemplatesInUse().Contains(base.dataName))
		{
			return false;
		}
		if (this.regionalHeadwear)
		{
			switch (councilorState.homeRegion.template.asi_RegionalHeadwear)
			{
			case RegionalHeadwear.None:
				return false;
			case RegionalHeadwear.Female:
				if (councilorState.gender != CouncilorGender.Female)
				{
					return false;
				}
				break;
			case RegionalHeadwear.Male:
				if (councilorState.gender != CouncilorGender.Male)
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x00019C7E File Offset: 0x00017E7E
	public static List<string> AppearanceTemplatesInUse()
	{
		return TIGlobalValuesState.GlobalValues.councilorAppearanceTemplatesInUse;
	}

	// Token: 0x0400053E RID: 1342
	public bool enable;

	// Token: 0x0400053F RID: 1343
	public bool specific_person;

	// Token: 0x04000540 RID: 1344
	public string idleVideoYoung;

	// Token: 0x04000541 RID: 1345
	public string idleVideoOld;

	// Token: 0x04000542 RID: 1346
	public string portraitYoung;

	// Token: 0x04000543 RID: 1347
	public string portraitOld;

	// Token: 0x04000544 RID: 1348
	public string iconYoung;

	// Token: 0x04000545 RID: 1349
	public string iconOld;

	// Token: 0x04000546 RID: 1350
	public bool regionalHeadwear;

	// Token: 0x04000547 RID: 1351
	public int? year;

	// Token: 0x04000548 RID: 1352
	public List<CouncilorGender> allowedGenders = new List<CouncilorGender>();

	// Token: 0x04000549 RID: 1353
	public List<CouncilorAncestry> allowedAncestries = new List<CouncilorAncestry>();

	// Token: 0x0400054A RID: 1354
	public List<string> allowedJobNames = new List<string>();

	// Token: 0x0400054B RID: 1355
	public static int ageCutPoint = 55;
}
