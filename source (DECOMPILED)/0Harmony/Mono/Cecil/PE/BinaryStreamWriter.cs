using System;
using System.IO;

namespace Mono.Cecil.PE
{
	// Token: 0x020002A0 RID: 672
	internal class BinaryStreamWriter : BinaryWriter
	{
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x000344D2 File Offset: 0x000326D2
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x000344E0 File Offset: 0x000326E0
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

		// Token: 0x060010DF RID: 4319 RVA: 0x000344EF File Offset: 0x000326EF
		public BinaryStreamWriter(Stream stream)
			: base(stream)
		{
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x000344F8 File Offset: 0x000326F8
		public void WriteByte(byte value)
		{
			this.Write(value);
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x00034501 File Offset: 0x00032701
		public void WriteUInt16(ushort value)
		{
			this.Write(value);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0003450A File Offset: 0x0003270A
		public void WriteInt16(short value)
		{
			this.Write(value);
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00034513 File Offset: 0x00032713
		public void WriteUInt32(uint value)
		{
			this.Write(value);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0003451C File Offset: 0x0003271C
		public void WriteInt32(int value)
		{
			this.Write(value);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00034525 File Offset: 0x00032725
		public void WriteUInt64(ulong value)
		{
			this.Write(value);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0003452E File Offset: 0x0003272E
		public void WriteBytes(byte[] bytes)
		{
			this.Write(bytes);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x00034537 File Offset: 0x00032737
		public void WriteDataDirectory(DataDirectory directory)
		{
			this.Write(directory.VirtualAddress);
			this.Write(directory.Size);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x00034551 File Offset: 0x00032751
		public void WriteBuffer(ByteBuffer buffer)
		{
			this.Write(buffer.buffer, 0, buffer.length);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00034566 File Offset: 0x00032766
		protected void Advance(int bytes)
		{
			this.BaseStream.Seek((long)bytes, SeekOrigin.Current);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00034578 File Offset: 0x00032778
		public void Align(int align)
		{
			align--;
			int position = this.Position;
			int num = ((position + align) & ~align) - position;
			for (int i = 0; i < num; i++)
			{
				this.WriteByte(0);
			}
		}
	}
}
