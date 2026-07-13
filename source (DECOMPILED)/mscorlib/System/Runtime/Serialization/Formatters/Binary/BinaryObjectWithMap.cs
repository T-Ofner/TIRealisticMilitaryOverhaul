using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000713 RID: 1811
	internal sealed class BinaryObjectWithMap : IStreamable
	{
		// Token: 0x06004BA9 RID: 19369 RVA: 0x00002111 File Offset: 0x00000311
		internal BinaryObjectWithMap()
		{
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x0010E16D File Offset: 0x0010C36D
		internal BinaryObjectWithMap(BinaryHeaderEnum binaryHeaderEnum)
		{
			this.binaryHeaderEnum = binaryHeaderEnum;
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x0010E17C File Offset: 0x0010C37C
		internal void Set(int objectId, string name, int numMembers, string[] memberNames, int assemId)
		{
			this.objectId = objectId;
			this.name = name;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.assemId = assemId;
			if (assemId > 0)
			{
				this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMapAssemId;
				return;
			}
			this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMap;
		}

		// Token: 0x06004BAC RID: 19372 RVA: 0x0010E1B8 File Offset: 0x0010C3B8
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte((byte)this.binaryHeaderEnum);
			sout.WriteInt32(this.objectId);
			sout.WriteString(this.name);
			sout.WriteInt32(this.numMembers);
			for (int i = 0; i < this.numMembers; i++)
			{
				sout.WriteString(this.memberNames[i]);
			}
			if (this.assemId > 0)
			{
				sout.WriteInt32(this.assemId);
			}
		}

		// Token: 0x06004BAD RID: 19373 RVA: 0x0010E22C File Offset: 0x0010C42C
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.name = input.ReadString();
			this.numMembers = input.ReadInt32();
			this.memberNames = new string[this.numMembers];
			for (int i = 0; i < this.numMembers; i++)
			{
				this.memberNames[i] = input.ReadString();
			}
			if (this.binaryHeaderEnum == BinaryHeaderEnum.ObjectWithMapAssemId)
			{
				this.assemId = input.ReadInt32();
			}
		}

		// Token: 0x06004BAE RID: 19374 RVA: 0x00002194 File Offset: 0x00000394
		public void Dump()
		{
		}

		// Token: 0x06004BAF RID: 19375 RVA: 0x0010E2A4 File Offset: 0x0010C4A4
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			if (BCLDebug.CheckEnabled("BINARY"))
			{
				for (int i = 0; i < this.numMembers; i++)
				{
				}
				BinaryHeaderEnum binaryHeaderEnum = this.binaryHeaderEnum;
			}
		}

		// Token: 0x04002780 RID: 10112
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04002781 RID: 10113
		internal int objectId;

		// Token: 0x04002782 RID: 10114
		internal string name;

		// Token: 0x04002783 RID: 10115
		internal int numMembers;

		// Token: 0x04002784 RID: 10116
		internal string[] memberNames;

		// Token: 0x04002785 RID: 10117
		internal int assemId;
	}
}
