using System;

namespace UnityEngine
{
	// Token: 0x02000234 RID: 564
	[Serializable]
	public struct Pose : IEquatable<Pose>
	{
		// Token: 0x06001825 RID: 6181 RVA: 0x00027140 File Offset: 0x00025340
		public Pose(Vector3 position, Quaternion rotation)
		{
			this.position = position;
			this.rotation = rotation;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00027154 File Offset: 0x00025354
		public override string ToString()
		{
			return UnityString.Format("({0}, {1})", new object[]
			{
				this.position.ToString(),
				this.rotation.ToString()
			});
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000271A0 File Offset: 0x000253A0
		public string ToString(string format)
		{
			return UnityString.Format("({0}, {1})", new object[]
			{
				this.position.ToString(format),
				this.rotation.ToString(format)
			});
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000271E0 File Offset: 0x000253E0
		public Pose GetTransformedBy(Pose lhs)
		{
			return new Pose
			{
				position = lhs.position + lhs.rotation * this.position,
				rotation = lhs.rotation * this.rotation
			};
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x00027238 File Offset: 0x00025438
		public Pose GetTransformedBy(Transform lhs)
		{
			return new Pose
			{
				position = lhs.TransformPoint(this.position),
				rotation = lhs.rotation * this.rotation
			};
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x00027280 File Offset: 0x00025480
		public Vector3 forward
		{
			get
			{
				return this.rotation * Vector3.forward;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x000272A4 File Offset: 0x000254A4
		public Vector3 right
		{
			get
			{
				return this.rotation * Vector3.right;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x000272C8 File Offset: 0x000254C8
		public Vector3 up
		{
			get
			{
				return this.rotation * Vector3.up;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x000272EC File Offset: 0x000254EC
		public static Pose identity
		{
			get
			{
				return Pose.k_Identity;
			}
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x00027304 File Offset: 0x00025504
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Pose);
			return !flag && this.Equals((Pose)obj);
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x00027338 File Offset: 0x00025538
		public bool Equals(Pose other)
		{
			return this.position == other.position && this.rotation == other.rotation;
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x00027374 File Offset: 0x00025574
		public override int GetHashCode()
		{
			return this.position.GetHashCode() ^ (this.rotation.GetHashCode() << 1);
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x000273AC File Offset: 0x000255AC
		public static bool operator ==(Pose a, Pose b)
		{
			return a.Equals(b);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x000273C8 File Offset: 0x000255C8
		public static bool operator !=(Pose a, Pose b)
		{
			return !(a == b);
		}

		// Token: 0x040007F1 RID: 2033
		public Vector3 position;

		// Token: 0x040007F2 RID: 2034
		public Quaternion rotation;

		// Token: 0x040007F3 RID: 2035
		private static readonly Pose k_Identity = new Pose(Vector3.zero, Quaternion.identity);
	}
}
