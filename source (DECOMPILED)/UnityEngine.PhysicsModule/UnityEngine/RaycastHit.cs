using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200001A RID: 26
	[UsedByNativeCode]
	[NativeHeader("Modules/Physics/RaycastHit.h")]
	[NativeHeader("PhysicsScriptingClasses.h")]
	[NativeHeader("Runtime/Interfaces/IRaycast.h")]
	public struct RaycastHit
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002884 File Offset: 0x00000A84
		public Collider collider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Collider) as Collider;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000028A8 File Offset: 0x00000AA8
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000028C0 File Offset: 0x00000AC0
		public Vector3 point
		{
			get
			{
				return this.m_Point;
			}
			set
			{
				this.m_Point = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000028CC File Offset: 0x00000ACC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000028E4 File Offset: 0x00000AE4
		public Vector3 normal
		{
			get
			{
				return this.m_Normal;
			}
			set
			{
				this.m_Normal = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000028F0 File Offset: 0x00000AF0
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000293A File Offset: 0x00000B3A
		public Vector3 barycentricCoordinate
		{
			get
			{
				return new Vector3(1f - (this.m_UV.y + this.m_UV.x), this.m_UV.x, this.m_UV.y);
			}
			set
			{
				this.m_UV = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000294C File Offset: 0x00000B4C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002964 File Offset: 0x00000B64
		public float distance
		{
			get
			{
				return this.m_Distance;
			}
			set
			{
				this.m_Distance = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002970 File Offset: 0x00000B70
		public int triangleIndex
		{
			get
			{
				return (int)this.m_FaceID;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002988 File Offset: 0x00000B88
		[FreeFunction]
		private static Vector2 CalculateRaycastTexCoord(Collider collider, Vector2 uv, Vector3 pos, uint face, int textcoord)
		{
			Vector2 vector;
			RaycastHit.CalculateRaycastTexCoord_Injected(collider, ref uv, ref pos, face, textcoord, out vector);
			return vector;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000029A8 File Offset: 0x00000BA8
		public Vector2 textureCoord
		{
			get
			{
				return RaycastHit.CalculateRaycastTexCoord(this.collider, this.m_UV, this.m_Point, this.m_FaceID, 0);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000029D8 File Offset: 0x00000BD8
		public Vector2 textureCoord2
		{
			get
			{
				return RaycastHit.CalculateRaycastTexCoord(this.collider, this.m_UV, this.m_Point, this.m_FaceID, 1);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002A08 File Offset: 0x00000C08
		[Obsolete("Use textureCoord2 instead. (UnityUpgradable) -> textureCoord2")]
		public Vector2 textureCoord1
		{
			get
			{
				return this.textureCoord2;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002A20 File Offset: 0x00000C20
		public Transform transform
		{
			get
			{
				Rigidbody rigidbody = this.rigidbody;
				bool flag = rigidbody != null;
				Transform transform;
				if (flag)
				{
					transform = rigidbody.transform;
				}
				else
				{
					bool flag2 = this.collider != null;
					if (flag2)
					{
						transform = this.collider.transform;
					}
					else
					{
						transform = null;
					}
				}
				return transform;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002A6C File Offset: 0x00000C6C
		public Rigidbody rigidbody
		{
			get
			{
				return (this.collider != null) ? this.collider.attachedRigidbody : null;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002A9C File Offset: 0x00000C9C
		public ArticulationBody articulationBody
		{
			get
			{
				return (this.collider != null) ? this.collider.attachedArticulationBody : null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002ACC File Offset: 0x00000CCC
		public Vector2 lightmapCoord
		{
			get
			{
				Vector2 vector = RaycastHit.CalculateRaycastTexCoord(this.collider, this.m_UV, this.m_Point, this.m_FaceID, 1);
				bool flag = this.collider.GetComponent<Renderer>() != null;
				if (flag)
				{
					Vector4 lightmapScaleOffset = this.collider.GetComponent<Renderer>().lightmapScaleOffset;
					vector.x = vector.x * lightmapScaleOffset.x + lightmapScaleOffset.z;
					vector.y = vector.y * lightmapScaleOffset.y + lightmapScaleOffset.w;
				}
				return vector;
			}
		}

		// Token: 0x0600007D RID: 125
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void CalculateRaycastTexCoord_Injected(Collider collider, ref Vector2 uv, ref Vector3 pos, uint face, int textcoord, out Vector2 ret);

		// Token: 0x0400006A RID: 106
		[NativeName("point")]
		internal Vector3 m_Point;

		// Token: 0x0400006B RID: 107
		[NativeName("normal")]
		internal Vector3 m_Normal;

		// Token: 0x0400006C RID: 108
		[NativeName("faceID")]
		internal uint m_FaceID;

		// Token: 0x0400006D RID: 109
		[NativeName("distance")]
		internal float m_Distance;

		// Token: 0x0400006E RID: 110
		[NativeName("uv")]
		internal Vector2 m_UV;

		// Token: 0x0400006F RID: 111
		[NativeName("collider")]
		internal int m_Collider;
	}
}
