using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000861 RID: 2145
	public class HabInfoListItem : MonoBehaviour
	{
		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06004F6B RID: 20331 RVA: 0x00223995 File Offset: 0x00221B95
		public HorizontalLayoutGroup Group
		{
			get
			{
				return this.group;
			}
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x0022399D File Offset: 0x00221B9D
		private void Awake()
		{
			this.Init();
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x002239A5 File Offset: 0x00221BA5
		private void Start()
		{
			this.Init();
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x002239AD File Offset: 0x00221BAD
		private void Init()
		{
			if (this.hasInit)
			{
				return;
			}
			this.CacheComponents();
			this.hasInit = true;
		}

		// Token: 0x06004F6F RID: 20335 RVA: 0x002239C5 File Offset: 0x00221BC5
		private void CacheComponents()
		{
			this.group = base.GetComponent<HorizontalLayoutGroup>();
			this.text = base.gameObject.GetComponentOnChild<TMP_Text>("Text");
		}

		// Token: 0x06004F70 RID: 20336 RVA: 0x002239E9 File Offset: 0x00221BE9
		public void IgnoreSetText()
		{
			this.ignoreSetText = true;
		}

		// Token: 0x06004F71 RID: 20337 RVA: 0x002239F2 File Offset: 0x00221BF2
		public void SetText(float value)
		{
			this.SetText((value != 0f) ? value.ToString() : "-");
		}

		// Token: 0x06004F72 RID: 20338 RVA: 0x00223A10 File Offset: 0x00221C10
		public void SetText(string text)
		{
			if (!this.hasInit)
			{
				this.Init();
			}
			if (this.ignoreSetText)
			{
				return;
			}
			this.text.text = text;
		}

		// Token: 0x06004F73 RID: 20339 RVA: 0x00223A35 File Offset: 0x00221C35
		public string GetText()
		{
			return this.text.text;
		}

		// Token: 0x06004F74 RID: 20340 RVA: 0x00223A42 File Offset: 0x00221C42
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x06004F75 RID: 20341 RVA: 0x00223A50 File Offset: 0x00221C50
		public void Show()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x040032C2 RID: 12994
		private bool hasInit;

		// Token: 0x040032C3 RID: 12995
		private HorizontalLayoutGroup group;

		// Token: 0x040032C4 RID: 12996
		private TMP_Text text;

		// Token: 0x040032C5 RID: 12997
		private bool ignoreSetText;
	}
}
