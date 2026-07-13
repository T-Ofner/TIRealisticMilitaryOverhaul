using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000248 RID: 584
	[NativeHeader("Runtime/2D/Common/ScriptBindings/SpritesMarshalling.h")]
	[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
	[NativeHeader("Runtime/Graphics/SpriteUtility.h")]
	[ExcludeFromPreset]
	[NativeType("Runtime/Graphics/SpriteFrame.h")]
	public sealed class Sprite : Object
	{
		// Token: 0x06001905 RID: 6405 RVA: 0x0000D992 File Offset: 0x0000BB92
		[RequiredByNativeCode]
		private Sprite()
		{
		}

		// Token: 0x06001906 RID: 6406
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetPackingMode();

		// Token: 0x06001907 RID: 6407
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetPackingRotation();

		// Token: 0x06001908 RID: 6408
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetPacked();

		// Token: 0x06001909 RID: 6409 RVA: 0x000282BC File Offset: 0x000264BC
		internal Rect GetTextureRect()
		{
			Rect rect;
			this.GetTextureRect_Injected(out rect);
			return rect;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000282D4 File Offset: 0x000264D4
		internal Vector2 GetTextureRectOffset()
		{
			Vector2 vector;
			this.GetTextureRectOffset_Injected(out vector);
			return vector;
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000282EC File Offset: 0x000264EC
		internal Vector4 GetInnerUVs()
		{
			Vector4 vector;
			this.GetInnerUVs_Injected(out vector);
			return vector;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00028304 File Offset: 0x00026504
		internal Vector4 GetOuterUVs()
		{
			Vector4 vector;
			this.GetOuterUVs_Injected(out vector);
			return vector;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x0002831C File Offset: 0x0002651C
		internal Vector4 GetPadding()
		{
			Vector4 vector;
			this.GetPadding_Injected(out vector);
			return vector;
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x00028332 File Offset: 0x00026532
		[FreeFunction("SpritesBindings::CreateSpriteWithoutTextureScripting")]
		internal static Sprite CreateSpriteWithoutTextureScripting(Rect rect, Vector2 pivot, float pixelsToUnits, Texture2D texture)
		{
			return Sprite.CreateSpriteWithoutTextureScripting_Injected(ref rect, ref pivot, pixelsToUnits, texture);
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0002833F File Offset: 0x0002653F
		[FreeFunction("SpritesBindings::CreateSprite")]
		internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape)
		{
			return Sprite.CreateSprite_Injected(texture, ref rect, ref pivot, pixelsPerUnit, extrude, meshType, ref border, generateFallbackPhysicsShape);
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x00028354 File Offset: 0x00026554
		public Bounds bounds
		{
			get
			{
				Bounds bounds;
				this.get_bounds_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0002836C File Offset: 0x0002656C
		public Rect rect
		{
			get
			{
				Rect rect;
				this.get_rect_Injected(out rect);
				return rect;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x00028384 File Offset: 0x00026584
		public Vector4 border
		{
			get
			{
				Vector4 vector;
				this.get_border_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001913 RID: 6419
		public extern Texture2D texture
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06001914 RID: 6420
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Texture2D GetSecondaryTexture(int index);

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001915 RID: 6421
		public extern float pixelsPerUnit
		{
			[NativeMethod("GetPixelsToUnits")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001916 RID: 6422
		public extern float spriteAtlasTextureScale
		{
			[NativeMethod("GetSpriteAtlasTextureScale")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001917 RID: 6423
		public extern Texture2D associatedAlphaSplitTexture
		{
			[NativeMethod("GetAlphaTexture")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x0002839C File Offset: 0x0002659C
		public Vector2 pivot
		{
			[NativeMethod("GetPivotInPixels")]
			get
			{
				Vector2 vector;
				this.get_pivot_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x000283B4 File Offset: 0x000265B4
		public bool packed
		{
			get
			{
				return this.GetPacked() == 1;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x000283D0 File Offset: 0x000265D0
		public SpritePackingMode packingMode
		{
			get
			{
				return (SpritePackingMode)this.GetPackingMode();
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x000283E8 File Offset: 0x000265E8
		public SpritePackingRotation packingRotation
		{
			get
			{
				return (SpritePackingRotation)this.GetPackingRotation();
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x00028400 File Offset: 0x00026600
		public Rect textureRect
		{
			get
			{
				bool flag = this.packed && this.packingMode != SpritePackingMode.Rectangle;
				Rect rect;
				if (flag)
				{
					rect = Rect.zero;
				}
				else
				{
					rect = this.GetTextureRect();
				}
				return rect;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x0002843C File Offset: 0x0002663C
		public Vector2 textureRectOffset
		{
			get
			{
				bool flag = this.packed && this.packingMode != SpritePackingMode.Rectangle;
				Vector2 vector;
				if (flag)
				{
					vector = Vector2.zero;
				}
				else
				{
					vector = this.GetTextureRectOffset();
				}
				return vector;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600191E RID: 6430
		public extern Vector2[] vertices
		{
			[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600191F RID: 6431
		public extern ushort[] triangles
		{
			[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001920 RID: 6432
		public extern Vector2[] uv
		{
			[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06001921 RID: 6433
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int GetPhysicsShapeCount();

		// Token: 0x06001922 RID: 6434 RVA: 0x00028478 File Offset: 0x00026678
		public int GetPhysicsShapePointCount(int shapeIdx)
		{
			int physicsShapeCount = this.GetPhysicsShapeCount();
			bool flag = shapeIdx < 0 || shapeIdx >= physicsShapeCount;
			if (flag)
			{
				throw new IndexOutOfRangeException(string.Format("Index({0}) is out of bounds(0 - {1})", shapeIdx, physicsShapeCount - 1));
			}
			return this.Internal_GetPhysicsShapePointCount(shapeIdx);
		}

		// Token: 0x06001923 RID: 6435
		[NativeMethod("GetPhysicsShapePointCount")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int Internal_GetPhysicsShapePointCount(int shapeIdx);

		// Token: 0x06001924 RID: 6436 RVA: 0x000284C8 File Offset: 0x000266C8
		public int GetPhysicsShape(int shapeIdx, List<Vector2> physicsShape)
		{
			int physicsShapeCount = this.GetPhysicsShapeCount();
			bool flag = shapeIdx < 0 || shapeIdx >= physicsShapeCount;
			if (flag)
			{
				throw new IndexOutOfRangeException(string.Format("Index({0}) is out of bounds(0 - {1})", shapeIdx, physicsShapeCount - 1));
			}
			Sprite.GetPhysicsShapeImpl(this, shapeIdx, physicsShape);
			return physicsShape.Count;
		}

		// Token: 0x06001925 RID: 6437
		[FreeFunction("SpritesBindings::GetPhysicsShape", ThrowsException = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetPhysicsShapeImpl(Sprite sprite, int shapeIdx, List<Vector2> physicsShape);

		// Token: 0x06001926 RID: 6438 RVA: 0x00028520 File Offset: 0x00026720
		public void OverridePhysicsShape(IList<Vector2[]> physicsShapes)
		{
			for (int i = 0; i < physicsShapes.Count; i++)
			{
				Vector2[] array = physicsShapes[i];
				bool flag = array == null;
				if (flag)
				{
					throw new ArgumentNullException(string.Format("Physics Shape at {0} is null.", i));
				}
				bool flag2 = array.Length < 3;
				if (flag2)
				{
					throw new ArgumentException(string.Format("Physics Shape at {0} has less than 3 vertices ({1}).", i, array.Length));
				}
			}
			Sprite.OverridePhysicsShapeCount(this, physicsShapes.Count);
			for (int j = 0; j < physicsShapes.Count; j++)
			{
				Sprite.OverridePhysicsShape(this, physicsShapes[j], j);
			}
		}

		// Token: 0x06001927 RID: 6439
		[FreeFunction("SpritesBindings::OverridePhysicsShapeCount")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void OverridePhysicsShapeCount(Sprite sprite, int physicsShapeCount);

		// Token: 0x06001928 RID: 6440
		[FreeFunction("SpritesBindings::OverridePhysicsShape", ThrowsException = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void OverridePhysicsShape(Sprite sprite, Vector2[] physicsShape, int idx);

		// Token: 0x06001929 RID: 6441
		[FreeFunction("SpritesBindings::OverrideGeometry", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void OverrideGeometry(Vector2[] vertices, ushort[] triangles);

		// Token: 0x0600192A RID: 6442 RVA: 0x000285D0 File Offset: 0x000267D0
		internal static Sprite Create(Rect rect, Vector2 pivot, float pixelsToUnits, Texture2D texture)
		{
			return Sprite.CreateSpriteWithoutTextureScripting(rect, pivot, pixelsToUnits, texture);
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000285EC File Offset: 0x000267EC
		internal static Sprite Create(Rect rect, Vector2 pivot, float pixelsToUnits)
		{
			return Sprite.CreateSpriteWithoutTextureScripting(rect, pivot, pixelsToUnits, null);
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x00028608 File Offset: 0x00026808
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape)
		{
			bool flag = texture == null;
			Sprite sprite;
			if (flag)
			{
				sprite = null;
			}
			else
			{
				bool flag2 = rect.xMax > (float)texture.width || rect.yMax > (float)texture.height;
				if (flag2)
				{
					throw new ArgumentException(string.Format("Could not create sprite ({0}, {1}, {2}, {3}) from a {4}x{5} texture.", new object[] { rect.x, rect.y, rect.width, rect.height, texture.width, texture.height }));
				}
				bool flag3 = pixelsPerUnit <= 0f;
				if (flag3)
				{
					throw new ArgumentException("pixelsPerUnit must be set to a positive non-zero value.");
				}
				sprite = Sprite.CreateSprite(texture, rect, pivot, pixelsPerUnit, extrude, meshType, border, generateFallbackPhysicsShape);
			}
			return sprite;
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000286EC File Offset: 0x000268EC
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, meshType, border, false);
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00028710 File Offset: 0x00026910
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, meshType, Vector4.zero);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x00028734 File Offset: 0x00026934
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, extrude, SpriteMeshType.Tight);
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x00028754 File Offset: 0x00026954
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit)
		{
			return Sprite.Create(texture, rect, pivot, pixelsPerUnit, 0U);
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00028770 File Offset: 0x00026970
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot)
		{
			return Sprite.Create(texture, rect, pivot, 100f);
		}

		// Token: 0x06001932 RID: 6450
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetTextureRect_Injected(out Rect ret);

		// Token: 0x06001933 RID: 6451
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetTextureRectOffset_Injected(out Vector2 ret);

		// Token: 0x06001934 RID: 6452
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetInnerUVs_Injected(out Vector4 ret);

		// Token: 0x06001935 RID: 6453
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetOuterUVs_Injected(out Vector4 ret);

		// Token: 0x06001936 RID: 6454
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void GetPadding_Injected(out Vector4 ret);

		// Token: 0x06001937 RID: 6455
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Sprite CreateSpriteWithoutTextureScripting_Injected(ref Rect rect, ref Vector2 pivot, float pixelsToUnits, Texture2D texture);

		// Token: 0x06001938 RID: 6456
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Sprite CreateSprite_Injected(Texture2D texture, ref Rect rect, ref Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, ref Vector4 border, bool generateFallbackPhysicsShape);

		// Token: 0x06001939 RID: 6457
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_bounds_Injected(out Bounds ret);

		// Token: 0x0600193A RID: 6458
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_rect_Injected(out Rect ret);

		// Token: 0x0600193B RID: 6459
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_border_Injected(out Vector4 ret);

		// Token: 0x0600193C RID: 6460
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_pivot_Injected(out Vector2 ret);
	}
}
