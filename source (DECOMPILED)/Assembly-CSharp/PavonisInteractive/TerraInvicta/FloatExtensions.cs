using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007EC RID: 2028
	public static class FloatExtensions
	{
		// Token: 0x06004980 RID: 18816 RVA: 0x001ECA9F File Offset: 0x001EAC9F
		public static string ToPercent(this float inputFloat, string args)
		{
			return FloatExtensions.HandleLocExceptionsPercent(inputFloat.ToString(args));
		}

		// Token: 0x06004981 RID: 18817 RVA: 0x001ECAAE File Offset: 0x001EACAE
		public static string ToPercent(this int inputInt, string args)
		{
			return FloatExtensions.HandleLocExceptionsPercent(inputInt.ToString(args));
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x001ECABD File Offset: 0x001EACBD
		public static string ToPercent(this double inputDouble, string args)
		{
			return FloatExtensions.HandleLocExceptionsPercent(inputDouble.ToString(args));
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x001ECACC File Offset: 0x001EACCC
		private static string HandleLocExceptionsPercent(string inputString)
		{
			string text = inputString;
			if (Loc.CurrentLanguage == "fr")
			{
				text = text.Replace(" ", "\u00a0");
			}
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (systemLanguage <= SystemLanguage.French)
			{
				if (systemLanguage != SystemLanguage.English)
				{
					if (systemLanguage == SystemLanguage.French)
					{
						string text2 = "[\\u066A]";
						string text3 = "%";
						text = new Regex(text2).Replace(text, text3);
						text = text.Replace(" ", "\u00a0");
					}
				}
				else if (Loc.CurrentLanguage != "fr")
				{
					text = text.Replace(" ", "");
				}
			}
			else if (systemLanguage != SystemLanguage.Norwegian)
			{
				if (systemLanguage == SystemLanguage.Swedish)
				{
					text = text.Replace(" ", "");
				}
			}
			else
			{
				string text4 = "[\\u066A]";
				string text3 = "%";
				text = new Regex(text4).Replace(text, text3);
			}
			return text;
		}
	}
}
