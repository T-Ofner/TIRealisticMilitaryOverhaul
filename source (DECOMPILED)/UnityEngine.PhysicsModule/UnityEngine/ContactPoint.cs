using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000029 RID: 41
	[UsedByNativeCode]
	[NativeHeader("Modules/Physics/MessageParameters.h")]
	public struct ContactPoint
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600023A RID: 570 RVA: 0x000036D4 File Offset: 0x000018D4
		public Vector3 point
		{
			get
			{
				return this.m_Point;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600023B RID: 571 RVA: 0x000036EC File Offset: 0x000018EC
		public Vector3 normal
		{
			get
			{
				return this.m_Normal;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00003704 File Offset: 0x00001904
		public Collider thisCollider
		{
			get
			{
				return ContactPoint.GetColliderByInstanceID(this.m_ThisColliderInstanceID);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00003724 File Offset: 0x00001924
		public Collider otherCollider
		{
			get
			{
				return ContactPoint.GetColliderByInstanceID(this.m_OtherColliderInstanceID);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00003744 File Offset: 0x00001944
		public float separation
		{
			get
			{
				return this.m_Separation;
			}
		}

		// Token: 0x0600023F RID: 575
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Collider GetColliderByInstanceID(int instanceID);

		// Token: 0x04000073 RID: 115
		internal Vector3 m_Point;

		// Token: 0x04000074 RID: 116
		internal Vector3 m_Normal;

		// Token: 0x04000075 RID: 117
		internal int m_ThisColliderInstanceID;

		// Token: 0x04000076 RID: 118
		internal int m_OtherColliderInstanceID;

		// Token: 0x04000077 RID: 119
		internal float m_Separation;
	}
}
