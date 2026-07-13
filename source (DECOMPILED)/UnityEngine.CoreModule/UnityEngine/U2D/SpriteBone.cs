using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.U2D
{
	// Token: 0x0200024C RID: 588
	[NativeHeader("Runtime/2D/Common/SpriteDataMarshalling.h")]
	[MovedFrom("UnityEngine.Experimental.U2D")]
	[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
	[RequiredByNativeCode]
	[NativeType(CodegenOptions.Custom, "ScriptingSpriteBone")]
	[Serializable]
	public struct SpriteBone
	{
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x00028A20 File Offset: 0x00026C20
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x00028A38 File Offset: 0x00026C38
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x00028A44 File Offset: 0x00026C44
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x00028A5C File Offset: 0x00026C5C
		public Vector3 position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x00028A68 File Offset: 0x00026C68
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x00028A80 File Offset: 0x00026C80
		public Quaternion rotation
		{
			get
			{
				return this.m_Rotation;
			}
			set
			{
				this.m_Rotation = value;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x00028A8C File Offset: 0x00026C8C
		// (set) Token: 0x0600194E RID: 6478 RVA: 0x00028AA4 File Offset: 0x00026CA4
		public float length
		{
			get
			{
				return this.m_Length;
			}
			set
			{
				this.m_Length = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x00028AB0 File Offset: 0x00026CB0
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x00028AC8 File Offset: 0x00026CC8
		public int parentId
		{
			get
			{
				return this.m_ParentId;
			}
			set
			{
				this.m_ParentId = value;
			}
		}

		// Token: 0x04000847 RID: 2119
		[SerializeField]
		[NativeName("name")]
		private string m_Name;

		// Token: 0x04000848 RID: 2120
		[NativeName("position")]
		[SerializeField]
		private Vector3 m_Position;

		// Token: 0x04000849 RID: 2121
		[SerializeField]
		[NativeName("rotation")]
		private Quaternion m_Rotation;

		// Token: 0x0400084A RID: 2122
		[SerializeField]
		[NativeName("length")]
		private float m_Length;

		// Token: 0x0400084B RID: 2123
		[NativeName("parentId")]
		[SerializeField]
		private int m_ParentId;
	}
}
