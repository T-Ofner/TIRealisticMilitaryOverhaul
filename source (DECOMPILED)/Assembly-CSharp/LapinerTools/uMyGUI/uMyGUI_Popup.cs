using System;
using System.Collections;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Modding;
using TMPro;
using UnityEngine;

namespace LapinerTools.uMyGUI
{
	// Token: 0x0200051E RID: 1310
	public class uMyGUI_Popup : MonoBehaviour
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600207D RID: 8317 RVA: 0x000A8874 File Offset: 0x000A6A74
		// (remove) Token: 0x0600207E RID: 8318 RVA: 0x000A88AC File Offset: 0x000A6AAC
		public event Action OnShow;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600207F RID: 8319 RVA: 0x000A88E4 File Offset: 0x000A6AE4
		// (remove) Token: 0x06002080 RID: 8320 RVA: 0x000A891C File Offset: 0x000A6B1C
		public event Action OnHide;

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x000A8951 File Offset: 0x000A6B51
		public virtual bool IsShown
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000A895E File Offset: 0x000A6B5E
		// (set) Token: 0x06002083 RID: 8323 RVA: 0x000A8966 File Offset: 0x000A6B66
		public virtual bool DestroyOnHide { get; set; }

		// Token: 0x06002084 RID: 8324 RVA: 0x000A8970 File Offset: 0x000A6B70
		public virtual void Show()
		{
			TMP_Text tmp_Text = this.loadingText;
			if (tmp_Text != null)
			{
				tmp_Text.SetText(ModManager.checkedForModUpdates ? Loc.T("UI.StartScreen.Loading") : Loc.T("UI.StartScreen.Mods.Checking"));
			}
			base.gameObject.transform.SetAsLastSibling();
			base.gameObject.SetActive(true);
			if (this.OnShow != null)
			{
				this.OnShow();
			}
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000A89DC File Offset: 0x000A6BDC
		public virtual void Hide()
		{
			base.gameObject.SetActive(false);
			if (this.OnHide != null)
			{
				this.OnHide();
			}
			if (this.DestroyOnHide && this.m_createFrame != Time.frameCount && uMyGUI_PopupManager.IsInstanceSet)
			{
				uMyGUI_PopupManager.Instance.StartCoroutine(this.DestroyOnEndOfFrame());
			}
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000A8A35 File Offset: 0x000A6C35
		protected virtual void Awake()
		{
			this.m_createFrame = Time.frameCount;
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000A8A42 File Offset: 0x000A6C42
		protected virtual void Start()
		{
			Loc.SwapFonts(base.gameObject);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000A8A4F File Offset: 0x000A6C4F
		protected IEnumerator DestroyOnEndOfFrame()
		{
			yield return new WaitForEndOfFrame();
			if (uMyGUI_PopupManager.IsInstanceSet)
			{
				uMyGUI_PopupManager.Instance.RemovePopup(this);
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
			yield break;
		}

		// Token: 0x040018D2 RID: 6354
		public TMP_Text loadingText;

		// Token: 0x040018D4 RID: 6356
		protected int m_createFrame;
	}
}
