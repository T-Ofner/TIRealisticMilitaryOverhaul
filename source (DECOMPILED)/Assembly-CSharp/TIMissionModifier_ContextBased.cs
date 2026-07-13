using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F1 RID: 497
public abstract class TIMissionModifier_ContextBased : TIMissionModifier
{
	// Token: 0x170000EB RID: 235
	// (get) Token: 0x060006CD RID: 1741 RVA: 0x0002179C File Offset: 0x0001F99C
	public override string displayName
	{
		get
		{
			List<TIEffectTemplate> factionEffectsForContext = TIEffectsState.GetFactionEffectsForContext(this.context, this.sourceFaction);
			if (factionEffectsForContext.Count > 0)
			{
				List<string> list = new List<string>(factionEffectsForContext.Count);
				foreach (TIEffectTemplate tieffectTemplate in factionEffectsForContext)
				{
					list.Add(tieffectTemplate.displayName);
				}
				list = list.Distinct<string>().ToList<string>();
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < list.Count; i++)
				{
					stringBuilder.Append(list[i]);
					if (i < list.Count - 1)
					{
						stringBuilder.Append("/");
					}
					else
					{
						i++;
					}
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}
	}

	// Token: 0x04000600 RID: 1536
	public Context context;

	// Token: 0x04000601 RID: 1537
	public TIFactionState sourceFaction;
}
