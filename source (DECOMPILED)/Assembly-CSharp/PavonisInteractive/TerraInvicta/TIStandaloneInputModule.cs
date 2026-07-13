using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E9 RID: 1769
	public class TIStandaloneInputModule : StandaloneInputModule
	{
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060029A1 RID: 10657 RVA: 0x000E1BBF File Offset: 0x000DFDBF
		public static TIStandaloneInputModule current
		{
			get
			{
				return EventSystem.current.currentInputModule as TIStandaloneInputModule;
			}
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x000E1BD0 File Offset: 0x000DFDD0
		protected override void Start()
		{
			base.Start();
			this.layerUI = LayerMask.NameToLayer("UI");
			this.layerSpaceCombatUI = LayerMask.NameToLayer("Space Combat UI");
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000E1BF8 File Offset: 0x000DFDF8
		public PointerEventData GetPointerData()
		{
			if (this.m_PointerData.ContainsKey(-1))
			{
				return this.m_PointerData[-1];
			}
			return null;
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x000E1C18 File Offset: 0x000DFE18
		public string GetPointerLayerName()
		{
			int pointerLayerID = this.GetPointerLayerID();
			if (pointerLayerID == -1)
			{
				return "";
			}
			return LayerMask.LayerToName(pointerLayerID);
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000E1C3C File Offset: 0x000DFE3C
		public int GetPointerLayerID()
		{
			PointerEventData pointerData = this.GetPointerData();
			if (pointerData == null)
			{
				return -1;
			}
			RaycastResult pointerCurrentRaycast = pointerData.pointerCurrentRaycast;
			if (pointerCurrentRaycast.isValid)
			{
				return pointerCurrentRaycast.gameObject.layer;
			}
			return -1;
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000E1C74 File Offset: 0x000DFE74
		public bool IsPointerOverUIGameObject()
		{
			int pointerLayerID = this.GetPointerLayerID();
			return pointerLayerID != -1 && pointerLayerID == this.layerUI;
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000E1C98 File Offset: 0x000DFE98
		public bool IsPointerOverSpaceCombatUIGameObject()
		{
			int num = 1 << this.layerSpaceCombatUI;
			PointerEventData pointerData = this.GetPointerData();
			if (Physics.Raycast(Camera.main.ScreenPointToRay(pointerData.position), 3.4028235E+38f, num))
			{
				return true;
			}
			int pointerLayerID = this.GetPointerLayerID();
			return pointerLayerID != -1 && pointerLayerID == this.layerSpaceCombatUI;
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000E1CF4 File Offset: 0x000DFEF4
		public bool IsPointerOverAltWaypointSelectionUI()
		{
			PointerEventData pointerData = this.GetPointerData();
			if (pointerData == null)
			{
				return false;
			}
			RaycastResult pointerCurrentRaycast = pointerData.pointerCurrentRaycast;
			return pointerCurrentRaycast.isValid && pointerCurrentRaycast.gameObject.name == "Select Waypoint Button";
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000E1D38 File Offset: 0x000DFF38
		public bool IsPointerOverSurfaceIcon()
		{
			PointerEventData pointerData = this.GetPointerData();
			if (pointerData == null)
			{
				return false;
			}
			RaycastResult pointerCurrentRaycast = pointerData.pointerCurrentRaycast;
			if (!pointerCurrentRaycast.isValid)
			{
				return false;
			}
			string name = pointerCurrentRaycast.gameObject.name;
			return name == "CentralIcon" || name.StartsWith("CP");
		}

		// Token: 0x04001FC5 RID: 8133
		private int layerUI;

		// Token: 0x04001FC6 RID: 8134
		private int layerSpaceCombatUI;
	}
}
