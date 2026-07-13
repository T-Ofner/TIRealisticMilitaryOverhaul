using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006FA RID: 1786
	public class SpaceAssetNameParser : INamelistParser<SpaceAssetName>
	{
		// Token: 0x06002A47 RID: 10823 RVA: 0x000E5982 File Offset: 0x000E3B82
		public SpaceAssetName ParseKey(string[] values)
		{
			return new SpaceAssetName(values[0], values[1]);
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x000E5990 File Offset: 0x000E3B90
		public NamelistEntry ParseEntry(string[] values)
		{
			TILocalizationTemplate currentLocalizationTemplate = Loc.currentLocalizationTemplate;
			if (currentLocalizationTemplate != null && values.Length > currentLocalizationTemplate.nameListOffset + 2)
			{
				string text = values[2 + currentLocalizationTemplate.nameListOffset];
				if (!string.IsNullOrEmpty(text))
				{
					return new NamelistEntry(text, 1);
				}
			}
			return new NamelistEntry(values[2], 1);
		}
	}
}
