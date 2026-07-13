using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002C2 RID: 706
public class TICodexEntryTemplate : TIDataTemplate
{
	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00032925 File Offset: 0x00030B25
	public string titleText
	{
		get
		{
			return Loc.T(new StringBuilder(this.locPath).Append(".Title").ToString());
		}
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x00032948 File Offset: 0x00030B48
	public string textParamToStrValue(int param)
	{
		if (param >= 0 && param < this.textParams.Count)
		{
			TIGlobalConfig global = TemplateManager.global;
			FieldInfo field = global.GetType().GetField(this.textParams[param]);
			if (field != null)
			{
				string text = "Missing";
				object value = field.GetValue(global);
				if (value is double)
				{
					double num = (double)value;
					text = TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false);
				}
				else if (value is float)
				{
					float num2 = (float)value;
					text = TIUtilities.FormatBigOrSmallNumber(num2, 1, 7, 0, false, false);
				}
				else if (value is int)
				{
					int num3 = (int)value;
					text = TIUtilities.FormatBigOrSmallNumber((float)num3, 1, 7, 0, false, false);
				}
				return text;
			}
		}
		return "ERROR, bad param in codex config " + base.dataName;
	}

	// Token: 0x040008A1 RID: 2209
	public float index;

	// Token: 0x040008A2 RID: 2210
	public bool mainTopic;

	// Token: 0x040008A3 RID: 2211
	public string locPath;

	// Token: 0x040008A4 RID: 2212
	public string imgPath;

	// Token: 0x040008A5 RID: 2213
	public string illustrationPath;

	// Token: 0x040008A6 RID: 2214
	public string unlockTech;

	// Token: 0x040008A7 RID: 2215
	public string templateToPull;

	// Token: 0x040008A8 RID: 2216
	public List<string> textParams = new List<string>();
}
