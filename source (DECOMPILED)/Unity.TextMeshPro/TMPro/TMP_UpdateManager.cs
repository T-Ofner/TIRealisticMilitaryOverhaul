using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200006D RID: 109
	public class TMP_UpdateManager
	{
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x000258A8 File Offset: 0x00023AA8
		private static TMP_UpdateManager instance
		{
			get
			{
				if (TMP_UpdateManager.s_Instance == null)
				{
					TMP_UpdateManager.s_Instance = new TMP_UpdateManager();
				}
				return TMP_UpdateManager.s_Instance;
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000258C0 File Offset: 0x00023AC0
		private TMP_UpdateManager()
		{
			Canvas.willRenderCanvases += this.DoRebuilds;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0002593C File Offset: 0x00023B3C
		internal static void RegisterTextObjectForUpdate(TMP_Text textObject)
		{
			TMP_UpdateManager.instance.InternalRegisterTextObjectForUpdate(textObject);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0002594C File Offset: 0x00023B4C
		private void InternalRegisterTextObjectForUpdate(TMP_Text textObject)
		{
			int instanceID = textObject.GetInstanceID();
			if (this.m_InternalUpdateLookup.Contains(instanceID))
			{
				return;
			}
			this.m_InternalUpdateLookup.Add(instanceID);
			this.m_InternalUpdateQueue.Add(textObject);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00025988 File Offset: 0x00023B88
		public static void RegisterTextElementForLayoutRebuild(TMP_Text element)
		{
			TMP_UpdateManager.instance.InternalRegisterTextElementForLayoutRebuild(element);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00025998 File Offset: 0x00023B98
		private void InternalRegisterTextElementForLayoutRebuild(TMP_Text element)
		{
			int instanceID = element.GetInstanceID();
			if (this.m_LayoutQueueLookup.Contains(instanceID))
			{
				return;
			}
			this.m_LayoutQueueLookup.Add(instanceID);
			this.m_LayoutRebuildQueue.Add(element);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000259D4 File Offset: 0x00023BD4
		public static void RegisterTextElementForGraphicRebuild(TMP_Text element)
		{
			TMP_UpdateManager.instance.InternalRegisterTextElementForGraphicRebuild(element);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x000259E4 File Offset: 0x00023BE4
		private void InternalRegisterTextElementForGraphicRebuild(TMP_Text element)
		{
			int instanceID = element.GetInstanceID();
			if (this.m_GraphicQueueLookup.Contains(instanceID))
			{
				return;
			}
			this.m_GraphicQueueLookup.Add(instanceID);
			this.m_GraphicRebuildQueue.Add(element);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00025A20 File Offset: 0x00023C20
		public static void RegisterTextElementForCullingUpdate(TMP_Text element)
		{
			TMP_UpdateManager.instance.InternalRegisterTextElementForCullingUpdate(element);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00025A30 File Offset: 0x00023C30
		private void InternalRegisterTextElementForCullingUpdate(TMP_Text element)
		{
			int instanceID = element.GetInstanceID();
			if (this.m_CullingUpdateLookup.Contains(instanceID))
			{
				return;
			}
			this.m_CullingUpdateLookup.Add(instanceID);
			this.m_CullingUpdateQueue.Add(element);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00025A6C File Offset: 0x00023C6C
		private void OnCameraPreCull()
		{
			this.DoRebuilds();
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00025A74 File Offset: 0x00023C74
		private void DoRebuilds()
		{
			for (int i = 0; i < this.m_InternalUpdateQueue.Count; i++)
			{
				this.m_InternalUpdateQueue[i].InternalUpdate();
			}
			for (int j = 0; j < this.m_LayoutRebuildQueue.Count; j++)
			{
				this.m_LayoutRebuildQueue[j].Rebuild(CanvasUpdate.Prelayout);
			}
			if (this.m_LayoutRebuildQueue.Count > 0)
			{
				this.m_LayoutRebuildQueue.Clear();
				this.m_LayoutQueueLookup.Clear();
			}
			for (int k = 0; k < this.m_GraphicRebuildQueue.Count; k++)
			{
				this.m_GraphicRebuildQueue[k].Rebuild(CanvasUpdate.PreRender);
			}
			if (this.m_GraphicRebuildQueue.Count > 0)
			{
				this.m_GraphicRebuildQueue.Clear();
				this.m_GraphicQueueLookup.Clear();
			}
			for (int l = 0; l < this.m_CullingUpdateQueue.Count; l++)
			{
				this.m_CullingUpdateQueue[l].UpdateCulling();
			}
			if (this.m_CullingUpdateQueue.Count > 0)
			{
				this.m_CullingUpdateQueue.Clear();
				this.m_CullingUpdateLookup.Clear();
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00025B8B File Offset: 0x00023D8B
		internal static void UnRegisterTextObjectForUpdate(TMP_Text textObject)
		{
			TMP_UpdateManager.instance.InternalUnRegisterTextObjectForUpdate(textObject);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00025B98 File Offset: 0x00023D98
		public static void UnRegisterTextElementForRebuild(TMP_Text element)
		{
			TMP_UpdateManager.instance.InternalUnRegisterTextElementForGraphicRebuild(element);
			TMP_UpdateManager.instance.InternalUnRegisterTextElementForLayoutRebuild(element);
			TMP_UpdateManager.instance.InternalUnRegisterTextObjectForUpdate(element);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00025BBC File Offset: 0x00023DBC
		private void InternalUnRegisterTextElementForGraphicRebuild(TMP_Text element)
		{
			int instanceID = element.GetInstanceID();
			this.m_GraphicRebuildQueue.Remove(element);
			this.m_GraphicQueueLookup.Remove(instanceID);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00025BEC File Offset: 0x00023DEC
		private void InternalUnRegisterTextElementForLayoutRebuild(TMP_Text element)
		{
			int instanceID = element.GetInstanceID();
			this.m_LayoutRebuildQueue.Remove(element);
			this.m_LayoutQueueLookup.Remove(instanceID);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00025C1C File Offset: 0x00023E1C
		private void InternalUnRegisterTextObjectForUpdate(TMP_Text textObject)
		{
			int instanceID = textObject.GetInstanceID();
			this.m_InternalUpdateQueue.Remove(textObject);
			this.m_InternalUpdateLookup.Remove(instanceID);
		}

		// Token: 0x040004D8 RID: 1240
		private static TMP_UpdateManager s_Instance;

		// Token: 0x040004D9 RID: 1241
		private readonly HashSet<int> m_LayoutQueueLookup = new HashSet<int>();

		// Token: 0x040004DA RID: 1242
		private readonly List<TMP_Text> m_LayoutRebuildQueue = new List<TMP_Text>();

		// Token: 0x040004DB RID: 1243
		private readonly HashSet<int> m_GraphicQueueLookup = new HashSet<int>();

		// Token: 0x040004DC RID: 1244
		private readonly List<TMP_Text> m_GraphicRebuildQueue = new List<TMP_Text>();

		// Token: 0x040004DD RID: 1245
		private readonly HashSet<int> m_InternalUpdateLookup = new HashSet<int>();

		// Token: 0x040004DE RID: 1246
		private readonly List<TMP_Text> m_InternalUpdateQueue = new List<TMP_Text>();

		// Token: 0x040004DF RID: 1247
		private readonly HashSet<int> m_CullingUpdateLookup = new HashSet<int>();

		// Token: 0x040004E0 RID: 1248
		private readonly List<TMP_Text> m_CullingUpdateQueue = new List<TMP_Text>();

		// Token: 0x040004E1 RID: 1249
		private static ProfilerMarker k_RegisterTextObjectForUpdateMarker = new ProfilerMarker("TMP.RegisterTextObjectForUpdate");

		// Token: 0x040004E2 RID: 1250
		private static ProfilerMarker k_RegisterTextElementForGraphicRebuildMarker = new ProfilerMarker("TMP.RegisterTextElementForGraphicRebuild");

		// Token: 0x040004E3 RID: 1251
		private static ProfilerMarker k_RegisterTextElementForCullingUpdateMarker = new ProfilerMarker("TMP.RegisterTextElementForCullingUpdate");

		// Token: 0x040004E4 RID: 1252
		private static ProfilerMarker k_UnregisterTextObjectForUpdateMarker = new ProfilerMarker("TMP.UnregisterTextObjectForUpdate");

		// Token: 0x040004E5 RID: 1253
		private static ProfilerMarker k_UnregisterTextElementForGraphicRebuildMarker = new ProfilerMarker("TMP.UnregisterTextElementForGraphicRebuild");
	}
}
