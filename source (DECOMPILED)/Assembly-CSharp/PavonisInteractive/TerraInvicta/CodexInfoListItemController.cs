using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B0 RID: 2224
	public class CodexInfoListItemController : MonoBehaviour
	{
		// Token: 0x060054D7 RID: 21719 RVA: 0x002684E7 File Offset: 0x002666E7
		public void Init(CodexController controller, TICodexEntryTemplate codexTemplate, int locIndex)
		{
			this.usingTemplate = false;
			this.controller = controller;
			this.template = codexTemplate;
			this.locTextIndex = locIndex;
			this.templateImagePath = string.Empty;
		}

		// Token: 0x060054D8 RID: 21720 RVA: 0x00268510 File Offset: 0x00266710
		public void InitCodexTemplateItemWithIcon(CodexController controller, TICodexEntryTemplate codexTemplate, string templateText, string iconPath)
		{
			this.usingTemplate = true;
			this.controller = controller;
			this.template = codexTemplate;
			this.templateOverrideString = templateText;
			this.templateImagePath = iconPath;
			this.titleContainer.SetActive(false);
			this.infoIllustration.gameObject.SetActive(false);
		}

		// Token: 0x060054D9 RID: 21721 RVA: 0x00268560 File Offset: 0x00266760
		public void InitCodexTemplateItem(CodexController controller, TICodexEntryTemplate codexTemplate, string templateText)
		{
			this.usingTemplate = true;
			this.controller = controller;
			this.template = codexTemplate;
			this.templateOverrideString = templateText;
			this.templateImagePath = "";
			this.titleContainer.SetActive(false);
			this.infoIllustration.gameObject.SetActive(false);
		}

		// Token: 0x060054DA RID: 21722 RVA: 0x002685B4 File Offset: 0x002667B4
		public void UpdateListItem()
		{
			if (!this.usingTemplate)
			{
				if (this.locTextIndex == 0)
				{
					this.titleContainer.SetActive(true);
					this.title.SetText(this.template.titleText);
					TICodexEntryTemplate ticodexEntryTemplate = this.controller.allCodexEntries.FirstOrDefault<TICodexEntryTemplate>((TICodexEntryTemplate x) => x.index == Mathf.Floor(this.template.index));
					if (ticodexEntryTemplate != null)
					{
						this.subTitle.SetText(ticodexEntryTemplate.titleText);
					}
					this.subTitle.gameObject.SetActive(!this.template.mainTopic && ticodexEntryTemplate != null);
					if (!string.IsNullOrEmpty(this.template.illustrationPath))
					{
						this.infoIllustration.gameObject.SetActive(true);
						GameControl.assetLoader.LoadAssetForImageAssignment(this.template.illustrationPath, this.infoIllustration);
					}
					else
					{
						this.infoIllustration.gameObject.SetActive(false);
					}
				}
				else
				{
					this.infoIllustration.gameObject.SetActive(false);
					this.titleContainer.SetActive(false);
				}
				string text = new StringBuilder(this.template.locPath).Append(this.locTextIndex.ToString()).ToString();
				string text2 = Loc.T(text);
				if (text2.Contains("<LOC,"))
				{
					text = text2.Split(this.locTagSeparator, StringSplitOptions.None)[1].Split(this.locTagEndSeparator, StringSplitOptions.None)[0];
				}
				List<string> list = new List<string>();
				int num = 0;
				using (List<string>.Enumerator enumerator = this.template.textParams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!string.IsNullOrEmpty(enumerator.Current))
						{
							list.Add(this.template.textParamToStrValue(num++).ToString());
						}
					}
				}
				string text3 = text;
				object[] array = list.ToArray();
				string text4 = Loc.T(text3, array);
				this.infoText.SetText(text4);
				if (!string.IsNullOrEmpty(this.template.imgPath) && this.locTextIndex == 0)
				{
					this.titleImage.gameObject.SetActive(true);
					this.infoImage.gameObject.SetActive(false);
					GameControl.assetLoader.LoadAssetForImageAssignment(this.template.imgPath, this.titleImage);
					return;
				}
				this.titleImage.gameObject.SetActive(false);
				this.infoImage.gameObject.SetActive(false);
				this.infoImage.sprite = null;
				return;
			}
			else
			{
				this.infoText.SetText(this.templateOverrideString);
				if (this.templateImagePath != null && this.templateImagePath != "")
				{
					this.infoImage.gameObject.SetActive(true);
					GameControl.assetLoader.LoadAssetForImageAssignment(this.templateImagePath, this.infoImage);
					return;
				}
				this.infoImage.gameObject.SetActive(false);
				this.infoImage.sprite = null;
				return;
			}
		}

		// Token: 0x04003AF0 RID: 15088
		public CodexController controller;

		// Token: 0x04003AF1 RID: 15089
		public TICodexEntryTemplate template;

		// Token: 0x04003AF2 RID: 15090
		public int locTextIndex;

		// Token: 0x04003AF3 RID: 15091
		public TMP_Text infoText;

		// Token: 0x04003AF4 RID: 15092
		public Image infoImage;

		// Token: 0x04003AF5 RID: 15093
		public Image titleImage;

		// Token: 0x04003AF6 RID: 15094
		public Image infoIllustration;

		// Token: 0x04003AF7 RID: 15095
		public TMP_Text title;

		// Token: 0x04003AF8 RID: 15096
		public TMP_Text subTitle;

		// Token: 0x04003AF9 RID: 15097
		public GameObject titleContainer;

		// Token: 0x04003AFA RID: 15098
		public bool usingTemplate;

		// Token: 0x04003AFB RID: 15099
		public string templateOverrideString;

		// Token: 0x04003AFC RID: 15100
		public string templateImagePath;

		// Token: 0x04003AFD RID: 15101
		private readonly string[] locTagSeparator = new string[] { "<LOC," };

		// Token: 0x04003AFE RID: 15102
		private readonly string[] locTagEndSeparator = new string[] { ">" };
	}
}
