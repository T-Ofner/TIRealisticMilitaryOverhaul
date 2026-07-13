using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E9 RID: 1001
	[RequireComponent(typeof(Transform))]
	[NativeType(Header = "Runtime/2D/Sorting/SortingGroup.h")]
	public sealed class SortingGroup : Behaviour
	{
		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002252 RID: 8786
		[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
		internal static extern int invalidSortingGroupID
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06002253 RID: 8787
		[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void UpdateAllSortingGroups();

		// Token: 0x06002254 RID: 8788
		[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern SortingGroup GetSortingGroupByIndex(int index);

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002255 RID: 8789
		// (set) Token: 0x06002256 RID: 8790
		public extern string sortingLayerName
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002257 RID: 8791
		// (set) Token: 0x06002258 RID: 8792
		public extern int sortingLayerID
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002259 RID: 8793
		// (set) Token: 0x0600225A RID: 8794
		public extern int sortingOrder
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600225B RID: 8795
		internal extern int sortingGroupID
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600225C RID: 8796
		internal extern int sortingGroupOrder
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x0600225D RID: 8797
		internal extern int index
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
