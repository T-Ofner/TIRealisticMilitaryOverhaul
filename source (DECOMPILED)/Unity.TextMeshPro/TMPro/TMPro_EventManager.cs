using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000070 RID: 112
	public static class TMPro_EventManager
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x00025EF7 File Offset: 0x000240F7
		public static void ON_MATERIAL_PROPERTY_CHANGED(bool isChanged, Material mat)
		{
			TMPro_EventManager.MATERIAL_PROPERTY_EVENT.Call(isChanged, mat);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00025F05 File Offset: 0x00024105
		public static void ON_FONT_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			TMPro_EventManager.FONT_PROPERTY_EVENT.Call(isChanged, obj);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00025F13 File Offset: 0x00024113
		public static void ON_SPRITE_ASSET_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			TMPro_EventManager.SPRITE_ASSET_PROPERTY_EVENT.Call(isChanged, obj);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00025F21 File Offset: 0x00024121
		public static void ON_TEXTMESHPRO_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			TMPro_EventManager.TEXTMESHPRO_PROPERTY_EVENT.Call(isChanged, obj);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00025F2F File Offset: 0x0002412F
		public static void ON_DRAG_AND_DROP_MATERIAL_CHANGED(GameObject sender, Material currentMaterial, Material newMaterial)
		{
			TMPro_EventManager.DRAG_AND_DROP_MATERIAL_EVENT.Call(sender, currentMaterial, newMaterial);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00025F3E File Offset: 0x0002413E
		public static void ON_TEXT_STYLE_PROPERTY_CHANGED(bool isChanged)
		{
			TMPro_EventManager.TEXT_STYLE_PROPERTY_EVENT.Call(isChanged);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00025F4B File Offset: 0x0002414B
		public static void ON_COLOR_GRADIENT_PROPERTY_CHANGED(global::UnityEngine.Object obj)
		{
			TMPro_EventManager.COLOR_GRADIENT_PROPERTY_EVENT.Call(obj);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00025F58 File Offset: 0x00024158
		public static void ON_TEXT_CHANGED(global::UnityEngine.Object obj)
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Call(obj);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00025F65 File Offset: 0x00024165
		public static void ON_TMP_SETTINGS_CHANGED()
		{
			TMPro_EventManager.TMP_SETTINGS_PROPERTY_EVENT.Call();
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00025F71 File Offset: 0x00024171
		public static void ON_RESOURCES_LOADED()
		{
			TMPro_EventManager.RESOURCE_LOAD_EVENT.Call();
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00025F7D File Offset: 0x0002417D
		public static void ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			TMPro_EventManager.TEXTMESHPRO_UGUI_PROPERTY_EVENT.Call(isChanged, obj);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00025F8B File Offset: 0x0002418B
		public static void ON_COMPUTE_DT_EVENT(object Sender, Compute_DT_EventArgs e)
		{
			TMPro_EventManager.COMPUTE_DT_EVENT.Call(Sender, e);
		}

		// Token: 0x040004EE RID: 1262
		public static readonly FastAction<object, Compute_DT_EventArgs> COMPUTE_DT_EVENT = new FastAction<object, Compute_DT_EventArgs>();

		// Token: 0x040004EF RID: 1263
		public static readonly FastAction<bool, Material> MATERIAL_PROPERTY_EVENT = new FastAction<bool, Material>();

		// Token: 0x040004F0 RID: 1264
		public static readonly FastAction<bool, global::UnityEngine.Object> FONT_PROPERTY_EVENT = new FastAction<bool, global::UnityEngine.Object>();

		// Token: 0x040004F1 RID: 1265
		public static readonly FastAction<bool, global::UnityEngine.Object> SPRITE_ASSET_PROPERTY_EVENT = new FastAction<bool, global::UnityEngine.Object>();

		// Token: 0x040004F2 RID: 1266
		public static readonly FastAction<bool, global::UnityEngine.Object> TEXTMESHPRO_PROPERTY_EVENT = new FastAction<bool, global::UnityEngine.Object>();

		// Token: 0x040004F3 RID: 1267
		public static readonly FastAction<GameObject, Material, Material> DRAG_AND_DROP_MATERIAL_EVENT = new FastAction<GameObject, Material, Material>();

		// Token: 0x040004F4 RID: 1268
		public static readonly FastAction<bool> TEXT_STYLE_PROPERTY_EVENT = new FastAction<bool>();

		// Token: 0x040004F5 RID: 1269
		public static readonly FastAction<global::UnityEngine.Object> COLOR_GRADIENT_PROPERTY_EVENT = new FastAction<global::UnityEngine.Object>();

		// Token: 0x040004F6 RID: 1270
		public static readonly FastAction TMP_SETTINGS_PROPERTY_EVENT = new FastAction();

		// Token: 0x040004F7 RID: 1271
		public static readonly FastAction RESOURCE_LOAD_EVENT = new FastAction();

		// Token: 0x040004F8 RID: 1272
		public static readonly FastAction<bool, global::UnityEngine.Object> TEXTMESHPRO_UGUI_PROPERTY_EVENT = new FastAction<bool, global::UnityEngine.Object>();

		// Token: 0x040004F9 RID: 1273
		public static readonly FastAction<global::UnityEngine.Object> TEXT_CHANGED_EVENT = new FastAction<global::UnityEngine.Object>();
	}
}
