using System;
using System.Runtime.InteropServices;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Scripting;

namespace Unity.Profiling
{
	// Token: 0x02000033 RID: 51
	[UsedByNativeCode]
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	public readonly struct ProfilerCategory
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000024E7 File Offset: 0x000006E7
		public ProfilerCategory(string categoryName)
		{
			this.m_CategoryId = ProfilerUnsafeUtility.GetCategoryByName(categoryName);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000024F6 File Offset: 0x000006F6
		internal ProfilerCategory(ushort category)
		{
			this.m_CategoryId = category;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002500 File Offset: 0x00000700
		public string Name
		{
			get
			{
				ProfilerCategoryDescription categoryDescription = ProfilerUnsafeUtility.GetCategoryDescription(this.m_CategoryId);
				return ProfilerUnsafeUtility.Utf8ToString(categoryDescription.NameUtf8, categoryDescription.NameUtf8Len);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000252F File Offset: 0x0000072F
		public Color32 Color
		{
			get
			{
				return ProfilerUnsafeUtility.GetCategoryDescription(this.m_CategoryId).Color;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002544 File Offset: 0x00000744
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000089 RID: 137 RVA: 0x0000255C File Offset: 0x0000075C
		public static ProfilerCategory Render
		{
			get
			{
				return new ProfilerCategory(0);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002564 File Offset: 0x00000764
		public static ProfilerCategory Scripts
		{
			get
			{
				return new ProfilerCategory(1);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600008B RID: 139 RVA: 0x0000256C File Offset: 0x0000076C
		public static ProfilerCategory Gui
		{
			get
			{
				return new ProfilerCategory(4);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002574 File Offset: 0x00000774
		public static ProfilerCategory Physics
		{
			get
			{
				return new ProfilerCategory(5);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000257C File Offset: 0x0000077C
		public static ProfilerCategory Animation
		{
			get
			{
				return new ProfilerCategory(6);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002584 File Offset: 0x00000784
		public static ProfilerCategory Ai
		{
			get
			{
				return new ProfilerCategory(7);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000258C File Offset: 0x0000078C
		public static ProfilerCategory Audio
		{
			get
			{
				return new ProfilerCategory(8);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002594 File Offset: 0x00000794
		public static ProfilerCategory Video
		{
			get
			{
				return new ProfilerCategory(11);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000259D File Offset: 0x0000079D
		public static ProfilerCategory Particles
		{
			get
			{
				return new ProfilerCategory(12);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000025A6 File Offset: 0x000007A6
		public static ProfilerCategory Lighting
		{
			get
			{
				return new ProfilerCategory(13);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000025AF File Offset: 0x000007AF
		public static ProfilerCategory Network
		{
			get
			{
				return new ProfilerCategory(14);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000025B8 File Offset: 0x000007B8
		public static ProfilerCategory Loading
		{
			get
			{
				return new ProfilerCategory(15);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000025C1 File Offset: 0x000007C1
		public static ProfilerCategory Vr
		{
			get
			{
				return new ProfilerCategory(22);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000025CA File Offset: 0x000007CA
		public static ProfilerCategory Input
		{
			get
			{
				return new ProfilerCategory(30);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000025D3 File Offset: 0x000007D3
		public static ProfilerCategory Memory
		{
			get
			{
				return new ProfilerCategory(23);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000025DC File Offset: 0x000007DC
		public static ProfilerCategory VirtualTexturing
		{
			get
			{
				return new ProfilerCategory(31);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000025E5 File Offset: 0x000007E5
		public static ProfilerCategory Internal
		{
			get
			{
				return new ProfilerCategory(24);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000025EE File Offset: 0x000007EE
		internal static ProfilerCategory Any
		{
			get
			{
				return new ProfilerCategory(ushort.MaxValue);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000025FC File Offset: 0x000007FC
		public static implicit operator ushort(ProfilerCategory category)
		{
			return category.m_CategoryId;
		}

		// Token: 0x040000D6 RID: 214
		[FieldOffset(0)]
		private readonly ushort m_CategoryId;
	}
}
