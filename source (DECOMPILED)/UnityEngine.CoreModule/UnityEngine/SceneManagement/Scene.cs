using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020002B8 RID: 696
	[NativeHeader("Runtime/Export/SceneManager/Scene.bindings.h")]
	[Serializable]
	public struct Scene
	{
		// Token: 0x06001C1B RID: 7195
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsValidInternal(int sceneHandle);

		// Token: 0x06001C1C RID: 7196
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetPathInternal(int sceneHandle);

		// Token: 0x06001C1D RID: 7197
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetNameInternal(int sceneHandle);

		// Token: 0x06001C1E RID: 7198
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetNameInternal(int sceneHandle, string name);

		// Token: 0x06001C1F RID: 7199
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetGUIDInternal(int sceneHandle);

		// Token: 0x06001C20 RID: 7200
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsSubScene(int sceneHandle);

		// Token: 0x06001C21 RID: 7201
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetIsSubScene(int sceneHandle, bool value);

		// Token: 0x06001C22 RID: 7202
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool GetIsLoadedInternal(int sceneHandle);

		// Token: 0x06001C23 RID: 7203
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Scene.LoadingState GetLoadingStateInternal(int sceneHandle);

		// Token: 0x06001C24 RID: 7204
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool GetIsDirtyInternal(int sceneHandle);

		// Token: 0x06001C25 RID: 7205
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetDirtyID(int sceneHandle);

		// Token: 0x06001C26 RID: 7206
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetBuildIndexInternal(int sceneHandle);

		// Token: 0x06001C27 RID: 7207
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetRootCountInternal(int sceneHandle);

		// Token: 0x06001C28 RID: 7208
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetRootGameObjectsInternal(int sceneHandle, object resultRootList);

		// Token: 0x06001C29 RID: 7209 RVA: 0x0002D965 File Offset: 0x0002BB65
		internal Scene(int handle)
		{
			this.m_Handle = handle;
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001C2A RID: 7210 RVA: 0x0002D970 File Offset: 0x0002BB70
		public int handle
		{
			get
			{
				return this.m_Handle;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x0002D988 File Offset: 0x0002BB88
		internal Scene.LoadingState loadingState
		{
			get
			{
				return Scene.GetLoadingStateInternal(this.handle);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001C2C RID: 7212 RVA: 0x0002D9A8 File Offset: 0x0002BBA8
		internal string guid
		{
			get
			{
				return Scene.GetGUIDInternal(this.handle);
			}
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x0002D9C8 File Offset: 0x0002BBC8
		public bool IsValid()
		{
			return Scene.IsValidInternal(this.handle);
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x0002D9E8 File Offset: 0x0002BBE8
		public string path
		{
			get
			{
				return Scene.GetPathInternal(this.handle);
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001C2F RID: 7215 RVA: 0x0002DA08 File Offset: 0x0002BC08
		// (set) Token: 0x06001C30 RID: 7216 RVA: 0x0002DA25 File Offset: 0x0002BC25
		public string name
		{
			get
			{
				return Scene.GetNameInternal(this.handle);
			}
			set
			{
				Scene.SetNameInternal(this.handle, value);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x0002DA38 File Offset: 0x0002BC38
		public bool isLoaded
		{
			get
			{
				return Scene.GetIsLoadedInternal(this.handle);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x0002DA58 File Offset: 0x0002BC58
		public int buildIndex
		{
			get
			{
				return Scene.GetBuildIndexInternal(this.handle);
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001C33 RID: 7219 RVA: 0x0002DA78 File Offset: 0x0002BC78
		public bool isDirty
		{
			get
			{
				return Scene.GetIsDirtyInternal(this.handle);
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x0002DA98 File Offset: 0x0002BC98
		internal int dirtyID
		{
			get
			{
				return Scene.GetDirtyID(this.handle);
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001C35 RID: 7221 RVA: 0x0002DAB8 File Offset: 0x0002BCB8
		public int rootCount
		{
			get
			{
				return Scene.GetRootCountInternal(this.handle);
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x0002DAD8 File Offset: 0x0002BCD8
		// (set) Token: 0x06001C37 RID: 7223 RVA: 0x0002DAF5 File Offset: 0x0002BCF5
		public bool isSubScene
		{
			get
			{
				return Scene.IsSubScene(this.handle);
			}
			set
			{
				Scene.SetIsSubScene(this.handle, value);
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x0002DB08 File Offset: 0x0002BD08
		public GameObject[] GetRootGameObjects()
		{
			List<GameObject> list = new List<GameObject>(this.rootCount);
			this.GetRootGameObjects(list);
			return list.ToArray();
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x0002DB34 File Offset: 0x0002BD34
		public void GetRootGameObjects(List<GameObject> rootGameObjects)
		{
			bool flag = rootGameObjects.Capacity < this.rootCount;
			if (flag)
			{
				rootGameObjects.Capacity = this.rootCount;
			}
			rootGameObjects.Clear();
			bool flag2 = !this.IsValid();
			if (flag2)
			{
				throw new ArgumentException("The scene is invalid.");
			}
			bool flag3 = !Application.isPlaying && !this.isLoaded;
			if (flag3)
			{
				throw new ArgumentException("The scene is not loaded.");
			}
			bool flag4 = this.rootCount == 0;
			if (!flag4)
			{
				Scene.GetRootGameObjectsInternal(this.handle, rootGameObjects);
			}
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x0002DBC0 File Offset: 0x0002BDC0
		public static bool operator ==(Scene lhs, Scene rhs)
		{
			return lhs.handle == rhs.handle;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
		public static bool operator !=(Scene lhs, Scene rhs)
		{
			return lhs.handle != rhs.handle;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x0002DC0C File Offset: 0x0002BE0C
		public override int GetHashCode()
		{
			return this.m_Handle;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0002DC24 File Offset: 0x0002BE24
		public override bool Equals(object other)
		{
			bool flag = !(other is Scene);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Scene scene = (Scene)other;
				flag2 = this.handle == scene.handle;
			}
			return flag2;
		}

		// Token: 0x0400091A RID: 2330
		[SerializeField]
		[HideInInspector]
		private int m_Handle;

		// Token: 0x020002B9 RID: 697
		internal enum LoadingState
		{
			// Token: 0x0400091C RID: 2332
			NotLoaded,
			// Token: 0x0400091D RID: 2333
			Loading,
			// Token: 0x0400091E RID: 2334
			Loaded,
			// Token: 0x0400091F RID: 2335
			Unloading
		}
	}
}
