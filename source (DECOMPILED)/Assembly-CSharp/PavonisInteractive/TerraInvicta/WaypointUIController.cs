using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007FA RID: 2042
	public class WaypointUIController : MonoBehaviour
	{
		// Token: 0x060049DC RID: 18908 RVA: 0x001EE594 File Offset: 0x001EC794
		private void Start()
		{
			this.mainCamera = GameControl.spaceCombat.mainCamera;
			base.name = "WaypointUICanvas" + base.transform.parent.GetSiblingIndex().ToString();
			base.transform.parent = base.transform.parent.parent;
			this.maxDisplayDistanceSqr = this.maxDisplayDistance * this.maxDisplayDistance;
			this.minDisplayDistanceSqr = this.minDisplayDistance * this.minDisplayDistance;
			this.startRadiusAdjustDistanceSqr = this.startRadiusAdjustDistance * this.startRadiusAdjustDistance;
			this.stopRadiusAdjustDistanceSqr = this.stopRadiusAdjustDistance * this.stopRadiusAdjustDistance;
			this.collisionText.SetText(Loc.T("UI.SpaceCombat.WaypointAvoidance"));
		}

		// Token: 0x060049DD RID: 18909 RVA: 0x001EE658 File Offset: 0x001EC858
		public void Initialize(WaypointVisual wayPointVisual, TISpaceShipState shipState)
		{
			this.waypointVisual = wayPointVisual;
			this.UIcanvas.enabled = true;
			this.dvText.gameObject.SetActive(false);
			this.collisionText.gameObject.SetActive(false);
			this.collisionWarningFlag = false;
			this.mainCamera = GameControl.spaceCombat.mainCamera;
			Loc.SwapFonts(base.gameObject);
			this._incrementRadians = 1.2566371f;
			this.altWaypointSelection.color = this.waypointVisual.BaseColor;
			this._altWaypointSelectionButton = this.altWaypointSelection.GetComponent<Button>();
			this.UpdateButtonSprites(this.waypointVisual.BaseColorIndex);
			GameControl.eventManager.AddListener<WaypointsCycled>(new EventManager.EventDelegate<WaypointsCycled>(this.OnWaypointCycled), null, shipState, false, false);
		}

		// Token: 0x060049DE RID: 18910 RVA: 0x001EE719 File Offset: 0x001EC919
		public void OnDestroy()
		{
			GameControl.eventManager.RemoveListener<WaypointsCycled>(new EventManager.EventDelegate<WaypointsCycled>(this.OnWaypointCycled), null);
		}

		// Token: 0x060049DF RID: 18911 RVA: 0x001EE732 File Offset: 0x001EC932
		public void ToggleVisibility(bool show)
		{
			if (show)
			{
				this.UIcanvas.enabled = true;
				return;
			}
			this.UIcanvas.enabled = false;
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x001EE750 File Offset: 0x001EC950
		public void ToggleDVText(bool show)
		{
			if (show)
			{
				this.dvText.gameObject.SetActive(true);
				this.showingDVText = true;
				return;
			}
			this.dvText.gameObject.SetActive(false);
			this.showingDVText = false;
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x001EE786 File Offset: 0x001EC986
		public void ToggleCollisionWarning(bool show)
		{
			if (show)
			{
				this.collisionText.gameObject.SetActive(this.collisionWarningFlag);
				return;
			}
			if (!this.collisionWarningFlag)
			{
				this.collisionText.gameObject.SetActive(false);
			}
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x001EE7BB File Offset: 0x001EC9BB
		public void SetCollisionWarningFlag(bool on)
		{
			this.collisionWarningFlag = on;
		}

		// Token: 0x060049E3 RID: 18915 RVA: 0x001EE7C4 File Offset: 0x001EC9C4
		private void LateUpdate()
		{
			Vector3 vector = this.waypointVisual.transform.position - this.mainCamera.transform.position;
			bool flag = Vector3.Dot(this.mainCamera.transform.forward, vector.normalized) < 0f;
			if (this.dvText.gameObject.activeInHierarchy)
			{
				if (flag)
				{
					this.dvText.gameObject.SetActive(false);
				}
				else
				{
					this.position = RectTransformUtility.WorldToScreenPoint(this.mainCamera, this.waypointVisual.transform.position);
					this.dvText.transform.position = new Vector2(this.position.x, this.position.y + 30f);
				}
			}
			if (this.collisionText.gameObject.activeInHierarchy)
			{
				if (flag)
				{
					this.collisionText.gameObject.SetActive(false);
				}
				else
				{
					this.position = RectTransformUtility.WorldToScreenPoint(this.mainCamera, this.waypointVisual.transform.position);
					this.collisionText.transform.position = new Vector2(this.position.x, this.position.y + 50f);
				}
			}
			Vector3 shipPosition = this.waypointVisual.GetShipPosition();
			Vector3 vector2 = shipPosition - this.mainCamera.transform.position;
			float sqrMagnitude = vector2.sqrMagnitude;
			bool flag2 = Vector3.Dot(this.mainCamera.transform.forward, vector2.normalized) < 0f;
			if (this.waypointVisual.IsOverlapping && this.waypointVisual.IsVisible && this.waypointVisual.BaseColorIndex != 1 && sqrMagnitude < this.maxDisplayDistanceSqr && sqrMagnitude > this.minDisplayDistanceSqr)
			{
				if (!flag2)
				{
					if (!this.altWaypointSelection.gameObject.activeInHierarchy)
					{
						this.altWaypointSelection.gameObject.SetActive(true);
					}
					Vector2 vector3 = RectTransformUtility.WorldToScreenPoint(this.mainCamera, shipPosition);
					float num = 0f;
					if (sqrMagnitude < this.startRadiusAdjustDistanceSqr)
					{
						if (sqrMagnitude > this.stopRadiusAdjustDistanceSqr)
						{
							num = 1f - (sqrMagnitude - this.stopRadiusAdjustDistanceSqr) / (this.startRadiusAdjustDistanceSqr - this.stopRadiusAdjustDistanceSqr);
						}
						else
						{
							num = 1f;
						}
					}
					float num2 = Mathf.Clamp(this.maxRadius * num * SpaceCombatManager.GetScalingAdjustmentFactor(), this.baseRadius, this.maxRadius);
					float num3 = 6.2831855f - this._incrementRadians * (float)this.waypointVisual.BaseColorIndex;
					vector3 -= new Vector2(Mathf.Cos(num3) * num2, Mathf.Sin(num3) * num2);
					this.altWaypointSelection.transform.position = vector3;
					return;
				}
				if (this.altWaypointSelection.gameObject.activeInHierarchy)
				{
					this.altWaypointSelection.gameObject.SetActive(false);
					return;
				}
			}
			else if (this.altWaypointSelection.gameObject.activeInHierarchy)
			{
				this.altWaypointSelection.gameObject.SetActive(false);
			}
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x001EEAEE File Offset: 0x001ECCEE
		private void OnWaypointCycled(WaypointsCycled e)
		{
			this.altWaypointSelection.color = this.waypointVisual.BaseColor;
			this.UpdateButtonSprites(this.waypointVisual.BaseColorIndex);
		}

		// Token: 0x060049E5 RID: 18917 RVA: 0x001EEB18 File Offset: 0x001ECD18
		private void UpdateButtonSprites(int baseColorIndex)
		{
			Sprite sprite;
			Sprite sprite2;
			switch (baseColorIndex)
			{
			case 2:
				sprite = this.normalIcon_1;
				sprite2 = this.hoverIcon_1;
				break;
			case 3:
				sprite = this.normalIcon_2;
				sprite2 = this.hoverIcon_2;
				break;
			case 4:
				sprite = this.normalIcon_3;
				sprite2 = this.hoverIcon_3;
				break;
			case 5:
				sprite = this.normalIcon_4;
				sprite2 = this.hoverIcon_4;
				break;
			case 6:
				sprite = this.normalIcon_5;
				sprite2 = this.hoverIcon_5;
				break;
			default:
				sprite = this.normalIcon_0;
				sprite2 = this.hoverIcon_0;
				break;
			}
			this._altWaypointSelectionButton.image.overrideSprite = sprite;
			SpriteState spriteState = new SpriteState
			{
				disabledSprite = sprite2,
				pressedSprite = sprite2,
				highlightedSprite = sprite2
			};
			this._altWaypointSelectionButton.spriteState = spriteState;
		}

		// Token: 0x04002A98 RID: 10904
		public Camera mainCamera;

		// Token: 0x04002A99 RID: 10905
		public TMP_Text dvText;

		// Token: 0x04002A9A RID: 10906
		public TMP_Text collisionText;

		// Token: 0x04002A9B RID: 10907
		public Canvas UIcanvas;

		// Token: 0x04002A9C RID: 10908
		public WaypointVisual waypointVisual;

		// Token: 0x04002A9D RID: 10909
		public Image altWaypointSelection;

		// Token: 0x04002A9E RID: 10910
		private Button _altWaypointSelectionButton;

		// Token: 0x04002A9F RID: 10911
		private bool altWaypointOnScreen;

		// Token: 0x04002AA0 RID: 10912
		public float maxDisplayDistance = 12.5f;

		// Token: 0x04002AA1 RID: 10913
		private float maxDisplayDistanceSqr;

		// Token: 0x04002AA2 RID: 10914
		public float minDisplayDistance = 0.75f;

		// Token: 0x04002AA3 RID: 10915
		private float minDisplayDistanceSqr;

		// Token: 0x04002AA4 RID: 10916
		public float baseRadius = 20f;

		// Token: 0x04002AA5 RID: 10917
		public float maxRadius = 50f;

		// Token: 0x04002AA6 RID: 10918
		public float startRadiusAdjustDistance = 10f;

		// Token: 0x04002AA7 RID: 10919
		private float startRadiusAdjustDistanceSqr;

		// Token: 0x04002AA8 RID: 10920
		public float stopRadiusAdjustDistance = 1.5f;

		// Token: 0x04002AA9 RID: 10921
		private float stopRadiusAdjustDistanceSqr;

		// Token: 0x04002AAA RID: 10922
		private float _incrementRadians;

		// Token: 0x04002AAB RID: 10923
		[Header("Waypoint Icons")]
		public Sprite normalIcon_0;

		// Token: 0x04002AAC RID: 10924
		public Sprite hoverIcon_0;

		// Token: 0x04002AAD RID: 10925
		public Sprite normalIcon_1;

		// Token: 0x04002AAE RID: 10926
		public Sprite hoverIcon_1;

		// Token: 0x04002AAF RID: 10927
		public Sprite normalIcon_2;

		// Token: 0x04002AB0 RID: 10928
		public Sprite hoverIcon_2;

		// Token: 0x04002AB1 RID: 10929
		public Sprite normalIcon_3;

		// Token: 0x04002AB2 RID: 10930
		public Sprite hoverIcon_3;

		// Token: 0x04002AB3 RID: 10931
		public Sprite normalIcon_4;

		// Token: 0x04002AB4 RID: 10932
		public Sprite hoverIcon_4;

		// Token: 0x04002AB5 RID: 10933
		public Sprite normalIcon_5;

		// Token: 0x04002AB6 RID: 10934
		public Sprite hoverIcon_5;

		// Token: 0x04002AB7 RID: 10935
		private bool collisionWarningFlag;

		// Token: 0x04002AB8 RID: 10936
		private Vector2 position;

		// Token: 0x04002AB9 RID: 10937
		public bool showingDVText;
	}
}
