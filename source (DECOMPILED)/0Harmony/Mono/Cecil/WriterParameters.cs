using System;
using System.IO;
using System.Reflection;
using Mono.Cecil.Cil;

namespace Mono.Cecil
{
	// Token: 0x0200025C RID: 604
	internal sealed class WriterParameters
	{
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0002CE61 File Offset: 0x0002B061
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x0002CE69 File Offset: 0x0002B069
		public uint? Timestamp
		{
			get
			{
				return this.timestamp;
			}
			set
			{
				this.timestamp = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0002CE72 File Offset: 0x0002B072
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x0002CE7A File Offset: 0x0002B07A
		public Stream SymbolStream
		{
			get
			{
				return this.symbol_stream;
			}
			set
			{
				this.symbol_stream = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0002CE83 File Offset: 0x0002B083
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x0002CE8B File Offset: 0x0002B08B
		public ISymbolWriterProvider SymbolWriterProvider
		{
			get
			{
				return this.symbol_writer_provider;
			}
			set
			{
				this.symbol_writer_provider = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x0002CE94 File Offset: 0x0002B094
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x0002CE9C File Offset: 0x0002B09C
		public bool WriteSymbols
		{
			get
			{
				return this.write_symbols;
			}
			set
			{
				this.write_symbols = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0002CEA5 File Offset: 0x0002B0A5
		public bool HasStrongNameKey
		{
			get
			{
				return this.key_pair != null || this.key_blob != null || this.key_container != null;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0002CEC2 File Offset: 0x0002B0C2
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x0002CECA File Offset: 0x0002B0CA
		public byte[] StrongNameKeyBlob
		{
			get
			{
				return this.key_blob;
			}
			set
			{
				this.key_blob = value;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0002CED3 File Offset: 0x0002B0D3
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0002CEDB File Offset: 0x0002B0DB
		public string StrongNameKeyContainer
		{
			get
			{
				return this.key_container;
			}
			set
			{
				this.key_container = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0002CEE4 File Offset: 0x0002B0E4
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x0002CEEC File Offset: 0x0002B0EC
		public StrongNameKeyPair StrongNameKeyPair
		{
			get
			{
				return this.key_pair;
			}
			set
			{
				this.key_pair = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0002CEF5 File Offset: 0x0002B0F5
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x0002CEFD File Offset: 0x0002B0FD
		public bool DeterministicMvid { get; set; }

		// Token: 0x0400041A RID: 1050
		private uint? timestamp;

		// Token: 0x0400041B RID: 1051
		private Stream symbol_stream;

		// Token: 0x0400041C RID: 1052
		private ISymbolWriterProvider symbol_writer_provider;

		// Token: 0x0400041D RID: 1053
		private bool write_symbols;

		// Token: 0x0400041E RID: 1054
		private byte[] key_blob;

		// Token: 0x0400041F RID: 1055
		private string key_container;

		// Token: 0x04000420 RID: 1056
		private StrongNameKeyPair key_pair;
	}
}
