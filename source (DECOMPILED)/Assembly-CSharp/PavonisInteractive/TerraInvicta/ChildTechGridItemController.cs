using System;
using System.Collections;
using System.Collections.Generic;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vectrosity;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B6 RID: 2230
	public class ChildTechGridItemController : MonoBehaviour
	{
		// Token: 0x0600550C RID: 21772 RVA: 0x00269CE8 File Offset: 0x00267EE8
		public void Init(ResearchScreenController controller, TIGenericTechTemplate tech)
		{
			this.controller = controller;
			this.tech = tech;
			this.techNameString = tech.displayName;
		}

		// Token: 0x0600550D RID: 21773 RVA: 0x00269D04 File Offset: 0x00267F04
		public void UpdateGridItem()
		{
			base.gameObject.name = this.techNameString;
			if (!TIGlobalResearchState.GetAllTechs().Contains(this.tech as TITechTemplate))
			{
				if (this.projectIcon != null)
				{
					this.projectIconObject.SetActive(true);
				}
			}
			else if (this.projectIcon != null)
			{
				this.projectIconObject.SetActive(false);
			}
			this.gradientImage.sprite = this.controller.techStatusGradient[ResearchScreenController.GetTechStatusAppearanceIndex(this.tech, this.controller.activePlayer)];
			ResearchScreenController.ShowTech(this.controller.activePlayer, this.tech, base.gameObject, this.techName, this.techStatus, this.techIcon);
			float num = 1f;
			if (this.tech.ref_project != null)
			{
				num = this.controller.activePlayer.GetProjectUnlockChance(this.tech.ref_project, this.controller.activePlayer.TechContributionBonus(this.tech.ref_project)) / 100f;
			}
			int techStatusAppearanceIndex = ResearchScreenController.GetTechStatusAppearanceIndex(this.tech, this.controller.activePlayer);
			this.lockIcon.color = this.controller.techStatusIconColors[techStatusAppearanceIndex];
			this.xIcon.color = this.controller.techStatusIconColors[techStatusAppearanceIndex];
			this.checkIcon.color = this.controller.techStatusIconColors[techStatusAppearanceIndex];
			this.lockIcon.gameObject.SetActive(false);
			this.targetHighlightObject.SetActive(this.controller.activePlayer.longtermTechTarget == this.tech.dataName);
			this.techUnlockOrProgressText.gameObject.SetActive(false);
			this.techUnlockOrProgressText.SetText(num.ToPercent("P0"));
			if (techStatusAppearanceIndex == 1)
			{
				this.techUnlockOrProgressText.gameObject.SetActive(true);
				TIProjectTemplate tiprojectTemplate = this.tech as TIProjectTemplate;
				if (tiprojectTemplate != null)
				{
					float projectProgressValueByTemplateFraction = this.controller.activePlayer.GetProjectProgressValueByTemplateFraction(tiprojectTemplate);
					this.techUnlockOrProgressText.SetText(projectProgressValueByTemplateFraction.ToPercent("P0"));
				}
			}
			if (techStatusAppearanceIndex == 5)
			{
				this.techUnlockOrProgressText.gameObject.SetActive(true);
				float accumulatedResearchByTech = TIGlobalResearchState.GetAccumulatedResearchByTech(this.tech as TITechTemplate);
				this.techUnlockOrProgressText.SetText((accumulatedResearchByTech / this.tech.GetResearchCost(this.controller.activePlayer)).ToPercent("P0"));
			}
			if (techStatusAppearanceIndex == 10 || techStatusAppearanceIndex == 11)
			{
				this.lockIcon.gameObject.SetActive(true);
				this.techUnlockOrProgressText.gameObject.SetActive(true);
				this.techStatus.SetText("");
				this.techUnlockOrProgressText.SetText(num.ToPercent("P0"));
			}
			if (techStatusAppearanceIndex == 2 || techStatusAppearanceIndex == 6 || techStatusAppearanceIndex == 9 || techStatusAppearanceIndex == 7)
			{
				this.lockIcon.gameObject.SetActive(true);
			}
			if (techStatusAppearanceIndex == 0 || techStatusAppearanceIndex == 4 || techStatusAppearanceIndex == 8)
			{
				this.checkIcon.gameObject.SetActive(true);
				this.techUnlockOrProgressText.gameObject.SetActive(true);
			}
			else
			{
				this.checkIcon.gameObject.SetActive(false);
			}
			this.xIcon.gameObject.SetActive(techStatusAppearanceIndex == 3 || techStatusAppearanceIndex == 7);
		}

		// Token: 0x0600550E RID: 21774 RVA: 0x0026A06C File Offset: 0x0026826C
		public void UpdateTooltip()
		{
			this.controller.activePlayer.SetCachedTechTooltipString(this.tech, false);
			this.toolTipString = this.controller.activePlayer.GetCachedTechTooltipString(this.tech);
			this.techTooltip.SetDelegate("BodyText", () => this.toolTipString);
		}

		// Token: 0x0600550F RID: 21775 RVA: 0x0026A0C8 File Offset: 0x002682C8
		public void OnGridItemClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.DisplayTechTree(this.tech);
		}

		// Token: 0x06005510 RID: 21776 RVA: 0x0026A0E7 File Offset: 0x002682E7
		public void OnClickFullTechItem(bool baseTechOverride)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
			this.SelectFullTechItem(baseTechOverride);
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x0026A0FC File Offset: 0x002682FC
		public void SelectFullTechItem(bool baseTechOverride = false)
		{
			if (!baseTechOverride)
			{
				this.controller.UpdateSelectedTechPanel(this.tech, this);
			}
			if (!baseTechOverride)
			{
				this.controller.ResetAllConnectionColors();
				this.controller.selectedFullTech = base.gameObject;
			}
			this.techName.color = this.controller.techNameColorSelected;
			this.selected = true;
			this.borderHighlightObject.SetActive(true);
			foreach (GameObject gameObject in this.connectionLines)
			{
				if (!baseTechOverride)
				{
					this.ToggleActiveLineColor(gameObject, true, true, false);
				}
				if (baseTechOverride)
				{
					this.ToggleActiveLineColor(gameObject, false, true, true);
				}
			}
			if (this.connectionLines.Count == 0)
			{
				foreach (GameObject gameObject2 in this.enablesList)
				{
					gameObject2.GetComponent<ChildTechGridItemController>().SelectFullTechItem(true);
				}
			}
			this.cachedColors.Clear();
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x0026A224 File Offset: 0x00268424
		public void OnMouseEnter()
		{
		}

		// Token: 0x06005513 RID: 21779 RVA: 0x0026A226 File Offset: 0x00268426
		public void OnMouseExit()
		{
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x0026A228 File Offset: 0x00268428
		public void OnRightClickTechItem()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.OpenSelectiveTechTreeFromRightClick();
		}

		// Token: 0x06005515 RID: 21781 RVA: 0x0026A23C File Offset: 0x0026843C
		private void OpenSelectiveTechTreeFromRightClick()
		{
			if (!this.controller.selectiveTechTreeCanvas.enabled && !this.controller.openingSelectiveTree)
			{
				this.controller.openingSelectiveTree = true;
				this.controller.controllerForSelectiveTree = this;
				this.SelectFullTechItem(false);
				base.StartCoroutine(this.OpenSelectiveTechTree());
			}
		}

		// Token: 0x06005516 RID: 21782 RVA: 0x0026A294 File Offset: 0x00268494
		public IEnumerator OpenSelectiveTechTree()
		{
			yield return new WaitForSeconds(0.5f);
			bool enabled = this.controller.fullTechTreeCanvas.enabled;
			this.controller.InitializeSelectiveTechTree(this.tech.dataName, this.tech.displayName, enabled);
			yield break;
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x0026A2A3 File Offset: 0x002684A3
		public void ToggleActiveLineColor(GameObject connection, bool downstream = true, bool upstream = true, bool baseTechOverride = false)
		{
			if (base.gameObject.activeSelf)
			{
				base.StartCoroutine(this.SetOrangeLineColor(connection, downstream, upstream, baseTechOverride));
			}
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x0026A2C4 File Offset: 0x002684C4
		public IEnumerator SetOrangeLineColor(GameObject connection, bool downstream = true, bool upstream = true, bool baseTechOverride = false)
		{
			yield return null;
			GameObject preTech = connection.GetComponent<TechTreeConnection>().preTech;
			TIGenericTechTemplate tigenericTechTemplate = preTech.GetComponent<ChildTechGridItemController>().tech;
			VectorObject2D component = connection.GetComponent<VectorObject2D>();
			VectorLine vectorLine = component.vectorLine;
			if (downstream)
			{
				if ((TIGlobalResearchState.TechFinished(tigenericTechTemplate.ref_tech) || (((tigenericTechTemplate != null) ? tigenericTechTemplate.ref_project : null) != null && (GameControl.control.activePlayer.completedProjects.Contains(tigenericTechTemplate.ref_project) || (tigenericTechTemplate.ref_project.oneTimeGlobally && tigenericTechTemplate.ref_project.SomeoneHasDoneIt())))) && !baseTechOverride)
				{
					vectorLine.SetColor(this.controller.connectionColorResearched);
				}
				else if (preTech == this.altPrereq)
				{
					vectorLine.SetColor(this.controller.connectionColorOrPrereq);
				}
				else if (this.altPrereq != null && preTech == this.prereqList[0])
				{
					vectorLine.SetColor(this.controller.connectionColorOrPrereq);
				}
				else
				{
					vectorLine.SetColor(this.controller.connectionColorDownstream);
				}
			}
			if (upstream && !downstream)
			{
				if (TIGlobalResearchState.TechFinished(tigenericTechTemplate.ref_tech) && !baseTechOverride)
				{
					vectorLine.SetColor(this.controller.connectionColorResearched);
				}
				else
				{
					vectorLine.SetColor(this.controller.connectionColorUpstream);
				}
			}
			this.borderHighlightObject.SetActive(true);
			vectorLine.SetWidth(this.controller.highlightedConnectionLineWidth);
			component.raycastTarget = false;
			vectorLine.Draw();
			if (downstream)
			{
				this.selected = true;
				connection.GetComponent<TechTreeConnection>().preTech.GetComponent<ChildTechGridItemController>().techName.color = this.controller.techNameColorSelected;
				vectorLine.SetWidth(this.controller.highlightedConnectionLineWidth);
				if (connection.GetComponent<TechTreeConnection>().preTech.GetComponent<ChildTechGridItemController>().connectionLines.Count > 0)
				{
					using (List<GameObject>.Enumerator enumerator = this.connectionLines.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GameObject gameObject = enumerator.Current;
							TechTreeConnection component2 = gameObject.GetComponent<TechTreeConnection>();
							if (component2.preTech.GetComponent<ChildTechGridItemController>().connectionLines.Count > 0)
							{
								foreach (GameObject gameObject2 in component2.preTech.GetComponent<ChildTechGridItemController>().connectionLines)
								{
									this.selected = true;
									if (component2.preTech != this.controller.selectedFullTech)
									{
										component2.preTech.GetComponent<ChildTechGridItemController>().techName.color = this.controller.techNameColorSelected;
									}
									component2.preTech.GetComponent<ChildTechGridItemController>().SetOrangeLineColor(gameObject2, true, false, false);
									gameObject2.GetComponent<TechTreeConnection>().endTech.GetComponent<ChildTechGridItemController>().ToggleActiveLineColor(gameObject2, true, false, false);
								}
							}
						}
						goto IL_038A;
					}
				}
				connection.GetComponent<TechTreeConnection>().preTech.GetComponent<ChildTechGridItemController>().borderHighlightObject.SetActive(true);
			}
			IL_038A:
			if (upstream)
			{
				using (List<GameObject>.Enumerator enumerator = this.enablesList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GameObject gameObject3 = enumerator.Current;
						foreach (GameObject gameObject4 in gameObject3.GetComponent<ChildTechGridItemController>().connectionLines)
						{
							VectorObject2D component3 = gameObject4.GetComponent<VectorObject2D>();
							TechTreeConnection component4 = gameObject4.GetComponent<TechTreeConnection>();
							if (component4.preTech == base.gameObject)
							{
								this.selected = true;
								if (component4.endTech != this.controller.selectedFullTech)
								{
									component4.endTech.GetComponent<ChildTechGridItemController>().techName.color = this.controller.techNameColorSelected;
								}
								component3.raycastTarget = false;
								component3.vectorLine.SetColor(this.controller.connectionColorUpstream);
								component3.vectorLine.SetWidth(this.controller.highlightedConnectionLineWidth);
								component3.vectorLine.Draw();
								if (gameObject3.GetComponent<ChildTechGridItemController>().enablesList.Count > 0)
								{
									using (List<GameObject>.Enumerator enumerator3 = gameObject3.GetComponent<ChildTechGridItemController>().enablesList.GetEnumerator())
									{
										while (enumerator3.MoveNext())
										{
											GameObject gameObject5 = enumerator3.Current;
											foreach (GameObject gameObject6 in gameObject5.GetComponent<ChildTechGridItemController>().connectionLines)
											{
												TechTreeConnection component5 = gameObject6.GetComponent<TechTreeConnection>();
												if (component5.preTech == gameObject3.gameObject && !component5.dirty)
												{
													gameObject3.GetComponent<ChildTechGridItemController>().ToggleActiveLineColor(gameObject6, false, true, false);
													component5.dirty = true;
												}
											}
										}
										continue;
									}
								}
								gameObject3.GetComponent<ChildTechGridItemController>().borderHighlightObject.SetActive(true);
							}
						}
					}
					yield break;
				}
			}
			yield break;
		}

		// Token: 0x06005519 RID: 21785 RVA: 0x0026A2F0 File Offset: 0x002684F0
		public void ResetLineColors()
		{
			this.selected = false;
			this.techName.color = this.controller.techNameColorDeSelected;
			this.borderHighlightObject.SetActive(false);
			foreach (GameObject gameObject in this.connectionLines)
			{
				VectorObject2D component = gameObject.GetComponent<VectorObject2D>();
				component.vectorLine.SetColor(this.controller.connectionColorDeSelected);
				component.vectorLine.SetWidth(this.controller.normalConnectionLineWidth);
				component.raycastTarget = false;
				component.vectorLine.Draw();
				gameObject.GetComponent<TechTreeConnection>().dirty = false;
			}
		}

		// Token: 0x0600551A RID: 21786 RVA: 0x0026A3BC File Offset: 0x002685BC
		public void ClearConnections()
		{
			this.connectionLines.Clear();
		}

		// Token: 0x0600551B RID: 21787 RVA: 0x0026A3C9 File Offset: 0x002685C9
		public void SetConnection(Vector2 targetPoint, GameObject targetObject)
		{
			base.StartCoroutine(this.DrawLine(targetPoint, targetObject, false));
			this.connectionTarget = targetPoint;
			this.connectionInit = true;
		}

		// Token: 0x0600551C RID: 21788 RVA: 0x0026A3E9 File Offset: 0x002685E9
		public IEnumerator DrawLine(Vector2 targetPoint, GameObject targetObject, bool categoryColor = false)
		{
			yield return null;
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.lineObjectPrefab, base.transform, true);
			gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
			gameObject.transform.SetAsFirstSibling();
			VectorObject2D component = gameObject.GetComponent<VectorObject2D>();
			VectorLine vectorLine = component.vectorLine;
			vectorLine.SetWidth(this.controller.normalConnectionLineWidth);
			vectorLine.points2[0] = new Vector2(-(base.GetComponent<RectTransform>().sizeDelta.x / 2f * this.controller.Canvas.GetComponent<RectTransform>().localScale.x), 0f);
			vectorLine.points2[1] = targetPoint;
			if (categoryColor)
			{
				vectorLine.color = TemplateManager.global.techColor[(int)this.tech.techCategory];
			}
			vectorLine.color = this.controller.connectionColorDeSelected;
			component.raycastTarget = false;
			vectorLine.Draw();
			gameObject.transform.SetParent(this.controller.currentPrereqLineContainer.transform);
			this.connectionLines.Add(gameObject);
			this.connectionsTarget.Add(targetPoint);
			TechTreeConnection component2 = gameObject.GetComponent<TechTreeConnection>();
			component2.preTech = targetObject;
			component2.endTech = base.gameObject;
			gameObject.gameObject.name = targetObject.name + "_" + base.gameObject.name;
			if (!this.showLines)
			{
				gameObject.SetActive(false);
			}
			yield break;
		}

		// Token: 0x04003B52 RID: 15186
		private ResearchScreenController controller;

		// Token: 0x04003B53 RID: 15187
		public string techNameString;

		// Token: 0x04003B54 RID: 15188
		public TIGenericTechTemplate tech;

		// Token: 0x04003B55 RID: 15189
		public TMP_Text techName;

		// Token: 0x04003B56 RID: 15190
		public TMP_Text techStatus;

		// Token: 0x04003B57 RID: 15191
		public TMP_Text techUnlockOrProgressText;

		// Token: 0x04003B58 RID: 15192
		public Image gradientImage;

		// Token: 0x04003B59 RID: 15193
		public Image techIcon;

		// Token: 0x04003B5A RID: 15194
		public Image lockIcon;

		// Token: 0x04003B5B RID: 15195
		public Image projectIcon;

		// Token: 0x04003B5C RID: 15196
		public Image checkIcon;

		// Token: 0x04003B5D RID: 15197
		public Image xIcon;

		// Token: 0x04003B5E RID: 15198
		public GameObject borderHighlightObject;

		// Token: 0x04003B5F RID: 15199
		public GameObject targetHighlightObject;

		// Token: 0x04003B60 RID: 15200
		public GameObject lineObjectPrefab;

		// Token: 0x04003B61 RID: 15201
		public GameObject projectIconObject;

		// Token: 0x04003B62 RID: 15202
		public TooltipTrigger techTooltip;

		// Token: 0x04003B63 RID: 15203
		public string toolTipString;

		// Token: 0x04003B64 RID: 15204
		public int node;

		// Token: 0x04003B65 RID: 15205
		public bool visited;

		// Token: 0x04003B66 RID: 15206
		public List<GameObject> connectionLines = new List<GameObject>();

		// Token: 0x04003B67 RID: 15207
		public List<GameObject> enablesList = new List<GameObject>();

		// Token: 0x04003B68 RID: 15208
		public List<GameObject> prereqList = new List<GameObject>();

		// Token: 0x04003B69 RID: 15209
		public GameObject altPrereq;

		// Token: 0x04003B6A RID: 15210
		public List<Vector2> connectionsTarget = new List<Vector2>();

		// Token: 0x04003B6B RID: 15211
		public List<string> connectionList;

		// Token: 0x04003B6C RID: 15212
		public bool connectionInit;

		// Token: 0x04003B6D RID: 15213
		public Vector2 connectionTarget;

		// Token: 0x04003B6E RID: 15214
		public float prereqY;

		// Token: 0x04003B6F RID: 15215
		public bool hidden;

		// Token: 0x04003B70 RID: 15216
		public bool showLines = true;

		// Token: 0x04003B71 RID: 15217
		public bool imageLoaded;

		// Token: 0x04003B72 RID: 15218
		public bool selected;

		// Token: 0x04003B73 RID: 15219
		public List<Color> cachedColors;
	}
}
