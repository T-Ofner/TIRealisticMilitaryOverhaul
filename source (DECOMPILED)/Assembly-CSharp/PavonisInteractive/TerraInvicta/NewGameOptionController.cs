using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007FE RID: 2046
	public class NewGameOptionController : MonoBehaviour
	{
		// Token: 0x060049F8 RID: 18936 RVA: 0x001EF31C File Offset: 0x001ED51C
		public void InitWithMetaTemplateCategory(string category)
		{
			base.gameObject.name = category;
			this.optionName.text = Loc.T(new StringBuilder("UI.StartScreen.").Append(category).ToString());
			this.templateOptions.Clear();
			foreach (TIMetaTemplate timetaTemplate in TemplateManager.IterateByClass<TIMetaTemplate>(true))
			{
				if (timetaTemplate.isNewCampaignOption && timetaTemplate.newCampaignOptionCategory == category && (timetaTemplate.listPriority != 999 || Application.isEditor))
				{
					this.templateOptions.Add(timetaTemplate);
				}
			}
			this.optionDropdown.options.Clear();
			if (Application.isEditor && category == "SolarSystem")
			{
				this.templateOptions = this.templateOptions.OrderByDescending<TIMetaTemplate, int>((TIMetaTemplate x) => x.listPriority).ToList<TIMetaTemplate>();
			}
			else
			{
				this.templateOptions = this.templateOptions.OrderBy<TIMetaTemplate, int>((TIMetaTemplate x) => x.listPriority).ToList<TIMetaTemplate>();
			}
			this.optionDropdown.captionText.text = this.templateOptions[0].displayNameCurrentForStartScreen();
			foreach (TIMetaTemplate timetaTemplate2 in this.templateOptions)
			{
				TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
				optionData.text = timetaTemplate2.displayNameCurrentForStartScreen();
				this.optionDropdown.options.Add(optionData);
			}
			if (!Application.isEditor && category == "SolarSystem")
			{
				this.optionDropdown.SetValueWithoutNotify(Mathf.Min(2, this.optionDropdown.options.Count));
			}
			this.OnDropdownOptionSelected();
		}

		// Token: 0x060049F9 RID: 18937 RVA: 0x001EF524 File Offset: 0x001ED724
		public void OnDropdownOptionSelected()
		{
			this.controller.UpdateStartOptions(base.gameObject.name, this.templateOptions[this.optionDropdown.value]);
		}

		// Token: 0x04002AE3 RID: 10979
		public TMP_Text optionName;

		// Token: 0x04002AE4 RID: 10980
		public TMP_Dropdown optionDropdown;

		// Token: 0x04002AE5 RID: 10981
		public List<TIMetaTemplate> templateOptions = new List<TIMetaTemplate>();

		// Token: 0x04002AE6 RID: 10982
		public StartMenuController controller;
	}
}
