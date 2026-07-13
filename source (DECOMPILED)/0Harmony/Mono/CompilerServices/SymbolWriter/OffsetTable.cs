using System;
using System.IO;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000318 RID: 792
	internal class OffsetTable
	{
		// Token: 0x060013F9 RID: 5113 RVA: 0x0003F9A0 File Offset: 0x0003DBA0
		internal OffsetTable()
		{
			int platform = (int)Environment.OSVersion.Platform;
			if (platform != 4 && platform != 128)
			{
				this.FileFlags |= OffsetTable.Flags.WindowsFileNames;
			}
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0003F9F0 File Offset: 0x0003DBF0
		internal OffsetTable(BinaryReader reader, int major_version, int minor_version)
		{
			this.TotalFileSize = reader.ReadInt32();
			this.DataSectionOffset = reader.ReadInt32();
			this.DataSectionSize = reader.ReadInt32();
			this.CompileUnitCount = reader.ReadInt32();
			this.CompileUnitTableOffset = reader.ReadInt32();
			this.CompileUnitTableSize = reader.ReadInt32();
			this.SourceCount = reader.ReadInt32();
			this.SourceTableOffset = reader.ReadInt32();
			this.SourceTableSize = reader.ReadInt32();
			this.MethodCount = reader.ReadInt32();
			this.MethodTableOffset = reader.ReadInt32();
			this.MethodTableSize = reader.ReadInt32();
			this.TypeCount = reader.ReadInt32();
			this.AnonymousScopeCount = reader.ReadInt32();
			this.AnonymousScopeTableOffset = reader.ReadInt32();
			this.AnonymousScopeTableSize = reader.ReadInt32();
			this.LineNumberTable_LineBase = reader.ReadInt32();
			this.LineNumberTable_LineRange = reader.ReadInt32();
			this.LineNumberTable_OpcodeBase = reader.ReadInt32();
			this.FileFlags = (OffsetTable.Flags)reader.ReadInt32();
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0003FB0C File Offset: 0x0003DD0C
		internal void Write(BinaryWriter bw, int major_version, int minor_version)
		{
			bw.Write(this.TotalFileSize);
			bw.Write(this.DataSectionOffset);
			bw.Write(this.DataSectionSize);
			bw.Write(this.CompileUnitCount);
			bw.Write(this.CompileUnitTableOffset);
			bw.Write(this.CompileUnitTableSize);
			bw.Write(this.SourceCount);
			bw.Write(this.SourceTableOffset);
			bw.Write(this.SourceTableSize);
			bw.Write(this.MethodCount);
			bw.Write(this.MethodTableOffset);
			bw.Write(this.MethodTableSize);
			bw.Write(this.TypeCount);
			bw.Write(this.AnonymousScopeCount);
			bw.Write(this.AnonymousScopeTableOffset);
			bw.Write(this.AnonymousScopeTableSize);
			bw.Write(this.LineNumberTable_LineBase);
			bw.Write(this.LineNumberTable_LineRange);
			bw.Write(this.LineNumberTable_OpcodeBase);
			bw.Write((int)this.FileFlags);
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0003FC0C File Offset: 0x0003DE0C
		public override string ToString()
		{
			return string.Format("OffsetTable [{0} - {1}:{2} - {3}:{4}:{5} - {6}:{7}:{8} - {9}]", new object[] { this.TotalFileSize, this.DataSectionOffset, this.DataSectionSize, this.SourceCount, this.SourceTableOffset, this.SourceTableSize, this.MethodCount, this.MethodTableOffset, this.MethodTableSize, this.TypeCount });
		}

		// Token: 0x040009F6 RID: 2550
		public const int MajorVersion = 50;

		// Token: 0x040009F7 RID: 2551
		public const int MinorVersion = 0;

		// Token: 0x040009F8 RID: 2552
		public const long Magic = 5037318119232611860L;

		// Token: 0x040009F9 RID: 2553
		public int TotalFileSize;

		// Token: 0x040009FA RID: 2554
		public int DataSectionOffset;

		// Token: 0x040009FB RID: 2555
		public int DataSectionSize;

		// Token: 0x040009FC RID: 2556
		public int CompileUnitCount;

		// Token: 0x040009FD RID: 2557
		public int CompileUnitTableOffset;

		// Token: 0x040009FE RID: 2558
		public int CompileUnitTableSize;

		// Token: 0x040009FF RID: 2559
		public int SourceCount;

		// Token: 0x04000A00 RID: 2560
		public int SourceTableOffset;

		// Token: 0x04000A01 RID: 2561
		public int SourceTableSize;

		// Token: 0x04000A02 RID: 2562
		public int MethodCount;

		// Token: 0x04000A03 RID: 2563
		public int MethodTableOffset;

		// Token: 0x04000A04 RID: 2564
		public int MethodTableSize;

		// Token: 0x04000A05 RID: 2565
		public int TypeCount;

		// Token: 0x04000A06 RID: 2566
		public int AnonymousScopeCount;

		// Token: 0x04000A07 RID: 2567
		public int AnonymousScopeTableOffset;

		// Token: 0x04000A08 RID: 2568
		public int AnonymousScopeTableSize;

		// Token: 0x04000A09 RID: 2569
		public OffsetTable.Flags FileFlags;

		// Token: 0x04000A0A RID: 2570
		public int LineNumberTable_LineBase = -1;

		// Token: 0x04000A0B RID: 2571
		public int LineNumberTable_LineRange = 8;

		// Token: 0x04000A0C RID: 2572
		public int LineNumberTable_OpcodeBase = 9;

		// Token: 0x02000319 RID: 793
		[Flags]
		public enum Flags
		{
			// Token: 0x04000A0E RID: 2574
			IsAspxSource = 1,
			// Token: 0x04000A0F RID: 2575
			WindowsFileNames = 2
		}
	}
}
