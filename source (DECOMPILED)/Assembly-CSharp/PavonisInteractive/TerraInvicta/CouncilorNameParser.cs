using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006F8 RID: 1784
	public class CouncilorNameParser : INamelistParser<CouncilorName>
	{
		// Token: 0x06002A41 RID: 10817 RVA: 0x000E5894 File Offset: 0x000E3A94
		public CouncilorName ParseKey(string[] values)
		{
			return new CouncilorName(values[0], values[1], values[2]);
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x000E58A4 File Offset: 0x000E3AA4
		public NamelistEntry ParseEntry(string[] values)
		{
			int num;
			if (!int.TryParse(values[3], out num))
			{
				Error.Log("Weight value is not an int: " + values[3], Array.Empty<object>());
				num = 1;
			}
			TILocalizationTemplate currentLocalizationTemplate = Loc.currentLocalizationTemplate;
			if (currentLocalizationTemplate != null && values.Length > currentLocalizationTemplate.nameListOffset + 4)
			{
				string text = values[4 + currentLocalizationTemplate.nameListOffset];
				if (!string.IsNullOrEmpty(text))
				{
					return new NamelistEntry(text, num);
				}
			}
			return new NamelistEntry(values[4], num);
		}
	}
}
