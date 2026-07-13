using System;

namespace Mono.Cecil
{
	// Token: 0x0200029C RID: 668
	internal struct MetadataToken : IEquatable<MetadataToken>
	{
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x00033FDC File Offset: 0x000321DC
		public uint RID
		{
			get
			{
				return this.token & 16777215U;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x00033FEA File Offset: 0x000321EA
		public TokenType TokenType
		{
			get
			{
				return (TokenType)(this.token & 4278190080U);
			}
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x00033FF8 File Offset: 0x000321F8
		public MetadataToken(uint token)
		{
			this.token = token;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x00034001 File Offset: 0x00032201
		public MetadataToken(TokenType type)
		{
			this = new MetadataToken(type, 0);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0003400B File Offset: 0x0003220B
		public MetadataToken(TokenType type, uint rid)
		{
			this.token = (uint)(type | (TokenType)rid);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0003400B File Offset: 0x0003220B
		public MetadataToken(TokenType type, int rid)
		{
			this.token = (uint)(type | (TokenType)rid);
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00034016 File Offset: 0x00032216
		public int ToInt32()
		{
			return (int)this.token;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x00034016 File Offset: 0x00032216
		public uint ToUInt32()
		{
			return this.token;
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00034016 File Offset: 0x00032216
		public override int GetHashCode()
		{
			return (int)this.token;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0003401E File Offset: 0x0003221E
		public bool Equals(MetadataToken other)
		{
			return other.token == this.token;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0003402E File Offset: 0x0003222E
		public override bool Equals(object obj)
		{
			return obj is MetadataToken && ((MetadataToken)obj).token == this.token;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0003404D File Offset: 0x0003224D
		public static bool operator ==(MetadataToken one, MetadataToken other)
		{
			return one.token == other.token;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0003405D File Offset: 0x0003225D
		public static bool operator !=(MetadataToken one, MetadataToken other)
		{
			return one.token != other.token;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x00034070 File Offset: 0x00032270
		public override string ToString()
		{
			return string.Format("[{0}:0x{1}]", this.TokenType, this.RID.ToString("x4"));
		}

		// Token: 0x040005E8 RID: 1512
		private readonly uint token;

		// Token: 0x040005E9 RID: 1513
		public static readonly MetadataToken Zero = new MetadataToken(0U);
	}
}
