using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002BF RID: 703
public class TIRegionTemplate : TIDataTemplate
{
	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00031FA4 File Offset: 0x000301A4
	public override string displayName
	{
		get
		{
			if (this._displayName == null)
			{
				string text = base.dataName;
				if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains(base.GetType().ToString()))
				{
					string text2 = new StringBuilder(base.GetType().Name).Append(".displayName.").Append(text).ToString();
					if (Loc.T(text2) == text2)
					{
						text = base.dataName.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
					}
				}
				this._displayName = Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName.").Append(text).ToString());
			}
			return this._displayName;
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x06000A44 RID: 2628 RVA: 0x00032080 File Offset: 0x00030280
	public string displayNameSentIn
	{
		get
		{
			if (this._displayNameSentIn == null)
			{
				string text = base.dataName;
				if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains(base.GetType().ToString()))
				{
					string text2 = new StringBuilder(base.GetType().Name).Append(".displayNameSentIn.").Append(text).ToString();
					if (Loc.T(text2) == text2)
					{
						text = base.dataName.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
					}
				}
				this._displayNameSentIn = Loc.T(new StringBuilder(base.GetType().Name).Append(".displayNameSentIn.").Append(text).ToString());
			}
			return this._displayNameSentIn;
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0003215C File Offset: 0x0003035C
	public string displayNameSentOf
	{
		get
		{
			if (this._displayNameSentOf == null)
			{
				string text = base.dataName;
				if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains(base.GetType().ToString()))
				{
					string text2 = new StringBuilder(base.GetType().Name).Append(".displayNameSentOf.").Append(text).ToString();
					if (Loc.T(text2) == text2)
					{
						text = base.dataName.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
					}
				}
				this._displayNameSentOf = Loc.T(new StringBuilder(base.GetType().Name).Append(".displayNameSentOf.").Append(text).ToString());
			}
			return this._displayNameSentOf;
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00032238 File Offset: 0x00030438
	public string fighterSquadronName
	{
		get
		{
			if (this._fighterSquadronName == null)
			{
				string text = base.dataName;
				if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains(base.GetType().ToString()))
				{
					string text2 = new StringBuilder(base.GetType().Name).Append(".STOFighterName.").Append(text).ToString();
					if (Loc.T(text2) == text2)
					{
						text = base.dataName.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
					}
				}
				this._fighterSquadronName = Loc.T(new StringBuilder(base.GetType().Name).Append(".STOFighterName.").Append(text).ToString());
			}
			return this._fighterSquadronName;
		}
	}

	// Token: 0x06000A47 RID: 2631 RVA: 0x00032314 File Offset: 0x00030514
	public override bool IsValid(out string error)
	{
		error = string.Empty;
		float? num = this.afr;
		float num2 = 0f;
		if ((num.GetValueOrDefault() > num2) & (num != null))
		{
			if (string.IsNullOrEmpty(this.acc_afr))
			{
				error += "Need AFR Accent";
			}
			string[] array = this.afrPersonal;
			bool flag;
			if (array == null)
			{
				flag = true;
			}
			else
			{
				flag = array.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag)
			{
				error += "Need AFR personal namelist";
			}
			string[] array2 = this.afrFamily;
			bool flag2;
			if (array2 == null)
			{
				flag2 = true;
			}
			else
			{
				flag2 = array2.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag2)
			{
				error += "Need AFR family namelist";
			}
		}
		num = this.asi;
		num2 = 0f;
		if ((num.GetValueOrDefault() > num2) & (num != null))
		{
			if (string.IsNullOrEmpty(this.acc_asi))
			{
				error += "Need ASI Accent";
			}
			string[] array3 = this.asiPersonal;
			bool flag3;
			if (array3 == null)
			{
				flag3 = true;
			}
			else
			{
				flag3 = array3.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag3)
			{
				error += "Need ASI personal namelist";
			}
			string[] array4 = this.asiFamily;
			bool flag4;
			if (array4 == null)
			{
				flag4 = true;
			}
			else
			{
				flag4 = array4.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag4)
			{
				error += "Need ASI family namelist";
			}
		}
		num = this.eas;
		num2 = 0f;
		if ((num.GetValueOrDefault() > num2) & (num != null))
		{
			if (string.IsNullOrEmpty(this.acc_eas))
			{
				error += "Need EAS Accent";
			}
			string[] array5 = this.easPersonal;
			bool flag5;
			if (array5 == null)
			{
				flag5 = true;
			}
			else
			{
				flag5 = array5.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag5)
			{
				error += "Need EAS personal namelist";
			}
			string[] array6 = this.easFamily;
			bool flag6;
			if (array6 == null)
			{
				flag6 = true;
			}
			else
			{
				flag6 = array6.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag6)
			{
				error += "Need EAS family namelist";
			}
		}
		num = this.eur;
		num2 = 0f;
		if ((num.GetValueOrDefault() > num2) & (num != null))
		{
			if (string.IsNullOrEmpty(this.acc_eur))
			{
				error += "Need EUR Accent";
			}
			string[] array7 = this.eurPersonal;
			bool flag7;
			if (array7 == null)
			{
				flag7 = true;
			}
			else
			{
				flag7 = array7.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag7)
			{
				error += "Need EUR personal namelist";
			}
			string[] array8 = this.eurFamily;
			bool flag8;
			if (array8 == null)
			{
				flag8 = true;
			}
			else
			{
				flag8 = array8.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag8)
			{
				error += "Need EUR family namelist";
			}
		}
		num = this.his;
		num2 = 0f;
		if ((num.GetValueOrDefault() > num2) & (num != null))
		{
			if (string.IsNullOrEmpty(this.acc_his))
			{
				error += "Need HIS Accent";
			}
			string[] array9 = this.hisPersonal;
			bool flag9;
			if (array9 == null)
			{
				flag9 = true;
			}
			else
			{
				flag9 = array9.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag9)
			{
				error += "Need HIS personal namelist";
			}
			string[] array10 = this.hisFamily;
			bool flag10;
			if (array10 == null)
			{
				flag10 = true;
			}
			else
			{
				flag10 = array10.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag10)
			{
				error += "Need HIS family namelist";
			}
		}
		num = this.oce;
		num2 = 0f;
		if ((num.GetValueOrDefault() > num2) & (num != null))
		{
			if (string.IsNullOrEmpty(this.acc_oce))
			{
				error += "Need OCE Accent";
			}
			string[] array11 = this.ocePersonal;
			bool flag11;
			if (array11 == null)
			{
				flag11 = true;
			}
			else
			{
				flag11 = array11.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag11)
			{
				error += "Need OCE personal namelist";
			}
			string[] array12 = this.oceFamily;
			bool flag12;
			if (array12 == null)
			{
				flag12 = true;
			}
			else
			{
				flag12 = array12.All<string>((string x) => string.IsNullOrEmpty(x));
			}
			if (flag12)
			{
				error += "Need OCE family namelist";
			}
		}
		if (error != string.Empty)
		{
			error = base.dataName + " ERROR: " + error;
			return false;
		}
		return true;
	}

	// Token: 0x06000A48 RID: 2632 RVA: 0x000327D4 File Offset: 0x000309D4
	public string accent(CouncilorAncestry ancestry)
	{
		switch (ancestry)
		{
		case CouncilorAncestry.African:
			return this.acc_afr;
		case CouncilorAncestry.Asian:
			return this.acc_asi;
		case CouncilorAncestry.EastAsian:
			return this.acc_eas;
		case CouncilorAncestry.European:
			return this.acc_eur;
		case CouncilorAncestry.Hispanic:
			return this.acc_his;
		case CouncilorAncestry.Oceanic:
			return this.acc_oce;
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000A49 RID: 2633 RVA: 0x00032834 File Offset: 0x00030A34
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIRegionState>();
		}
		return tigameState;
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00032858 File Offset: 0x00030A58
	public float baseBoostPerYear_dekatons
	{
		get
		{
			return (this.boostPerYear_tons * TemplateManager.global.spaceResourceToTons).GetValueOrDefault();
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000328A1 File Offset: 0x00030AA1
	public List<string> illustrationPaths
	{
		get
		{
			return this.illustrationPathStrs.Where<string>((string x) => !string.IsNullOrEmpty(x)).ToList<string>();
		}
	}

	// Token: 0x04000852 RID: 2130
	public string mapRegionName;

	// Token: 0x04000853 RID: 2131
	public float population_Millions;

	// Token: 0x04000854 RID: 2132
	public bool mining;

	// Token: 0x04000855 RID: 2133
	public bool oilResource;

	// Token: 0x04000856 RID: 2134
	public bool coreEco;

	// Token: 0x04000857 RID: 2135
	public bool oilCapable;

	// Token: 0x04000858 RID: 2136
	public bool mineCapable;

	// Token: 0x04000859 RID: 2137
	public EnvironmentType environment = EnvironmentType.Standard;

	// Token: 0x0400085A RID: 2138
	public float annualPopGrowthModifier;

	// Token: 0x0400085B RID: 2139
	public float? boostPerYear_tons;

	// Token: 0x0400085C RID: 2140
	public int? missionControl;

	// Token: 0x0400085D RID: 2141
	public WorldOceanType worldOcean;

	// Token: 0x0400085E RID: 2142
	public float? afr;

	// Token: 0x0400085F RID: 2143
	public float? asi;

	// Token: 0x04000860 RID: 2144
	public float? eas;

	// Token: 0x04000861 RID: 2145
	public float? eur;

	// Token: 0x04000862 RID: 2146
	public float? his;

	// Token: 0x04000863 RID: 2147
	public float? oce;

	// Token: 0x04000864 RID: 2148
	public string[] afrPersonal;

	// Token: 0x04000865 RID: 2149
	public string[] afrFamily;

	// Token: 0x04000866 RID: 2150
	public float[] afrWeight;

	// Token: 0x04000867 RID: 2151
	public string[] asiPersonal;

	// Token: 0x04000868 RID: 2152
	public string[] asiFamily;

	// Token: 0x04000869 RID: 2153
	public float[] asiWeight;

	// Token: 0x0400086A RID: 2154
	public string[] easPersonal;

	// Token: 0x0400086B RID: 2155
	public string[] easFamily;

	// Token: 0x0400086C RID: 2156
	public float[] easWeight;

	// Token: 0x0400086D RID: 2157
	public string[] eurPersonal;

	// Token: 0x0400086E RID: 2158
	public string[] eurFamily;

	// Token: 0x0400086F RID: 2159
	public float[] eurWeight;

	// Token: 0x04000870 RID: 2160
	public string[] hisPersonal;

	// Token: 0x04000871 RID: 2161
	public string[] hisFamily;

	// Token: 0x04000872 RID: 2162
	public float[] hisWeight;

	// Token: 0x04000873 RID: 2163
	public string[] ocePersonal;

	// Token: 0x04000874 RID: 2164
	public string[] oceFamily;

	// Token: 0x04000875 RID: 2165
	public float[] oceWeight;

	// Token: 0x04000876 RID: 2166
	public string language;

	// Token: 0x04000877 RID: 2167
	public string acc_afr;

	// Token: 0x04000878 RID: 2168
	public string acc_asi;

	// Token: 0x04000879 RID: 2169
	public string acc_eas;

	// Token: 0x0400087A RID: 2170
	public string acc_eur;

	// Token: 0x0400087B RID: 2171
	public string acc_his;

	// Token: 0x0400087C RID: 2172
	public string acc_oce;

	// Token: 0x0400087D RID: 2173
	public List<string> illustrationPathStrs = new List<string>();

	// Token: 0x0400087E RID: 2174
	public string occupyingNation;

	// Token: 0x0400087F RID: 2175
	public float occupationValue;

	// Token: 0x04000880 RID: 2176
	public int? nuclearDetonations;

	// Token: 0x04000881 RID: 2177
	public RegionalHeadwear asi_RegionalHeadwear;

	// Token: 0x04000882 RID: 2178
	private string _displayNameSentIn;

	// Token: 0x04000883 RID: 2179
	private string _displayNameSentOf;

	// Token: 0x04000884 RID: 2180
	private string _fighterSquadronName;
}
