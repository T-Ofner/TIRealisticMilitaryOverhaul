using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D3 RID: 979
	public struct ShaderTagId : IEquatable<ShaderTagId>
	{
		// Token: 0x06002155 RID: 8533 RVA: 0x000382C6 File Offset: 0x000364C6
		public ShaderTagId(string name)
		{
			this.m_Id = Shader.TagToID(name);
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x000382D8 File Offset: 0x000364D8
		// (set) Token: 0x06002157 RID: 8535 RVA: 0x000382F0 File Offset: 0x000364F0
		internal int id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x000382FC File Offset: 0x000364FC
		public string name
		{
			get
			{
				return Shader.IDToTag(this.id);
			}
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x0003831C File Offset: 0x0003651C
		public override bool Equals(object obj)
		{
			return obj is ShaderTagId && this.Equals((ShaderTagId)obj);
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x00038348 File Offset: 0x00036548
		public bool Equals(ShaderTagId other)
		{
			return this.m_Id == other.m_Id;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x00038368 File Offset: 0x00036568
		public override int GetHashCode()
		{
			int num = 2079669542;
			return num * -1521134295 + this.m_Id.GetHashCode();
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x00038398 File Offset: 0x00036598
		public static bool operator ==(ShaderTagId tag1, ShaderTagId tag2)
		{
			return tag1.Equals(tag2);
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x000383B4 File Offset: 0x000365B4
		public static bool operator !=(ShaderTagId tag1, ShaderTagId tag2)
		{
			return !(tag1 == tag2);
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000383D0 File Offset: 0x000365D0
		public static explicit operator ShaderTagId(string name)
		{
			return new ShaderTagId(name);
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000383E8 File Offset: 0x000365E8
		public static explicit operator string(ShaderTagId tagId)
		{
			return tagId.name;
		}

		// Token: 0x04000C45 RID: 3141
		public static readonly ShaderTagId none = default(ShaderTagId);

		// Token: 0x04000C46 RID: 3142
		private int m_Id;
	}
}
