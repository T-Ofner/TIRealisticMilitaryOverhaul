using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LapinerTools.Steam.Data;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Modding;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LapinerTools.Steam.UI
{
	// Token: 0x0200052B RID: 1323
	public class SteamWorkshopItemNode : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x000AE3CD File Offset: 0x000AC5CD
		public RawImage Image
		{
			get
			{
				return this.m_image;
			}
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x000AE3D8 File Offset: 0x000AC5D8
		public virtual void uMyGUI_TreeBrowser_InitNode(object p_data)
		{
			if (p_data is SteamWorkshopItemNode.SendMessageInitData)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.OnInstalled -= this.OnItemInstalled;
				SteamMainBase<SteamWorkshopMain>.Instance.OnInstalled += this.OnItemInstalled;
				this.m_data = (SteamWorkshopItemNode.SendMessageInitData)p_data;
				if (this.m_image != null && this.m_image.texture == null && this.m_pendingImageDownload == null)
				{
					base.StartCoroutine(this.DownloadPreview(this.m_data.Item.PreviewImageURL));
				}
				if (this.nameText != null)
				{
					this.nameText.text = this.m_data.Item.Name;
				}
				if (this.descriptionText != null)
				{
					this.descriptionText.text = TIUtilities.RemoveWorkshopTags(this.m_data.Item.Description);
				}
				base.StartCoroutine(this.Fixtext());
				StringBuilder stringBuilder = new StringBuilder(this.m_data.Item.Name).AppendLine().Append(this.m_data.Item.Description);
				if (stringBuilder.Length > 2000)
				{
					stringBuilder.Remove(2000, stringBuilder.Length - 2000);
				}
				if (this.modDescriptionTooltipTrigger != null)
				{
					this.modDescriptionTooltipTrigger.SetText("BodyText", TIUtilities.RemoveWorkshopTags(stringBuilder.ToString()));
				}
				if (this.voteCountText != null)
				{
					this.voteCountText.text = this.m_data.Item.VotesUp.ToString() + " / " + this.m_data.Item.VotesDown.ToString();
				}
				if (this.favoritesCountText != null)
				{
					this.favoritesCountText.text = this.m_data.Item.Favorites.ToString();
				}
				if (this.subscriptionCountText != null)
				{
					this.subscriptionCountText.text = this.m_data.Item.Subscriptions.ToString();
				}
				if (this.m_btnFavorites != null && this.m_btnFavoritesActive != null)
				{
					this.m_btnFavorites.gameObject.SetActive(!this.m_data.Item.IsFavorited);
					this.m_btnFavoritesActive.gameObject.SetActive(this.m_data.Item.IsFavorited);
				}
				if (this.m_btnSubscriptions != null && this.m_btnSubscriptionsActive != null)
				{
					this.m_btnSubscriptions.gameObject.SetActive(!this.m_data.Item.IsSubscribed);
					this.m_btnSubscriptionsActive.gameObject.SetActive(this.m_data.Item.IsSubscribed);
				}
				if (this.m_btnVotesUp != null && this.m_btnVotesUpActive != null)
				{
					this.m_btnVotesUp.gameObject.SetActive(!this.m_data.Item.IsVotedUp);
					this.m_btnVotesUpActive.gameObject.SetActive(this.m_data.Item.IsVotedUp);
				}
				if (this.m_btnVotesDown != null && this.m_btnVotesDownActive != null)
				{
					this.m_btnVotesDown.gameObject.SetActive(!this.m_data.Item.IsVotedDown);
					this.m_btnVotesDownActive.gameObject.SetActive(this.m_data.Item.IsVotedDown);
				}
				if (this.m_btnDownload != null)
				{
					this.m_btnDownload.gameObject.SetActive(!this.m_data.Item.IsInstalled && !this.m_data.Item.IsDownloading);
					if (!ModManager.checkedForModUpdates)
					{
						using (List<string>.Enumerator enumerator = ModManager.ModNames.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								string mod = enumerator.Current;
								if (this.m_data.Item.SanitizedName == mod)
								{
									Debug.Log(mod + ": need to check for update");
									Debug.Log(this.m_data.Item.InstalledLocalFolder);
									Debug.Log(ModManager.ModDirectories.Where<string>((string x) => x.Contains(mod)).First<string>());
									string text = TIUtilities.CombineStrings(new string[] { "Mods/Enabled/", mod });
									string installedLocalFolder = this.m_data.Item.InstalledLocalFolder;
									List<string> list = new List<string>();
									if (Directory.Exists(text))
									{
										foreach (string text2 in Directory.GetFiles(text, "*.*", SearchOption.AllDirectories))
										{
											Path.GetFileName(text2);
											string text3 = TIUtilities.CombineStrings(new string[] { text2.Replace(text, installedLocalFolder) });
											if (File.Exists(text3))
											{
												FileSystemInfo fileSystemInfo = new FileInfo(text2);
												FileInfo fileInfo = new FileInfo(text3);
												if (DateTime.Compare(fileSystemInfo.LastWriteTime, fileInfo.LastWriteTime) < 0)
												{
													Debug.Log("Updating file: " + text2);
													File.Copy(text3, text2, true);
												}
											}
											else
											{
												Debug.Log("deleting outdated file: " + text2);
												list.Add(text2);
											}
										}
									}
									foreach (string text4 in Directory.GetFiles(installedLocalFolder, "*.*", SearchOption.AllDirectories))
									{
										string fileName = Path.GetFileName(text4);
										if (!File.Exists(text4.Replace(installedLocalFolder, text)))
										{
											Debug.Log("adding new file: " + text4);
											string text5 = text4.Replace(installedLocalFolder, text);
											Directory.CreateDirectory(text5.Replace(fileName, ""));
											File.Copy(text4, text5);
										}
									}
									foreach (string text6 in list)
									{
										try
										{
											File.Delete(text6);
										}
										catch (Exception ex)
										{
											Debug.LogWarning(ex.Message + ", Could not delete" + text6);
										}
									}
								}
							}
						}
						if (!ModManager.ModNames.Contains(this.m_data.Item.SanitizedName) && !ModManager.DisabledModNames.Contains(this.m_data.Item.SanitizedName))
						{
							string text7 = TIUtilities.CombineStrings(new string[]
							{
								"Mods/Enabled/",
								this.m_data.Item.SanitizedName
							});
							try
							{
								if (!Directory.Exists(text7))
								{
									Directory.CreateDirectory(text7);
								}
								Utilities.CopyDirectory(this.m_data.Item.InstalledLocalFolder, text7, true);
							}
							catch (Exception ex2)
							{
								Debug.LogWarning(string.Concat(new string[]
								{
									ex2.Message,
									",",
									text7,
									",",
									this.m_data.Item.InstalledLocalFolder
								}));
							}
						}
					}
				}
				if (this.m_btnPlay != null)
				{
					this.m_btnPlay.gameObject.SetActive(this.m_data.Item.IsInstalled && !this.m_data.Item.IsDownloading && !ModManager.ModNames.Contains(this.m_data.Item.Name));
				}
				if (this.m_btnDelete != null)
				{
					this.m_btnDelete.gameObject.SetActive(this.m_data.Item.IsSubscribed);
				}
				if (this.m_useExplicitNavigation)
				{
					this.SetNavigationTargetsHorizontal(new Selectable[]
					{
						this.m_btnDelete, this.m_btnVotesUp, this.m_btnVotesUpActive, this.m_btnVotesDown, this.m_btnVotesDownActive, this.m_btnFavorites, this.m_btnFavoritesActive, this.m_btnSubscriptions, this.m_btnSubscriptionsActive, this.m_btnPlay,
						this.m_btnDownload
					});
					base.StartCoroutine(this.SetNavigationTargetsVertical());
				}
				if (this.downloadProgressText != null)
				{
					this.downloadProgressText.gameObject.SetActive(this.m_data.Item.IsDownloading);
				}
				if (this.m_data.Item.IsDownloading)
				{
					base.StartCoroutine(this.ShowDownloadProgress());
				}
				SteamWorkshopUIBrowse.Instance.InvokeOnItemDataSet(this.m_data.Item, this);
				return;
			}
			Debug.LogError("SteamWorkshopItemNode: uMyGUI_TreeBrowser_InitNode: expected p_data to be a SteamWorkshopItemNode.SendMessageInitData! p_data: " + ((p_data != null) ? p_data.ToString() : null));
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x000AED1C File Offset: 0x000ACF1C
		private IEnumerator Fixtext()
		{
			yield return null;
			yield return null;
			if (this.descriptionText != null && this.descriptionText.preferredHeight > 100f && this.descriptionText.isTextOverflowing && this.descriptionText.firstOverflowCharacterIndex > 4)
			{
				this.descriptionText.text = TIUtilities.CombineStrings(new string[]
				{
					this.descriptionText.text.Remove(this.descriptionText.firstOverflowCharacterIndex - 4),
					"..."
				});
			}
			yield break;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x000AED2B File Offset: 0x000ACF2B
		public virtual void OnScroll(PointerEventData data)
		{
			if (this.m_parentScroller == null)
			{
				this.m_parentScroller = base.GetComponentInParent<ScrollRect>();
			}
			if (this.m_parentScroller == null)
			{
				return;
			}
			this.m_parentScroller.OnScroll(data);
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x000AED64 File Offset: 0x000ACF64
		public virtual void Select()
		{
			if (this.m_btnDownload != null && this.m_btnDownload.gameObject.activeSelf)
			{
				this.m_btnDownload.Select();
				return;
			}
			if (this.m_btnPlay != null && this.m_btnPlay.gameObject.activeSelf)
			{
				this.m_btnPlay.Select();
			}
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x000AEDC8 File Offset: 0x000ACFC8
		protected virtual void Start()
		{
			if (this.m_btnFavorites != null && this.m_btnFavoritesActive != null)
			{
				this.m_btnFavorites.onClick.AddListener(new UnityAction(this.AddFavorite));
				this.m_btnFavoritesActive.onClick.AddListener(new UnityAction(this.RemovedFavorite));
			}
			if (this.m_btnSubscriptions != null && this.m_btnSubscriptionsActive != null)
			{
				this.m_btnSubscriptions.onClick.AddListener(new UnityAction(this.Subscribe));
				this.m_btnSubscriptionsActive.onClick.AddListener(new UnityAction(this.Unsubscribe));
			}
			if (this.m_btnVotesUp != null && this.m_btnVotesUpActive != null)
			{
				this.m_btnVotesUp.onClick.AddListener(new UnityAction(this.VoteUp));
			}
			if (this.m_btnVotesDown != null && this.m_btnVotesDownActive != null)
			{
				this.m_btnVotesDown.onClick.AddListener(new UnityAction(this.VoteDown));
			}
			if (this.m_btnDownload != null)
			{
				this.m_btnDownload.onClick.AddListener(new UnityAction(this.Subscribe));
			}
			if (this.m_btnPlay != null)
			{
				this.m_btnPlay.onClick.AddListener(new UnityAction(this.OnPlayBtn));
			}
			if (this.m_btnDelete != null)
			{
				this.m_btnDelete.onClick.AddListener(new UnityAction(this.Unsubscribe));
			}
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000AEF74 File Offset: 0x000AD174
		protected virtual void OnDestroy()
		{
			this.isDestroyed = true;
			if (this.m_image != null)
			{
				global::UnityEngine.Object.Destroy(this.m_image.texture);
			}
			if (this.m_pendingImageDownload != null)
			{
				this.m_pendingImageDownload.Dispose();
				this.m_pendingImageDownload = null;
			}
			if (SteamMainBase<SteamWorkshopMain>.IsInstanceSet)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.OnInstalled -= this.OnItemInstalled;
			}
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000AEFDE File Offset: 0x000AD1DE
		protected virtual void OnPlayBtn()
		{
			if (this.m_data != null)
			{
				SteamWorkshopUIBrowse.Instance.InvokeOnPlayButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x000AF000 File Offset: 0x000AD200
		protected virtual void Subscribe()
		{
			if (this.m_data != null)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.Subscribe(this.m_data.Item, this.OnItemUpdated(this.m_btnSubscriptionsActive));
				SteamWorkshopUIBrowse.Instance.InvokeOnSubscribeButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x000AF04C File Offset: 0x000AD24C
		protected virtual void Unsubscribe()
		{
			if (this.m_data != null)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.Unsubscribe(this.m_data.Item, this.OnItemUpdated(this.m_btnSubscriptions));
				SteamWorkshopUIBrowse.Instance.InvokeOnUnsubscribeButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x000AF098 File Offset: 0x000AD298
		protected virtual void AddFavorite()
		{
			if (this.m_data != null)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.AddFavorite(this.m_data.Item, this.OnItemUpdated(this.m_btnFavoritesActive));
				SteamWorkshopUIBrowse.Instance.InvokeOnAddFavoriteButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x000AF0E4 File Offset: 0x000AD2E4
		protected virtual void RemovedFavorite()
		{
			if (this.m_data != null)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.RemoveFavorite(this.m_data.Item, this.OnItemUpdated(this.m_btnFavorites));
				SteamWorkshopUIBrowse.Instance.InvokeOnRemoveFavoriteButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x000AF130 File Offset: 0x000AD330
		protected virtual void VoteUp()
		{
			if (this.m_data != null)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.Vote(this.m_data.Item, true, this.OnItemUpdated(this.m_btnVotesUpActive));
				SteamWorkshopUIBrowse.Instance.InvokeOnVoteUpButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x000AF180 File Offset: 0x000AD380
		protected virtual void VoteDown()
		{
			if (this.m_data != null)
			{
				SteamMainBase<SteamWorkshopMain>.Instance.Vote(this.m_data.Item, false, this.OnItemUpdated(this.m_btnVotesDownActive));
				SteamWorkshopUIBrowse.Instance.InvokeOnVoteDownButtonClick(this.m_data.Item);
			}
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000AF1CD File Offset: 0x000AD3CD
		protected virtual void OnItemInstalled(WorkshopItemEventArgs p_itemArgs)
		{
			this.OnItemUpdated(this.m_btnPlay)(p_itemArgs);
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000AF1E1 File Offset: 0x000AD3E1
		protected virtual Action<WorkshopItemEventArgs> OnItemUpdated(Selectable p_focusWhenDone)
		{
			return delegate(WorkshopItemEventArgs p_itemArgs)
			{
				if (!this.isDestroyed && this.m_data != null && !p_itemArgs.IsError && this.m_data.Item.SteamNative.m_nPublishedFileId == p_itemArgs.Item.SteamNative.m_nPublishedFileId)
				{
					this.uMyGUI_TreeBrowser_InitNode(new SteamWorkshopItemNode.SendMessageInitData
					{
						Item = p_itemArgs.Item
					});
					if (this.m_improveNavigationFocus && p_focusWhenDone != null)
					{
						p_focusWhenDone.Select();
					}
				}
			};
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000AF204 File Offset: 0x000AD404
		protected virtual void SetNavigationTargetsHorizontal(Selectable[] p_horizontalNavOrder)
		{
			for (int i = 0; i < p_horizontalNavOrder.Length; i++)
			{
				Selectable selectable = p_horizontalNavOrder[i];
				if (selectable != null)
				{
					Navigation navigation = selectable.navigation;
					navigation.mode = Navigation.Mode.Explicit;
					for (int j = i - 1; j >= 0; j--)
					{
						Selectable selectable2 = p_horizontalNavOrder[j];
						if (selectable2 != null && selectable2.gameObject.activeSelf)
						{
							navigation.selectOnLeft = selectable2;
							break;
						}
					}
					for (int k = i + 1; k < p_horizontalNavOrder.Length; k++)
					{
						Selectable selectable3 = p_horizontalNavOrder[k];
						if (selectable3 != null && selectable3.gameObject.activeSelf)
						{
							navigation.selectOnRight = selectable3;
							break;
						}
					}
					selectable.navigation = navigation;
				}
			}
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000AF2C0 File Offset: 0x000AD4C0
		protected virtual void SetNavigationTargetsVertical(Selectable p_current, Selectable[] p_verticalNavOrder)
		{
			if (p_current == null || !p_current.gameObject.activeSelf)
			{
				return;
			}
			for (int i = 0; i < p_verticalNavOrder.Length; i++)
			{
				Selectable selectable = p_verticalNavOrder[i];
				if (selectable != null && i >= 0)
				{
					Navigation navigation = selectable.navigation;
					navigation.mode = Navigation.Mode.Explicit;
					for (int j = i - 1; j >= 0; j--)
					{
						Selectable selectable2 = p_verticalNavOrder[j];
						if (selectable2 != null && selectable2.gameObject.activeSelf)
						{
							navigation.selectOnUp = selectable2;
							break;
						}
					}
					for (int k = i + 1; k < p_verticalNavOrder.Length; k++)
					{
						Selectable selectable3 = p_verticalNavOrder[k];
						if (selectable3 != null && selectable3.gameObject.activeSelf)
						{
							navigation.selectOnDown = selectable3;
							break;
						}
					}
					selectable.navigation = navigation;
				}
			}
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000AF398 File Offset: 0x000AD598
		protected virtual IEnumerator SetNavigationTargetsVertical()
		{
			yield return new WaitForEndOfFrame();
			if (base.transform.parent != null)
			{
				SteamWorkshopItemNode[] componentsInChildren = base.transform.parent.GetComponentsInChildren<SteamWorkshopItemNode>();
				int num = Array.IndexOf<SteamWorkshopItemNode>(componentsInChildren, this);
				if (num >= 0)
				{
					SteamWorkshopItemNode steamWorkshopItemNode = componentsInChildren[num];
					SteamWorkshopItemNode steamWorkshopItemNode2 = ((num > 0) ? componentsInChildren[num - 1] : null);
					SteamWorkshopItemNode steamWorkshopItemNode3 = ((num < componentsInChildren.Length - 1) ? componentsInChildren[num + 1] : null);
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnDelete, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnDelete : null,
						steamWorkshopItemNode.m_btnDelete,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnDelete : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnVotesUp, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesUp : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesUpActive : null,
						steamWorkshopItemNode.m_btnVotesUp,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesUp : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesUpActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnVotesUpActive, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesUp : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesUpActive : null,
						steamWorkshopItemNode.m_btnVotesUpActive,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesUp : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesUpActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnVotesDown, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesDown : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesDownActive : null,
						steamWorkshopItemNode.m_btnVotesDown,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesDown : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesDownActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnVotesDownActive, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesDown : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnVotesDownActive : null,
						steamWorkshopItemNode.m_btnVotesDownActive,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesDown : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnVotesDownActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnFavorites, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnFavorites : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnFavoritesActive : null,
						steamWorkshopItemNode.m_btnFavorites,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnFavorites : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnFavoritesActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnFavoritesActive, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnFavorites : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnFavoritesActive : null,
						steamWorkshopItemNode.m_btnFavoritesActive,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnFavorites : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnFavoritesActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnSubscriptions, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnSubscriptions : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnSubscriptionsActive : null,
						steamWorkshopItemNode.m_btnSubscriptions,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnSubscriptions : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnSubscriptionsActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnSubscriptionsActive, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnSubscriptions : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnSubscriptionsActive : null,
						steamWorkshopItemNode.m_btnSubscriptionsActive,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnSubscriptions : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnSubscriptionsActive : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnPlay, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnPlay : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnDownload : null,
						steamWorkshopItemNode.m_btnPlay,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnPlay : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnDownload : null
					});
					this.SetNavigationTargetsVertical(steamWorkshopItemNode.m_btnDownload, new Selectable[]
					{
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnPlay : null,
						steamWorkshopItemNode2 ? steamWorkshopItemNode2.m_btnDownload : null,
						steamWorkshopItemNode.m_btnDownload,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnPlay : null,
						steamWorkshopItemNode3 ? steamWorkshopItemNode3.m_btnDownload : null
					});
					if (num == 0 || num == componentsInChildren.Length - 1)
					{
						yield return new WaitForEndOfFrame();
						this.SetAutomaticNavigation(this.m_btnDelete);
						this.SetAutomaticNavigation(this.m_btnVotesUp);
						this.SetAutomaticNavigation(this.m_btnVotesUpActive);
						this.SetAutomaticNavigation(this.m_btnVotesDown);
						this.SetAutomaticNavigation(this.m_btnVotesDownActive);
						this.SetAutomaticNavigation(this.m_btnFavorites);
						this.SetAutomaticNavigation(this.m_btnFavoritesActive);
						this.SetAutomaticNavigation(this.m_btnSubscriptions);
						this.SetAutomaticNavigation(this.m_btnSubscriptionsActive);
						this.SetAutomaticNavigation(this.m_btnPlay);
						this.SetAutomaticNavigation(this.m_btnDownload);
					}
				}
			}
			yield break;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000AF3A8 File Offset: 0x000AD5A8
		protected virtual void SetAutomaticNavigation(Selectable p_selectable)
		{
			if (p_selectable != null)
			{
				Navigation navigation = p_selectable.navigation;
				navigation.mode = Navigation.Mode.Automatic;
				p_selectable.navigation = navigation;
			}
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000AF3D4 File Offset: 0x000AD5D4
		protected virtual IEnumerator ShowDownloadProgress()
		{
			while (this.m_data != null && this.m_data.Item.IsDownloading)
			{
				if (this.downloadProgressText != null)
				{
					this.downloadProgressText.gameObject.SetActive(true);
					this.downloadProgressText.text = ((int)(SteamMainBase<SteamWorkshopMain>.Instance.GetDownloadProgress(this.m_data.Item) * 100f)).ToString() + "%";
				}
				yield return new WaitForSeconds(0.4f);
			}
			yield break;
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x000AF3E3 File Offset: 0x000AD5E3
		protected virtual IEnumerator DownloadPreview(string p_URL)
		{
			if (!string.IsNullOrEmpty(p_URL))
			{
				this.m_pendingImageDownload = new WWW(p_URL);
				yield return this.m_pendingImageDownload;
				if (this.m_pendingImageDownload != null)
				{
					if (this.m_pendingImageDownload.isDone && string.IsNullOrEmpty(this.m_pendingImageDownload.error))
					{
						if (this.m_image != null)
						{
							this.m_image.texture = this.m_pendingImageDownload.texture;
						}
					}
					else
					{
						Debug.LogError("SteamWorkshopItemNode: DownloadPreview: could not load preview image at '" + p_URL + "'\n" + this.m_pendingImageDownload.error);
					}
					this.m_pendingImageDownload = null;
				}
			}
			yield break;
		}

		// Token: 0x0400193E RID: 6462
		[SerializeField]
		public TMP_Text nameText;

		// Token: 0x0400193F RID: 6463
		[SerializeField]
		public TMP_Text descriptionText;

		// Token: 0x04001940 RID: 6464
		public TooltipTrigger modDescriptionTooltipTrigger;

		// Token: 0x04001941 RID: 6465
		[SerializeField]
		public TMP_Text voteCountText;

		// Token: 0x04001942 RID: 6466
		[SerializeField]
		protected Button m_btnVotesUp;

		// Token: 0x04001943 RID: 6467
		[SerializeField]
		protected Button m_btnVotesUpActive;

		// Token: 0x04001944 RID: 6468
		[SerializeField]
		protected Button m_btnVotesDown;

		// Token: 0x04001945 RID: 6469
		[SerializeField]
		protected Button m_btnVotesDownActive;

		// Token: 0x04001946 RID: 6470
		[SerializeField]
		public TMP_Text favoritesCountText;

		// Token: 0x04001947 RID: 6471
		[SerializeField]
		protected Button m_btnFavorites;

		// Token: 0x04001948 RID: 6472
		[SerializeField]
		protected Button m_btnFavoritesActive;

		// Token: 0x04001949 RID: 6473
		[SerializeField]
		public TMP_Text subscriptionCountText;

		// Token: 0x0400194A RID: 6474
		[SerializeField]
		public TMP_Text downloadProgressText;

		// Token: 0x0400194B RID: 6475
		[SerializeField]
		protected Button m_btnSubscriptions;

		// Token: 0x0400194C RID: 6476
		[SerializeField]
		protected Button m_btnSubscriptionsActive;

		// Token: 0x0400194D RID: 6477
		[SerializeField]
		protected RawImage m_image;

		// Token: 0x0400194E RID: 6478
		[SerializeField]
		protected Image m_selectionImage;

		// Token: 0x0400194F RID: 6479
		[SerializeField]
		protected Button m_btnDownload;

		// Token: 0x04001950 RID: 6480
		[SerializeField]
		protected Button m_btnPlay;

		// Token: 0x04001951 RID: 6481
		[SerializeField]
		protected Button m_btnDelete;

		// Token: 0x04001952 RID: 6482
		[SerializeField]
		protected bool m_useExplicitNavigation = true;

		// Token: 0x04001953 RID: 6483
		[SerializeField]
		protected bool m_improveNavigationFocus = true;

		// Token: 0x04001954 RID: 6484
		protected SteamWorkshopItemNode.SendMessageInitData m_data;

		// Token: 0x04001955 RID: 6485
		protected ScrollRect m_parentScroller;

		// Token: 0x04001956 RID: 6486
		protected WWW m_pendingImageDownload;

		// Token: 0x04001957 RID: 6487
		protected bool isDestroyed;

		// Token: 0x02000C96 RID: 3222
		public class ItemDataSetEventArgs : EventArgsBase
		{
			// Token: 0x17001168 RID: 4456
			// (get) Token: 0x06006CD0 RID: 27856 RVA: 0x002FF29B File Offset: 0x002FD49B
			// (set) Token: 0x06006CD1 RID: 27857 RVA: 0x002FF2A3 File Offset: 0x002FD4A3
			public WorkshopItem ItemData { get; set; }

			// Token: 0x17001169 RID: 4457
			// (get) Token: 0x06006CD2 RID: 27858 RVA: 0x002FF2AC File Offset: 0x002FD4AC
			// (set) Token: 0x06006CD3 RID: 27859 RVA: 0x002FF2B4 File Offset: 0x002FD4B4
			public SteamWorkshopItemNode ItemUI { get; set; }
		}

		// Token: 0x02000C97 RID: 3223
		public class SendMessageInitData
		{
			// Token: 0x1700116A RID: 4458
			// (get) Token: 0x06006CD5 RID: 27861 RVA: 0x002FF2C5 File Offset: 0x002FD4C5
			// (set) Token: 0x06006CD6 RID: 27862 RVA: 0x002FF2CD File Offset: 0x002FD4CD
			public WorkshopItem Item { get; set; }
		}
	}
}
