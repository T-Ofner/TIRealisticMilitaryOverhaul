using System;
using System.IO;

namespace Mono.Cecil.PE
{
	// Token: 0x0200029F RID: 671
	internal class BinaryStreamReader : BinaryReader
	{
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0003443F File Offset: 0x0003263F
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x0003444D File Offset: 0x0003264D
		public int Position
		{
			get
			{
				return (int)this.BaseStream.Position;
			}
			set
			{
				this.BaseStream.Position = (long)value;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0003445C File Offset: 0x0003265C
		public int Length
		{
			get
			{
				return (int)this.BaseStream.Length;
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0003446A File Offset: 0x0003266A
		public BinaryStreamReader(Stream stream)
			: base(stream)
		{
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00034473 File Offset: 0x00032673
		public void Advance(int bytes)
		{
			this.BaseStream.Seek((long)bytes, SeekOrigin.Current);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00034484 File Offset: 0x00032684
		public void MoveTo(uint position)
		{
			this.BaseStream.Seek((long)((ulong)position), SeekOrigin.Begin);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00034498 File Offset: 0x00032698
		public void Align(int align)
		{
			align--;
			int position = this.Position;
			this.Advance(((position + align) & ~align) - position);
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000344BF File Offset: 0x000326BF
		public DataDirectory ReadDataDirectory()
		{
			return new DataDirectory(this.ReadUInt32(), this.ReadUInt32());
		}
	}
}
