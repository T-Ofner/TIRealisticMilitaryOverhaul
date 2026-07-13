using System;
using System.Collections.Generic;
using System.IO;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000324 RID: 804
	internal class CompileUnitEntry : ICompileUnit
	{
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x00040307 File Offset: 0x0003E507
		public static int Size
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x000190F4 File Offset: 0x000172F4
		CompileUnitEntry ICompileUnit.Entry
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0004030A File Offset: 0x0003E50A
		public CompileUnitEntry(MonoSymbolFile file, SourceFileEntry source)
		{
			this.file = file;
			this.source = source;
			this.Index = file.AddCompileUnit(this);
			this.creating = true;
			this.namespaces = new List<NamespaceEntry>();
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0004033F File Offset: 0x0003E53F
		public void AddFile(SourceFileEntry file)
		{
			if (!this.creating)
			{
				throw new InvalidOperationException();
			}
			if (this.include_files == null)
			{
				this.include_files = new List<SourceFileEntry>();
			}
			this.include_files.Add(file);
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x0004036E File Offset: 0x0003E56E
		public SourceFileEntry SourceFile
		{
			get
			{
				if (this.creating)
				{
					return this.source;
				}
				this.ReadData();
				return this.source;
			}
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x0004038C File Offset: 0x0003E58C
		public int DefineNamespace(string name, string[] using_clauses, int parent)
		{
			if (!this.creating)
			{
				throw new InvalidOperationException();
			}
			int nextNamespaceIndex = this.file.GetNextNamespaceIndex();
			NamespaceEntry namespaceEntry = new NamespaceEntry(name, nextNamespaceIndex, using_clauses, parent);
			this.namespaces.Add(namespaceEntry);
			return nextNamespaceIndex;
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x000403CC File Offset: 0x0003E5CC
		internal void WriteData(MyBinaryWriter bw)
		{
			this.DataOffset = (int)bw.BaseStream.Position;
			bw.WriteLeb128(this.source.Index);
			int num = ((this.include_files != null) ? this.include_files.Count : 0);
			bw.WriteLeb128(num);
			if (this.include_files != null)
			{
				foreach (SourceFileEntry sourceFileEntry in this.include_files)
				{
					bw.WriteLeb128(sourceFileEntry.Index);
				}
			}
			bw.WriteLeb128(this.namespaces.Count);
			foreach (NamespaceEntry namespaceEntry in this.namespaces)
			{
				namespaceEntry.Write(this.file, bw);
			}
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x000404C8 File Offset: 0x0003E6C8
		internal void Write(BinaryWriter bw)
		{
			bw.Write(this.Index);
			bw.Write(this.DataOffset);
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000404E2 File Offset: 0x0003E6E2
		internal CompileUnitEntry(MonoSymbolFile file, MyBinaryReader reader)
		{
			this.file = file;
			this.Index = reader.ReadInt32();
			this.DataOffset = reader.ReadInt32();
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00040509 File Offset: 0x0003E709
		public void ReadAll()
		{
			this.ReadData();
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00040514 File Offset: 0x0003E714
		private void ReadData()
		{
			if (this.creating)
			{
				throw new InvalidOperationException();
			}
			MonoSymbolFile monoSymbolFile = this.file;
			lock (monoSymbolFile)
			{
				if (this.namespaces == null)
				{
					MyBinaryReader binaryReader = this.file.BinaryReader;
					int num = (int)binaryReader.BaseStream.Position;
					binaryReader.BaseStream.Position = (long)this.DataOffset;
					int num2 = binaryReader.ReadLeb128();
					this.source = this.file.GetSourceFile(num2);
					int num3 = binaryReader.ReadLeb128();
					if (num3 > 0)
					{
						this.include_files = new List<SourceFileEntry>();
						for (int i = 0; i < num3; i++)
						{
							this.include_files.Add(this.file.GetSourceFile(binaryReader.ReadLeb128()));
						}
					}
					int num4 = binaryReader.ReadLeb128();
					this.namespaces = new List<NamespaceEntry>();
					for (int j = 0; j < num4; j++)
					{
						this.namespaces.Add(new NamespaceEntry(this.file, binaryReader));
					}
					binaryReader.BaseStream.Position = (long)num;
				}
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x0004063C File Offset: 0x0003E83C
		public NamespaceEntry[] Namespaces
		{
			get
			{
				this.ReadData();
				NamespaceEntry[] array = new NamespaceEntry[this.namespaces.Count];
				this.namespaces.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x00040670 File Offset: 0x0003E870
		public SourceFileEntry[] IncludeFiles
		{
			get
			{
				this.ReadData();
				if (this.include_files == null)
				{
					return new SourceFileEntry[0];
				}
				SourceFileEntry[] array = new SourceFileEntry[this.include_files.Count];
				this.include_files.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04000A34 RID: 2612
		public readonly int Index;

		// Token: 0x04000A35 RID: 2613
		private int DataOffset;

		// Token: 0x04000A36 RID: 2614
		private MonoSymbolFile file;

		// Token: 0x04000A37 RID: 2615
		private SourceFileEntry source;

		// Token: 0x04000A38 RID: 2616
		private List<SourceFileEntry> include_files;

		// Token: 0x04000A39 RID: 2617
		private List<NamespaceEntry> namespaces;

		// Token: 0x04000A3A RID: 2618
		private bool creating;
	}
}
