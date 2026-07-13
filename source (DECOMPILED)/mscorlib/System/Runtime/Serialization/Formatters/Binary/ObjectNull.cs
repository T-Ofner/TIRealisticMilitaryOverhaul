using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000718 RID: 1816
	internal sealed class ObjectNull : IStreamable
	{
		// Token: 0x06004BC7 RID: 19399 RVA: 0x00002111 File Offset: 0x00000311
		internal ObjectNull()
		{
		}

		// Token: 0x06004BC8 RID: 19400 RVA: 0x0010E9BB File Offset: 0x0010CBBB
		internal void SetNullCount(int nullCount)
		{
			this.nullCount = nullCount;
		}

		// Token: 0x06004BC9 RID: 19401 RVA: 0x0010E9C4 File Offset: 0x0010CBC4
		public void Write(__BinaryWriter sout)
		{
			if (this.nullCount == 1)
			{
				sout.WriteByte(10);
				return;
			}
			if (this.nullCount < 256)
			{
				sout.WriteByte(13);
				sout.WriteByte((byte)this.nullCount);
				return;
			}
			sout.WriteByte(14);
			sout.WriteInt32(this.nullCount);
		}

		// Token: 0x06004BCA RID: 19402 RVA: 0x0010EA1A File Offset: 0x0010CC1A
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.Read(input, BinaryHeaderEnum.ObjectNull);
		}

		// Token: 0x06004BCB RID: 19403 RVA: 0x0010EA28 File Offset: 0x0010CC28
		public void Read(__BinaryParser input, BinaryHeaderEnum binaryHeaderEnum)
		{
			switch (binaryHeaderEnum)
			{
			case BinaryHeaderEnum.ObjectNull:
				this.nullCount = 1;
				return;
			case BinaryHeaderEnum.MessageEnd:
			case BinaryHeaderEnum.Assembly:
				break;
			case BinaryHeaderEnum.ObjectNullMultiple256:
				this.nullCount = (int)input.ReadByte();
				return;
			case BinaryHeaderEnum.ObjectNullMultiple:
				this.nullCount = input.ReadInt32();
				break;
			default:
				return;
			}
		}

		// Token: 0x06004BCC RID: 19404 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004BCD RID: 19405 RVA: 0x0010EA74 File Offset: 0x0010CC74
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			if (BCLDebug.CheckEnabled("BINARY") && this.nullCount != 1)
			{
				int num = this.nullCount;
			}
		}

		// Token: 0x0400279B RID: 10139
		internal int nullCount;
	}
}
