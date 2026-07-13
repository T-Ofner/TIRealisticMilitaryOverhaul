using System;
using System.Collections.Generic;
using UnityEngine;
using Vectrosity;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F0 RID: 2544
	public class WaypointPathRendering : IRenderPath
	{
		// Token: 0x06006121 RID: 24865 RVA: 0x002D2BE8 File Offset: 0x002D0DE8
		public WaypointPathRendering(string name)
		{
			this._name = name;
			this._pathSegmentPool = new Stack<WaypointPathRendering.PathSegment>();
			this._activePathSegmentMap = new Dictionary<int, List<WaypointPathRendering.PathSegment>>();
			this._highlightedPathSegments = new HashSet<int>();
			this._invalidPlacementPathSegments = new HashSet<int>();
		}

		// Token: 0x06006122 RID: 24866 RVA: 0x002D2C38 File Offset: 0x002D0E38
		public void ClearActivePathsToRender()
		{
			foreach (KeyValuePair<int, List<WaypointPathRendering.PathSegment>> keyValuePair in this._activePathSegmentMap)
			{
				foreach (WaypointPathRendering.PathSegment pathSegment in keyValuePair.Value)
				{
					pathSegment.ClearLine();
					this._pathSegmentPool.Push(pathSegment);
				}
				keyValuePair.Value.Clear();
			}
			this._activePathSegmentMap.Clear();
		}

		// Token: 0x06006123 RID: 24867 RVA: 0x002D2CEC File Offset: 0x002D0EEC
		public void SubmitPathToRender(List<Vector3> points, Color pathColor, int waypointID)
		{
			WaypointPathRendering.PathSegment pathSegment = this.ObtainPathSegment();
			pathSegment.RenderPath(points, pathColor);
			pathSegment.ToggleRenderPathDefaultColor(this._isRenderingWithDefaultColor);
			pathSegment.ToggleRenderPathHighlight(this._highlightedPathSegments.Contains(waypointID), this._invalidPlacementPathSegments.Contains(waypointID));
			this.MapPathSegmentToId(pathSegment, waypointID);
		}

		// Token: 0x06006124 RID: 24868 RVA: 0x002D2D3C File Offset: 0x002D0F3C
		public void SubmitPathToRender(List<Vector3> points, Color pathColor, Vector2 alphaBlend, int waypointID)
		{
			WaypointPathRendering.PathSegment pathSegment = this.ObtainPathSegment();
			if (!pathSegment.RenderPath(points, pathColor, alphaBlend))
			{
				pathSegment.ToggleRenderPathDefaultColor(this._isRenderingWithDefaultColor);
				pathSegment.ToggleRenderPathHighlight(this._highlightedPathSegments.Contains(waypointID), this._invalidPlacementPathSegments.Contains(waypointID));
			}
			this.MapPathSegmentToId(pathSegment, waypointID);
		}

		// Token: 0x06006125 RID: 24869 RVA: 0x002D2D90 File Offset: 0x002D0F90
		private WaypointPathRendering.PathSegment ObtainPathSegment()
		{
			WaypointPathRendering.PathSegment pathSegment;
			if (this._pathSegmentPool.Count != 0)
			{
				pathSegment = this._pathSegmentPool.Pop();
			}
			else
			{
				pathSegment = new WaypointPathRendering.PathSegment(this._name);
			}
			pathSegment.ToggleRenderState(this._isPathRendering);
			return pathSegment;
		}

		// Token: 0x06006126 RID: 24870 RVA: 0x002D2DD1 File Offset: 0x002D0FD1
		private void MapPathSegmentToId(WaypointPathRendering.PathSegment pathSegment, int waypointID)
		{
			if (!this._activePathSegmentMap.ContainsKey(waypointID))
			{
				this._activePathSegmentMap.Add(waypointID, new List<WaypointPathRendering.PathSegment>());
			}
			this._activePathSegmentMap[waypointID].Add(pathSegment);
		}

		// Token: 0x06006127 RID: 24871 RVA: 0x002D2E04 File Offset: 0x002D1004
		public void TogglePathRendering()
		{
			this._isPathRendering = !this._isPathRendering;
			foreach (KeyValuePair<int, List<WaypointPathRendering.PathSegment>> keyValuePair in this._activePathSegmentMap)
			{
				foreach (WaypointPathRendering.PathSegment pathSegment in keyValuePair.Value)
				{
					pathSegment.ToggleRenderState(this._isPathRendering);
				}
			}
		}

		// Token: 0x06006128 RID: 24872 RVA: 0x002D2EA8 File Offset: 0x002D10A8
		public void ToggleDefaultColorPathRender()
		{
			this._isRenderingWithDefaultColor = !this._isRenderingWithDefaultColor;
			foreach (KeyValuePair<int, List<WaypointPathRendering.PathSegment>> keyValuePair in this._activePathSegmentMap)
			{
				foreach (WaypointPathRendering.PathSegment pathSegment in keyValuePair.Value)
				{
					pathSegment.ToggleRenderPathDefaultColor(this._isRenderingWithDefaultColor);
				}
			}
		}

		// Token: 0x06006129 RID: 24873 RVA: 0x002D2F4C File Offset: 0x002D114C
		public void EnableHighlightSegment(int segmentWaypointId, bool shouldRenderAsInvalidPlacement)
		{
			this.ToggleHighlightSegment(segmentWaypointId, true, shouldRenderAsInvalidPlacement);
		}

		// Token: 0x0600612A RID: 24874 RVA: 0x002D2F57 File Offset: 0x002D1157
		public void DisableHighlightSegment(int segmentWaypointId)
		{
			this.ToggleHighlightSegment(segmentWaypointId, false, false);
		}

		// Token: 0x0600612B RID: 24875 RVA: 0x002D2F62 File Offset: 0x002D1162
		private void ToggleHighlightSegment(int segmentWaypointId, bool shouldHighlight, bool shouldRenderAsInvalidPlacement)
		{
			this.RegisterSegmentHighlightState(segmentWaypointId, shouldHighlight, shouldRenderAsInvalidPlacement);
			this.UpdateSegmentHighlightState(segmentWaypointId, shouldHighlight, shouldRenderAsInvalidPlacement);
		}

		// Token: 0x0600612C RID: 24876 RVA: 0x002D2F78 File Offset: 0x002D1178
		private void RegisterSegmentHighlightState(int segmentWaypointId, bool shouldHighlight, bool shouldRenderAsInvalidPlacement)
		{
			if (shouldHighlight)
			{
				if (!this._highlightedPathSegments.Contains(segmentWaypointId))
				{
					this._highlightedPathSegments.Add(segmentWaypointId);
				}
				if (shouldRenderAsInvalidPlacement && !this._invalidPlacementPathSegments.Contains(segmentWaypointId))
				{
					this._invalidPlacementPathSegments.Add(segmentWaypointId);
					return;
				}
			}
			else
			{
				this._highlightedPathSegments.Remove(segmentWaypointId);
				this._invalidPlacementPathSegments.Remove(segmentWaypointId);
			}
		}

		// Token: 0x0600612D RID: 24877 RVA: 0x002D2FDC File Offset: 0x002D11DC
		private void UpdateSegmentHighlightState(int segmentWaypointId, bool shouldHighlight, bool shouldRenderAsInvalidPlacement)
		{
			if (this._activePathSegmentMap.ContainsKey(segmentWaypointId))
			{
				foreach (WaypointPathRendering.PathSegment pathSegment in this._activePathSegmentMap[segmentWaypointId])
				{
					pathSegment.ToggleRenderPathHighlight(shouldHighlight, shouldRenderAsInvalidPlacement);
				}
			}
		}

		// Token: 0x0600612E RID: 24878 RVA: 0x002D3044 File Offset: 0x002D1244
		public void Destroy()
		{
			this.ClearActivePathsToRender();
			while (this._pathSegmentPool.Count != 0)
			{
				this._pathSegmentPool.Pop().Destroy();
			}
		}

		// Token: 0x040043F8 RID: 17400
		private readonly string _name;

		// Token: 0x040043F9 RID: 17401
		private readonly Stack<WaypointPathRendering.PathSegment> _pathSegmentPool;

		// Token: 0x040043FA RID: 17402
		private readonly Dictionary<int, List<WaypointPathRendering.PathSegment>> _activePathSegmentMap;

		// Token: 0x040043FB RID: 17403
		private readonly HashSet<int> _highlightedPathSegments;

		// Token: 0x040043FC RID: 17404
		private readonly HashSet<int> _invalidPlacementPathSegments;

		// Token: 0x040043FD RID: 17405
		private bool _isRenderingWithDefaultColor;

		// Token: 0x040043FE RID: 17406
		private bool _isPathRendering = true;

		// Token: 0x02001360 RID: 4960
		private class PathSegment
		{
			// Token: 0x06009021 RID: 36897 RVA: 0x0033F7FC File Offset: 0x0033D9FC
			public PathSegment(string name)
			{
				WaypointPathRendering.PathSegment.s_lineCount++;
				string text = string.Format("{0}_{1}", name, WaypointPathRendering.PathSegment.s_lineCount);
				this._line = new VectorLine(text, new List<Vector3>(), 0.5f, LineType.Continuous);
				this._line.layer = LayerMask.NameToLayer("Space Combat UI");
				this._line.Draw3DAuto();
				GameControl.spaceCombat.container.Add(text, this._line.rectTransform.gameObject, false, false);
			}

			// Token: 0x06009022 RID: 36898 RVA: 0x0033F8AA File Offset: 0x0033DAAA
			public void ToggleRenderState(bool shouldRender)
			{
				this._line.active = shouldRender;
			}

			// Token: 0x06009023 RID: 36899 RVA: 0x0033F8B8 File Offset: 0x0033DAB8
			public void ToggleRenderPathDefaultColor(bool shouldRenderDefault)
			{
				this._line.color = (shouldRenderDefault ? this._defaultColor : this._color);
			}

			// Token: 0x06009024 RID: 36900 RVA: 0x0033F8D6 File Offset: 0x0033DAD6
			public void ToggleRenderPathHighlight(bool shouldRenderHighlight, bool shouldRenderAsInvalidPlacement)
			{
				this._line.SetWidth(shouldRenderHighlight ? 1f : 0.5f);
				this._line.color = (shouldRenderAsInvalidPlacement ? Color.red : this._color);
			}

			// Token: 0x06009025 RID: 36901 RVA: 0x0033F90D File Offset: 0x0033DB0D
			public void RenderPath(List<Vector3> pathPoints, Color color)
			{
				this._color = color;
				this.ClearLine();
				this._line.points3.AddRange(pathPoints);
				this._line.color = this._color;
				this._line.smoothColor = false;
			}

			// Token: 0x06009026 RID: 36902 RVA: 0x0033F94C File Offset: 0x0033DB4C
			public bool RenderPath(List<Vector3> pathPoints, Color color, Vector2 alphaBlend)
			{
				this._color = color;
				this.ClearLine();
				this._line.points3.AddRange(pathPoints);
				this._line.smoothColor = true;
				int num = this._line.points3.Count - 1;
				if (num > 0)
				{
					List<Color> list = new List<Color>();
					for (int i = 0; i < num; i++)
					{
						Color color2 = this._color;
						color2.a = Mathf.Lerp(alphaBlend.x, alphaBlend.y, 1f - (float)i / (float)num);
						list.Add(color2);
					}
					this._line.SetColors(list);
					return true;
				}
				this._line.SetColor(this._color);
				return false;
			}

			// Token: 0x06009027 RID: 36903 RVA: 0x0033F9FD File Offset: 0x0033DBFD
			public void ClearLine()
			{
				this._line.points3.Clear();
			}

			// Token: 0x06009028 RID: 36904 RVA: 0x0033FA0F File Offset: 0x0033DC0F
			public void Destroy()
			{
				VectorLine.Destroy(ref this._line);
			}

			// Token: 0x0400707B RID: 28795
			private static int s_lineCount;

			// Token: 0x0400707C RID: 28796
			private readonly Color _defaultColor = new Color(91f, 109f, 113f, 255f);

			// Token: 0x0400707D RID: 28797
			private VectorLine _line;

			// Token: 0x0400707E RID: 28798
			private Color _color;

			// Token: 0x0400707F RID: 28799
			private const float baseWidth = 0.5f;

			// Token: 0x04007080 RID: 28800
			private const float highlightWidth = 1f;
		}
	}
}
