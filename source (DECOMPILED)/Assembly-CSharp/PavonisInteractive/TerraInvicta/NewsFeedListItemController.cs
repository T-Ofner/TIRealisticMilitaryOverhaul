using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200089C RID: 2204
	public class NewsFeedListItemController : MonoBehaviour
	{
		// Token: 0x0600530B RID: 21259 RVA: 0x002521C4 File Offset: 0x002503C4
		public void UpdateListItem(NotificationSummaryItem item, bool showText, bool useMoreSecondaryIcons)
		{
			this.item = item;
			if (!string.IsNullOrEmpty(item.iconResource))
			{
				this.itemIcon.enabled = true;
				this.itemIcon.color = Color.white;
				GameControl.assetLoader.LoadAssetForImageAssignment(item.iconResource, this.itemIcon);
				if (!string.IsNullOrEmpty(item.iconBackgroundResource))
				{
					this.itemIconBackground.enabled = true;
					GameControl.assetLoader.LoadAssetForImageAssignment(item.iconBackgroundResource, this.itemIconBackground);
					this.itemIconBackground.color = item.backgroundColor;
				}
				else
				{
					this.itemIconBackground.enabled = false;
				}
				this.detailTooltipTrigger.SetDelegate("BodyText", () => item.itemSummary);
				this.detailTooltipTrigger.enabled = true;
				this.gotoButton.enabled = TIGameState.Valid(item.gotoGameState);
			}
			else
			{
				this.itemIcon.enabled = false;
				this.itemIconBackground.enabled = false;
			}
			if (showText)
			{
				this.itemHeadline.text = item.itemSummary;
				this.itemHeadline.enabled = true;
			}
			else
			{
				this.itemHeadline.enabled = false;
			}
			if (this.secondaryIcon != null)
			{
				if (item.outcome != TIMissionOutcome.None)
				{
					switch (item.outcome)
					{
					case TIMissionOutcome.CriticalFailure:
						GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_mission_criticalfail", this.secondaryIcon);
						break;
					case TIMissionOutcome.Failure:
					case TIMissionOutcome.Aborted:
						GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_mission_fail", this.secondaryIcon);
						break;
					case TIMissionOutcome.Success:
						GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_mission_success", this.secondaryIcon);
						break;
					case TIMissionOutcome.CriticalSuccess:
						GameControl.assetLoader.LoadAssetForImageAssignment("icons_2d/ICO_mission_criticalsuccess", this.secondaryIcon);
						break;
					}
					this.secondaryIcon.gameObject.SetActive(true);
					return;
				}
				if (TIGameState.Valid(item.gotoGameState))
				{
					if (useMoreSecondaryIcons && item.gotoGameState.ref_nation != null && item.iconResource != item.gotoGameState.ref_nation.flagResource)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(item.gotoGameState.ref_nation.flagResource, this.secondaryIcon);
						this.secondaryIcon.gameObject.SetActive(true);
						return;
					}
					if (item.gotoGameState.ref_naturalSpaceObject != null && !item.gotoGameState.ref_naturalSpaceObject.isSun && (useMoreSecondaryIcons || !item.gotoGameState.ref_naturalSpaceObject.isEarth) && item.iconResource != item.gotoGameState.ref_naturalSpaceObject.iconResource)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(item.gotoGameState.ref_naturalSpaceObject.iconResource, this.secondaryIcon);
						this.secondaryIcon.gameObject.SetActive(true);
						return;
					}
					this.secondaryIcon.gameObject.SetActive(false);
					return;
				}
				else
				{
					this.secondaryIcon.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x0600530C RID: 21260 RVA: 0x00252535 File Offset: 0x00250735
		public void FlashNewsIcon()
		{
			base.StartCoroutine(this.FlashNewsIconEffect());
		}

		// Token: 0x0600530D RID: 21261 RVA: 0x00252544 File Offset: 0x00250744
		private IEnumerator FlashNewsIconEffect()
		{
			this.itemIcon.color = Color.clear;
			Color additionalImageColor = Color.clear;
			Color secondaryImageColor = Color.clear;
			if (this.additionalImage != null)
			{
				additionalImageColor = this.additionalImage.color;
				this.additionalImage.color = Color.clear;
			}
			if (this.secondaryIcon != null)
			{
				secondaryImageColor = this.secondaryIcon.color;
				this.secondaryIcon.color = Color.clear;
			}
			if (this.itemIconBackground.enabled)
			{
				Color targetColor = this.itemIconBackground.color;
				this.itemIconBackground.color = Color.clear;
				for (float i = 0f; i <= 1f; i += Time.deltaTime)
				{
					this.itemIcon.color = new Color(1f, 1f, 1f, i);
					this.itemIconBackground.color = new Color(targetColor.r, targetColor.g, targetColor.b, i);
					if (this.additionalImage != null)
					{
						this.additionalImage.color = new Color(additionalImageColor.r, additionalImageColor.g, additionalImageColor.b, i);
					}
					if (this.secondaryIcon != null)
					{
						this.secondaryIcon.color = new Color(secondaryImageColor.r, secondaryImageColor.g, secondaryImageColor.b, i);
					}
					yield return null;
				}
				this.itemIcon.color = Color.white;
				this.itemIconBackground.color = new Color(targetColor.r, targetColor.g, targetColor.b, 1f);
				if (this.additionalImage != null)
				{
					this.additionalImage.color = new Color(additionalImageColor.r, additionalImageColor.g, additionalImageColor.b, 1f);
				}
				if (this.secondaryIcon != null)
				{
					this.secondaryIcon.color = new Color(secondaryImageColor.r, secondaryImageColor.g, secondaryImageColor.b, 1f);
				}
				targetColor = default(Color);
			}
			else
			{
				for (float i = 0f; i <= 1f; i += Time.deltaTime)
				{
					this.itemIcon.color = new Color(1f, 1f, 1f, i);
					if (this.additionalImage != null)
					{
						this.additionalImage.color = new Color(additionalImageColor.r, additionalImageColor.g, additionalImageColor.b, i);
					}
					if (this.secondaryIcon != null)
					{
						this.secondaryIcon.color = new Color(secondaryImageColor.r, secondaryImageColor.g, secondaryImageColor.b, i);
					}
					yield return null;
				}
				this.itemIcon.color = Color.white;
				if (this.additionalImage != null)
				{
					this.additionalImage.color = new Color(additionalImageColor.r, additionalImageColor.g, additionalImageColor.b, 1f);
				}
				if (this.secondaryIcon != null)
				{
					this.secondaryIcon.color = new Color(secondaryImageColor.r, secondaryImageColor.g, secondaryImageColor.b, 1f);
				}
			}
			yield break;
		}

		// Token: 0x0600530E RID: 21262 RVA: 0x00252553 File Offset: 0x00250753
		public IEnumerator FadeOutIconEffect()
		{
			if (this.itemIconBackground.enabled)
			{
				Color targetColor = this.itemIconBackground.color;
				this.itemIconBackground.color = Color.clear;
				float i = 0f;
				while ((double)i <= 0.5)
				{
					this.itemIcon.color = new Color(1f, 1f, 1f, 1f - i * 2f);
					this.itemIconBackground.color = new Color(targetColor.r, targetColor.g, targetColor.b, 1f - i * 2f);
					if (this.additionalImage != null)
					{
						this.additionalImage.color = new Color(this.additionalImage.color.r, this.additionalImage.color.g, this.additionalImage.color.b, 1f - i * 2f);
					}
					yield return null;
					i += Time.deltaTime;
				}
				this.itemIconBackground.color = new Color(0f, 0f, 0f, 0f);
				targetColor = default(Color);
			}
			else
			{
				float i = 0f;
				while ((double)i <= 0.5)
				{
					this.itemIcon.color = new Color(1f, 1f, 1f, 1f - i * 2f);
					if (this.additionalImage != null)
					{
						this.additionalImage.color = new Color(this.additionalImage.color.r, this.additionalImage.color.g, this.additionalImage.color.b, 1f - i * 2f);
					}
					yield return null;
					i += Time.deltaTime;
				}
			}
			this.itemIcon.color = Color.clear;
			if (this.additionalImage != null)
			{
				this.additionalImage.color = Color.clear;
			}
			this.HideNewsItem();
			yield break;
		}

		// Token: 0x0600530F RID: 21263 RVA: 0x00252564 File Offset: 0x00250764
		public void OnClick()
		{
			TIGameState gotoGameState = this.item.gotoGameState;
			if (gotoGameState != null && !gotoGameState.deleted)
			{
				SoundEffectController.PlaySelectSound(this.item.gotoGameState);
				TIUtilities.GotoGameState(this.item.gotoGameState, true, true, true, true, false, -1f);
				if (this.item.timerFactions.Contains(GameControl.control.activePlayer))
				{
					this.FadeOutIcon();
				}
			}
		}

		// Token: 0x06005310 RID: 21264 RVA: 0x002525D9 File Offset: 0x002507D9
		public void OnRightClick()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseFinder", false, false);
			this.FadeOutIcon();
		}

		// Token: 0x06005311 RID: 21265 RVA: 0x002525ED File Offset: 0x002507ED
		public void FadeOutIcon()
		{
			base.StartCoroutine(this.FadeOutIconEffect());
		}

		// Token: 0x06005312 RID: 21266 RVA: 0x002525FC File Offset: 0x002507FC
		private void HideNewsItem()
		{
			base.gameObject.SetActive(false);
			using (IEnumerator<object> enumerator = NotificationScreenController.singleton.newsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NewsFeedListItemController.<>o__15.<>p__0 == null)
					{
						NewsFeedListItemController.<>o__15.<>p__0 = CallSite<Func<CallSite, object, NewsFeedListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NewsFeedListItemController), typeof(NewsFeedListItemController)));
					}
					if (NewsFeedListItemController.<>o__15.<>p__0.Target(NewsFeedListItemController.<>o__15.<>p__0, enumerator.Current).gameObject.activeInHierarchy)
					{
						return;
					}
				}
			}
			NotificationScreenController.singleton.SetCloseAllButton(false);
		}

		// Token: 0x040038CB RID: 14539
		public NotificationSummaryItem item;

		// Token: 0x040038CC RID: 14540
		public Image itemIcon;

		// Token: 0x040038CD RID: 14541
		public Image itemIconBackground;

		// Token: 0x040038CE RID: 14542
		public TMP_Text itemHeadline;

		// Token: 0x040038CF RID: 14543
		public TooltipTrigger detailTooltipTrigger;

		// Token: 0x040038D0 RID: 14544
		public Button gotoButton;

		// Token: 0x040038D1 RID: 14545
		public Image additionalImage;

		// Token: 0x040038D2 RID: 14546
		public Image secondaryIcon;
	}
}
