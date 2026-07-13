using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020002BE RID: 702
public class TIPriorityPresetTemplate : TIDataTemplate
{
	// Token: 0x06000A33 RID: 2611 RVA: 0x00031604 File Offset: 0x0002F804
	public Dictionary<PriorityType, int> GetAllSettings()
	{
		if (this._settings == null)
		{
			this.SetAllPresets();
		}
		return this._settings.ToDictionary<KeyValuePair<PriorityType, int>, PriorityType, int>((KeyValuePair<PriorityType, int> entry) => entry.Key, (KeyValuePair<PriorityType, int> entry) => entry.Value);
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x00031668 File Offset: 0x0002F868
	public TIPriorityPresetTemplate(string dataNameToSet)
	{
		base.dataName = dataNameToSet;
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x00031677 File Offset: 0x0002F877
	public void SetDisplayName(string displayName)
	{
		this._displayName = displayName;
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x00031680 File Offset: 0x0002F880
	public static void ResetPreset(TIPriorityPresetTemplate template)
	{
		template.economySetting = 0;
		template.welfareSetting = 0;
		template.environmentSetting = 0;
		template.governmentSetting = 0;
		template.knowledgeSetting = 0;
		template.oppressionSetting = 0;
		template.unitySetting = 0;
		template.militarySetting = 0;
		template.spoilsSetting = 0;
		template.boostSetting = 0;
		template.missionControlSetting = 0;
		template.spaceProgramSetting = 0;
		template.foundMilitarySetting = 0;
		template.armySetting = 0;
		template.navySetting = 0;
		template.initNuclearWeaponsSetting = 0;
		template.nuclearProgramSetting = 0;
		template.spaceDefenseSetting = 0;
		template.stoSetting = 0;
		template.initSpaceProgramSetting = 0;
		template.SetAllPresets();
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00031720 File Offset: 0x0002F920
	public static void DuplicatePreset(TIPriorityPresetTemplate templateToCopy, ref TIPriorityPresetTemplate duplicateTemplate)
	{
		duplicateTemplate.economySetting = templateToCopy.economySetting;
		duplicateTemplate.welfareSetting = templateToCopy.welfareSetting;
		duplicateTemplate.environmentSetting = templateToCopy.environmentSetting;
		duplicateTemplate.governmentSetting = templateToCopy.governmentSetting;
		duplicateTemplate.knowledgeSetting = templateToCopy.knowledgeSetting;
		duplicateTemplate.oppressionSetting = templateToCopy.oppressionSetting;
		duplicateTemplate.unitySetting = templateToCopy.unitySetting;
		duplicateTemplate.militarySetting = templateToCopy.militarySetting;
		duplicateTemplate.spoilsSetting = templateToCopy.spoilsSetting;
		duplicateTemplate.boostSetting = templateToCopy.boostSetting;
		duplicateTemplate.missionControlSetting = templateToCopy.missionControlSetting;
		duplicateTemplate.spaceProgramSetting = templateToCopy.spaceProgramSetting;
		duplicateTemplate.foundMilitarySetting = templateToCopy.foundMilitarySetting;
		duplicateTemplate.armySetting = templateToCopy.armySetting;
		duplicateTemplate.navySetting = templateToCopy.navySetting;
		duplicateTemplate.initNuclearWeaponsSetting = templateToCopy.initNuclearWeaponsSetting;
		duplicateTemplate.nuclearProgramSetting = templateToCopy.nuclearProgramSetting;
		duplicateTemplate.spaceDefenseSetting = templateToCopy.spaceDefenseSetting;
		duplicateTemplate.stoSetting = templateToCopy.stoSetting;
		duplicateTemplate.initSpaceProgramSetting = templateToCopy.initSpaceProgramSetting;
		duplicateTemplate.SetAllPresets();
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x00031838 File Offset: 0x0002FA38
	public void SetPreset(PriorityType priority, int value)
	{
		value = Mathf.Clamp(value, 0, 3);
		switch (priority)
		{
		case PriorityType.Economy:
			this.economySetting = value;
			break;
		case PriorityType.Welfare:
			this.welfareSetting = value;
			break;
		case PriorityType.Environment:
			this.environmentSetting = value;
			break;
		case PriorityType.Knowledge:
			this.knowledgeSetting = value;
			break;
		case PriorityType.Government:
			this.governmentSetting = value;
			break;
		case PriorityType.Unity:
			this.unitySetting = value;
			break;
		case PriorityType.Oppression:
			this.oppressionSetting = value;
			break;
		case PriorityType.Funding:
			this.spaceProgramSetting = value;
			break;
		case PriorityType.Spoils:
			this.spoilsSetting = value;
			break;
		case PriorityType.Civilian_InitiateSpaceflightProgram:
			this.initSpaceProgramSetting = value;
			break;
		case PriorityType.LaunchFacilities:
			this.boostSetting = value;
			break;
		case PriorityType.MissionControl:
			this.missionControlSetting = value;
			break;
		case PriorityType.Military_FoundMilitary:
			this.foundMilitarySetting = value;
			break;
		case PriorityType.Military:
			this.militarySetting = value;
			break;
		case PriorityType.Military_BuildArmy:
			this.armySetting = value;
			break;
		case PriorityType.Military_BuildNavy:
			this.navySetting = value;
			break;
		case PriorityType.Military_InitiateNuclearProgram:
			this.initNuclearWeaponsSetting = value;
			break;
		case PriorityType.Military_BuildNuclearWeapons:
			this.nuclearProgramSetting = value;
			break;
		case PriorityType.Military_BuildSpaceDefenses:
			this.spaceDefenseSetting = value;
			break;
		case PriorityType.Military_BuildSTOSquadron:
			this.stoSetting = value;
			break;
		}
		this.SetAllPresets();
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x00031974 File Offset: 0x0002FB74
	public void SetAllPresets()
	{
		Dictionary<PriorityType, int> dictionary = new Dictionary<PriorityType, int>();
		dictionary[PriorityType.Economy] = this.economySetting;
		dictionary[PriorityType.Welfare] = this.welfareSetting;
		dictionary[PriorityType.Environment] = this.environmentSetting;
		dictionary[PriorityType.Knowledge] = this.knowledgeSetting;
		dictionary[PriorityType.Government] = this.governmentSetting;
		dictionary[PriorityType.Military] = this.militarySetting;
		dictionary[PriorityType.Oppression] = this.oppressionSetting;
		dictionary[PriorityType.Spoils] = this.spoilsSetting;
		dictionary[PriorityType.Unity] = this.unitySetting;
		dictionary[PriorityType.LaunchFacilities] = this.boostSetting;
		dictionary[PriorityType.MissionControl] = this.missionControlSetting;
		dictionary[PriorityType.Funding] = this.spaceProgramSetting;
		dictionary[PriorityType.Military_FoundMilitary] = this.foundMilitarySetting;
		dictionary[PriorityType.Military_BuildArmy] = this.armySetting;
		dictionary[PriorityType.Military_BuildNavy] = this.navySetting;
		dictionary[PriorityType.Military_InitiateNuclearProgram] = this.initNuclearWeaponsSetting;
		dictionary[PriorityType.Military_BuildSTOSquadron] = this.stoSetting;
		dictionary[PriorityType.Military_BuildSpaceDefenses] = this.spaceDefenseSetting;
		dictionary[PriorityType.Military_BuildNuclearWeapons] = this.nuclearProgramSetting;
		dictionary[PriorityType.Civilian_InitiateSpaceflightProgram] = this.initSpaceProgramSetting;
		this._settings = dictionary;
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x00031A9B File Offset: 0x0002FC9B
	public int GetPreset(PriorityType priority)
	{
		if (this._settings == null)
		{
			this.SetAllPresets();
		}
		return this._settings[priority];
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00031AB7 File Offset: 0x0002FCB7
	public TIFactionState assignToFaction
	{
		get
		{
			return GameStateManager.FindByTemplate<TIFactionState>(this.factionName, false);
		}
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00031AC8 File Offset: 0x0002FCC8
	public bool ValidPreset_Global()
	{
		if (!string.IsNullOrEmpty(this.displayName) && this.displayName.Length > 0)
		{
			return this._settings.Values.Any<int>((int x) => x > 0 && x <= 3);
		}
		return false;
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00031B21 File Offset: 0x0002FD21
	public int TotalWeights
	{
		get
		{
			return Math.Max(1, this._settings.Sum<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value));
		}
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x00031B54 File Offset: 0x0002FD54
	protected bool ValidPresetForNation(TINationState nation)
	{
		if (this.deleted)
		{
			return false;
		}
		if (this._settings == null)
		{
			this.SetAllPresets();
		}
		foreach (PriorityType priorityType in this._settings.Keys)
		{
			if (this.GetPreset(priorityType) > 0 && nation.ValidPriority(priorityType))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x00031BD8 File Offset: 0x0002FDD8
	public bool ValidPresetForFaction(TIFactionState faction)
	{
		if (faction == null && !this.nationalAIOption)
		{
			return false;
		}
		TIFactionState assignToFaction = this.assignToFaction;
		return (!(faction != null) || !(assignToFaction != null) || !(assignToFaction != faction)) && !this.deleted;
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x00031C27 File Offset: 0x0002FE27
	public bool ValidPreset(TINationState nation, TIFactionState faction = null)
	{
		return this.ValidPresetForFaction(faction) && this.ValidPresetForNation(nation);
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x00031C3C File Offset: 0x0002FE3C
	public bool CheckArgumentsForOnlyThreeValues(int testValue, int ignoreValue1, int ignoreValue2, params object[] args)
	{
		foreach (object obj in args)
		{
			if ((int)obj != testValue && (int)obj != ignoreValue1 && (int)obj != ignoreValue2)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x00031C7C File Offset: 0x0002FE7C
	public bool MatchesPreset(Dictionary<PriorityType, int> presetData, List<PriorityType> skipPriorities)
	{
		bool flag = presetData.Where<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => !skipPriorities.Contains(x.Key)).All<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value == 0 || x.Value == 1);
		bool flag2 = presetData.Where<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => !skipPriorities.Contains(x.Key)).All<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value == 0 || x.Value == 2);
		bool flag3 = presetData.Where<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => !skipPriorities.Contains(x.Key)).All<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value == 0 || x.Value == 3);
		Dictionary<PriorityType, int> dictionary = presetData.ToDictionary<KeyValuePair<PriorityType, int>, PriorityType, int>((KeyValuePair<PriorityType, int> x) => x.Key, (KeyValuePair<PriorityType, int> x) => x.Value);
		if ((from x in this.GetAllSettings()
			where !skipPriorities.Contains(x.Key)
			select x).All<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value == 0 || x.Value == 1) && (flag2 || flag3))
		{
			using (List<PriorityType>.Enumerator enumerator = dictionary.Keys.ToList<PriorityType>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PriorityType priorityType = enumerator.Current;
					if (dictionary[priorityType] > 0)
					{
						dictionary[priorityType] = 1;
					}
				}
				goto IL_02AB;
			}
		}
		if ((from x in this.GetAllSettings()
			where !skipPriorities.Contains(x.Key)
			select x).All<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value == 0 || x.Value == 2) && (flag || flag3))
		{
			using (List<PriorityType>.Enumerator enumerator = dictionary.Keys.ToList<PriorityType>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PriorityType priorityType2 = enumerator.Current;
					if (dictionary[priorityType2] > 0)
					{
						dictionary[priorityType2] = 2;
					}
				}
				goto IL_02AB;
			}
		}
		if ((from x in this.GetAllSettings()
			where !skipPriorities.Contains(x.Key)
			select x).All<KeyValuePair<PriorityType, int>>((KeyValuePair<PriorityType, int> x) => x.Value == 0 || x.Value == 3) && (flag || flag2))
		{
			foreach (PriorityType priorityType3 in dictionary.Keys.ToList<PriorityType>())
			{
				if (dictionary[priorityType3] > 0)
				{
					dictionary[priorityType3] = 3;
				}
			}
		}
		IL_02AB:
		foreach (PriorityType priorityType4 in Enums.PriorityTypes)
		{
			if (!skipPriorities.Contains(priorityType4) && this.GetPreset(priorityType4) != dictionary[priorityType4])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000839 RID: 2105
	public bool nationalAIOption;

	// Token: 0x0400083A RID: 2106
	public string factionName;

	// Token: 0x0400083B RID: 2107
	public int economySetting;

	// Token: 0x0400083C RID: 2108
	public int welfareSetting;

	// Token: 0x0400083D RID: 2109
	public int environmentSetting;

	// Token: 0x0400083E RID: 2110
	public int knowledgeSetting;

	// Token: 0x0400083F RID: 2111
	public int governmentSetting;

	// Token: 0x04000840 RID: 2112
	public int unitySetting;

	// Token: 0x04000841 RID: 2113
	public int oppressionSetting;

	// Token: 0x04000842 RID: 2114
	public int spaceProgramSetting;

	// Token: 0x04000843 RID: 2115
	public int spoilsSetting;

	// Token: 0x04000844 RID: 2116
	public int initSpaceProgramSetting;

	// Token: 0x04000845 RID: 2117
	public int boostSetting;

	// Token: 0x04000846 RID: 2118
	public int missionControlSetting;

	// Token: 0x04000847 RID: 2119
	public int foundMilitarySetting;

	// Token: 0x04000848 RID: 2120
	public int militarySetting;

	// Token: 0x04000849 RID: 2121
	public int armySetting;

	// Token: 0x0400084A RID: 2122
	public int navySetting;

	// Token: 0x0400084B RID: 2123
	public int initNuclearWeaponsSetting;

	// Token: 0x0400084C RID: 2124
	public int nuclearProgramSetting;

	// Token: 0x0400084D RID: 2125
	public int spaceDefenseSetting;

	// Token: 0x0400084E RID: 2126
	public int stoSetting;

	// Token: 0x0400084F RID: 2127
	public bool customDesign;

	// Token: 0x04000850 RID: 2128
	public bool deleted;

	// Token: 0x04000851 RID: 2129
	private Dictionary<PriorityType, int> _settings;
}
