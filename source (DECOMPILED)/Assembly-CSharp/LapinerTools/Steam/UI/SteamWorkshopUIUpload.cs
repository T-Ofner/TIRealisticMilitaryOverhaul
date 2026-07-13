using System;
using System.Collections;
using System.IO;
using LapinerTools.Steam.Data;
using LapinerTools.uMyGUI;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Modding;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LapinerTools.Steam.UI
{
	// Token: 0x0200052F RID: 1327
	public class SteamWorkshopUIUpload : MonoBehaviour
	{
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000B01C3 File Offset: 0x000AE3C3
		public static SteamWorkshopUIUpload Instance
		{
			get
			{
				if (SteamWorkshopUIUpload.s_instance == null)
				{
					SteamWorkshopUIUpload.s_instance = global::UnityEngine.Object.FindObjectOfType<SteamWorkshopUIUpload>();
				}
				return SteamWorkshopUIUpload.s_instance;
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060021A8 RID: 8616 RVA: 0x000B01E4 File Offset: 0x000AE3E4
		// (remove) Token: 0x060021A9 RID: 8617 RVA: 0x000B021C File Offset: 0x000AE41C
		public event Action<string> OnNameSet;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060021AA RID: 8618 RVA: 0x000B0254 File Offset: 0x000AE454
		// (remove) Token: 0x060021AB RID: 8619 RVA: 0x000B028C File Offset: 0x000AE48C
		public event Action<string> OnDescriptionSet;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060021AC RID: 8620 RVA: 0x000B02C4 File Offset: 0x000AE4C4
		// (remove) Token: 0x060021AD RID: 8621 RVA: 0x000B02FC File Offset: 0x000AE4FC
		public event Action<int> OnTagSet;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060021AE RID: 8622 RVA: 0x000B0334 File Offset: 0x000AE534
		// (remove) Token: 0x060021AF RID: 8623 RVA: 0x000B036C File Offset: 0x000AE56C
		public event Action<string> OnIconFilePathSet;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060021B0 RID: 8624 RVA: 0x000B03A4 File Offset: 0x000AE5A4
		// (remove) Token: 0x060021B1 RID: 8625 RVA: 0x000B03DC File Offset: 0x000AE5DC
		public event Action<Texture2D> OnIconTextureSet;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060021B2 RID: 8626 RVA: 0x000B0414 File Offset: 0x000AE614
		// (remove) Token: 0x060021B3 RID: 8627 RVA: 0x000B044C File Offset: 0x000AE64C
		public event Action<WorkshopItemUpdateEventArgs> OnStartedUpload;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060021B4 RID: 8628 RVA: 0x000B0484 File Offset: 0x000AE684
		// (remove) Token: 0x060021B5 RID: 8629 RVA: 0x000B04BC File Offset: 0x000AE6BC
		public event Action<WorkshopItemUpdateEventArgs> OnFinishedUpload;

		// Token: 0x060021B6 RID: 8630 RVA: 0x000B04F4 File Offset: 0x000AE6F4
		public virtual void SetItemData(WorkshopItemUpdate p_itemData)
		{
			this.m_itemData = ((p_itemData != null) ? p_itemData : new WorkshopItemUpdate());
			if (this.m_itemData.Name == null)
			{
				this.m_itemData.Name = "";
			}
			if (this.m_itemData.Description == null)
			{
				this.m_itemData.Description = "";
			}
			if (this.NAME_INPUT != null)
			{
				this.NAME_INPUT.text = this.m_itemData.Name;
			}
			else
			{
				Debug.LogError("SteamWorkshopUIUpload: SetItemData: NAME_INPUT is not set in inspector!");
			}
			if (this.DESCRIPTION_INPUT != null)
			{
				if (!string.IsNullOrEmpty(this.m_itemData.Description))
				{
					base.StartCoroutine(this.SetDescriptionSafe(this.m_itemData.Description));
				}
				else
				{
					this.DESCRIPTION_INPUT.text = "";
				}
			}
			else
			{
				Debug.LogError("SteamWorkshopUIUpload: SetItemData: DESCRIPTION_INPUT is not set in inspector!");
			}
			if (!(this.ICON != null))
			{
				Debug.LogError("SteamWorkshopUIUpload: SetItemData: ICON is not set in inspector!");
				return;
			}
			if (!string.IsNullOrEmpty(this.m_itemData.IconPath))
			{
				base.StartCoroutine(this.LoadIcon(this.m_itemData.IconPath));
				return;
			}
			this.ICON.texture = null;
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000B0624 File Offset: 0x000AE824
		protected virtual void Start()
		{
			SteamMainBase<SteamWorkshopMain>.Instance.OnUploaded += this.ShowSuccessMessage;
			SteamMainBase<SteamWorkshopMain>.Instance.OnError += this.ShowErrorMessage;
			if (this.NAME_INPUT != null)
			{
				this.NAME_INPUT.onEndEdit.AddListener(new UnityAction<string>(this.OnEditName));
			}
			else
			{
				Debug.LogError("SteamWorkshopUIUpload: NAME_INPUT is not set in inspector!");
			}
			if (this.DESCRIPTION_INPUT != null)
			{
				this.DESCRIPTION_INPUT.onEndEdit.AddListener(new UnityAction<string>(this.OnEditDescription));
			}
			else
			{
				Debug.LogError("SteamWorkshopUIUpload: DESCRIPTION_INPUT is not set in inspector!");
			}
			if (this.TagsDropdown != null)
			{
				this.TagsDropdown.options.Clear();
				for (int i = 0; i < ModManager.WorkshopTags.Length - 1; i++)
				{
					this.TagsDropdown.options.Add(new TMP_Dropdown.OptionData(Loc.T(TIUtilities.CombineStrings(new string[]
					{
						"UI.StartScreen.Mods.Tags.",
						i.ToString()
					}))));
				}
				this.TagsDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnEditTag));
			}
			else
			{
				Debug.LogError("SteamWorkshopUIUpload: TagDropdown is not set in inspector!");
			}
			if (this.SCREENSHOT_BUTTON != null)
			{
				this.SCREENSHOT_BUTTON.onClick.AddListener(new UnityAction(this.OnScreenshotButtonClick));
			}
			else
			{
				Debug.LogError("SteamWorkshopUIUpload: SCREENSHOT_BUTTON is not set in inspector!");
			}
			if (this.UPLOAD_BUTTON != null)
			{
				this.UPLOAD_BUTTON.onClick.AddListener(new UnityAction(this.OnUploadButtonClick));
				return;
			}
			Debug.LogError("SteamWorkshopUIUpload: UPLOAD_BUTTON is not set in inspector!");
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000B07CC File Offset: 0x000AE9CC
		protected virtual void LateUpdate()
		{
			if (this.m_improveNavigationFocus)
			{
				EventSystem current = EventSystem.current;
				if (current != null && (current.currentSelectedGameObject == null || !current.currentSelectedGameObject.activeInHierarchy))
				{
					if (current.lastSelectedGameObject != null && current.lastSelectedGameObject.activeInHierarchy)
					{
						current.SetSelectedGameObject(current.lastSelectedGameObject);
						return;
					}
					if (this.NAME_INPUT != null)
					{
						this.NAME_INPUT.Select();
					}
				}
			}
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000B084C File Offset: 0x000AEA4C
		protected virtual void OnDestroy()
		{
			if (this.ICON != null)
			{
				global::UnityEngine.Object.Destroy(this.ICON.texture);
			}
			if (this.m_pendingImageDownload != null)
			{
				this.m_pendingImageDownload.Dispose();
				this.m_pendingImageDownload = null;
			}
			if (SteamMainBase<SteamWorkshopMain>.IsInstanceSet)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.OnUploaded -= this.ShowSuccessMessage;
				SteamMainBase<SteamWorkshopMain>.Instance.OnError -= this.ShowErrorMessage;
			}
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x000B08C6 File Offset: 0x000AEAC6
		protected virtual void OnEditName(string p_name)
		{
			this.m_itemData.Name = p_name;
			this.InvokeEventHandlerSafely<string>(this.OnNameSet, p_name);
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000B08E1 File Offset: 0x000AEAE1
		protected virtual void OnEditDescription(string p_description)
		{
			this.m_itemData.Description = p_description;
			this.InvokeEventHandlerSafely<string>(this.OnDescriptionSet, p_description);
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000B08FC File Offset: 0x000AEAFC
		protected virtual void OnEditTag(int p_tagIndex)
		{
			this.m_itemData.Tags.Clear();
			if (p_tagIndex == 0)
			{
				return;
			}
			this.m_itemData.Tags.Add(ModManager.WorkshopTags[p_tagIndex]);
			this.InvokeEventHandlerSafely<int>(this.OnTagSet, p_tagIndex);
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000B0936 File Offset: 0x000AEB36
		public void OnExplorerHereClicked()
		{
			Application.OpenURL(this.m_itemData.ContentPath);
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000B0948 File Offset: 0x000AEB48
		protected virtual void OnScreenshotButtonClick()
		{
			if (string.IsNullOrEmpty(this.m_itemData.ContentPath))
			{
				this.m_itemData.ContentPath = Path.Combine(Application.persistentDataPath, this.m_itemData.Name);
			}
			string iconFilePath = Path.Combine(this.m_itemData.ContentPath, this.m_itemData.Name + ".png");
			SteamMainBase<SteamWorkshopMain>.Instance.RenderIcon(Camera.main, this.ICON_WIDTH, this.ICON_HEIGHT, iconFilePath, delegate(Texture2D p_renderedIcon)
			{
				this.m_itemData.IconPath = iconFilePath;
				this.InvokeEventHandlerSafely<string>(this.OnIconFilePathSet, iconFilePath);
				if (this.ICON != null)
				{
					this.ICON.texture = p_renderedIcon;
					this.InvokeEventHandlerSafely<Texture2D>(this.OnIconTextureSet, p_renderedIcon);
					return;
				}
				Debug.LogError("SteamWorkshopUIUpload: OnScreenshotButtonClick: ICON is not set in inspector!");
			});
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000B09EC File Offset: 0x000AEBEC
		protected virtual void OnUploadButtonClick()
		{
			if (string.IsNullOrEmpty(this.m_itemData.IconPath))
			{
				string text = Path.Combine(this.m_itemData.ContentPath, this.m_itemData.Name + ".png");
				if (File.Exists(text))
				{
					this.m_itemData.IconPath = text;
				}
			}
			if (string.IsNullOrEmpty(this.m_itemData.Name))
			{
				((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.InvalidNameTitle"), Loc.T("UI.StartScreen.Mods.InvalidNameDesc")).ShowButton("ok");
				return;
			}
			if (string.IsNullOrEmpty(this.m_itemData.Description))
			{
				((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.InvalidDescTitle"), Loc.T("UI.StartScreen.Mods.InvalidDescDesc")).ShowButton("ok");
				return;
			}
			if (string.IsNullOrEmpty(this.m_itemData.IconPath))
			{
				((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.InvalidIconTitle"), Loc.T("UI.StartScreen.Mods.InvalidIconDesc")).ShowButton("ok");
				return;
			}
			this.m_isUploading = true;
			base.StartCoroutine(this.ShowUploadProgress());
			SteamMainBase<SteamWorkshopMain>.Instance.Upload(this.m_itemData, null);
			if (this.OnStartedUpload != null)
			{
				this.OnStartedUpload(new WorkshopItemUpdateEventArgs
				{
					Item = this.m_itemData
				});
			}
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000B0B70 File Offset: 0x000AED70
		protected virtual void ShowSuccessMessage(WorkshopItemUpdateEventArgs p_successArgs)
		{
			this.m_isUploading = false;
			if (!p_successArgs.IsError && p_successArgs.Item != null)
			{
				((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.ModUploadedTitle"), p_successArgs.Item.Name + Loc.T("UI.StartScreen.Mods.ModUploadedDesc")).ShowButton("ok");
			}
			if (this.OnFinishedUpload != null)
			{
				this.OnFinishedUpload(p_successArgs);
			}
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000B0BF0 File Offset: 0x000AEDF0
		protected virtual void ShowErrorMessage(LapinerTools.Steam.Data.ErrorEventArgs p_errorArgs)
		{
			this.m_isUploading = false;
			((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.SteamError"), p_errorArgs.ErrorMessage).ShowButton("ok");
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000B0C30 File Offset: 0x000AEE30
		protected virtual void InvokeEventHandlerSafely<T>(Action<T> p_handler, T p_data)
		{
			try
			{
				if (p_handler != null)
				{
					p_handler(p_data);
				}
			}
			catch (Exception ex)
			{
				string[] array = new string[6];
				array[0] = "SteamWorkshopUIUpload: your event handler (";
				int num = 1;
				object target = p_handler.Target;
				array[num] = ((target != null) ? target.ToString() : null);
				array[2] = " - System.Action<";
				int num2 = 3;
				Type typeFromHandle = typeof(T);
				array[num2] = ((typeFromHandle != null) ? typeFromHandle.ToString() : null);
				array[4] = ">) has thrown an excepotion!\n";
				int num3 = 5;
				Exception ex2 = ex;
				array[num3] = ((ex2 != null) ? ex2.ToString() : null);
				Debug.LogError(string.Concat(array));
			}
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000B0CC4 File Offset: 0x000AEEC4
		protected virtual IEnumerator ShowUploadProgress()
		{
			while (this.m_itemData != null && this.m_isUploading)
			{
				float uploadProgress = SteamMainBase<SteamWorkshopMain>.Instance.GetUploadProgress(this.m_itemData);
				((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.Uploading"), "<size=32>" + ((int)(uploadProgress * 100f)).ToString() + "%</size>");
				yield return new WaitForSeconds(0.4f);
			}
			yield break;
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000B0CD3 File Offset: 0x000AEED3
		protected virtual IEnumerator SetDescriptionSafe(string p_description)
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			if (this.DESCRIPTION_INPUT != null)
			{
				this.DESCRIPTION_INPUT.text = p_description;
			}
			yield break;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000B0CE9 File Offset: 0x000AEEE9
		protected virtual IEnumerator LoadIcon(string p_filePath)
		{
			if (!string.IsNullOrEmpty(p_filePath))
			{
				this.m_pendingImageDownload = new WWW("file:///" + p_filePath);
				yield return this.m_pendingImageDownload;
				if (this.m_pendingImageDownload != null)
				{
					if (this.m_pendingImageDownload.isDone && string.IsNullOrEmpty(this.m_pendingImageDownload.error))
					{
						if (this.ICON != null)
						{
							this.ICON.texture = this.m_pendingImageDownload.texture;
						}
					}
					else
					{
						Debug.LogError("SteamWorkshopUIUpload: LoadIcon: could not load icon at '" + p_filePath + "'\n" + this.m_pendingImageDownload.error);
					}
					this.m_pendingImageDownload = null;
				}
			}
			yield break;
		}

		// Token: 0x04001970 RID: 6512
		protected static SteamWorkshopUIUpload s_instance;

		// Token: 0x04001971 RID: 6513
		[SerializeField]
		protected int ICON_WIDTH = 512;

		// Token: 0x04001972 RID: 6514
		[SerializeField]
		protected int ICON_HEIGHT = 512;

		// Token: 0x04001973 RID: 6515
		[SerializeField]
		protected TMP_InputField NAME_INPUT;

		// Token: 0x04001974 RID: 6516
		[SerializeField]
		protected TMP_InputField DESCRIPTION_INPUT;

		// Token: 0x04001975 RID: 6517
		[SerializeField]
		protected TMP_Dropdown TagsDropdown;

		// Token: 0x04001976 RID: 6518
		[SerializeField]
		protected RawImage ICON;

		// Token: 0x04001977 RID: 6519
		[SerializeField]
		protected Button SCREENSHOT_BUTTON;

		// Token: 0x04001978 RID: 6520
		[SerializeField]
		protected Button UPLOAD_BUTTON;

		// Token: 0x04001979 RID: 6521
		[SerializeField]
		protected bool m_improveNavigationFocus = true;

		// Token: 0x0400197A RID: 6522
		protected bool m_isUploading;

		// Token: 0x0400197B RID: 6523
		protected WWW m_pendingImageDownload;

		// Token: 0x0400197C RID: 6524
		protected WorkshopItemUpdate m_itemData = new WorkshopItemUpdate();
	}
}
