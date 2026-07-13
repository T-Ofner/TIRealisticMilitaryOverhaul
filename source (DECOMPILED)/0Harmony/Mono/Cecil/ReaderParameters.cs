using System;
using System.IO;
using Mono.Cecil.Cil;

namespace Mono.Cecil
{
	// Token: 0x0200025A RID: 602
	internal sealed class ReaderParameters
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0002CCAE File Offset: 0x0002AEAE
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0002CCB6 File Offset: 0x0002AEB6
		public ReadingMode ReadingMode
		{
			get
			{
				return this.reading_mode;
			}
			set
			{
				this.reading_mode = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0002CCBF File Offset: 0x0002AEBF
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x0002CCC7 File Offset: 0x0002AEC7
		public bool InMemory
		{
			get
			{
				return this.in_memory;
			}
			set
			{
				this.in_memory = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0002CCD0 File Offset: 0x0002AED0
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0002CCD8 File Offset: 0x0002AED8
		public IAssemblyResolver AssemblyResolver
		{
			get
			{
				return this.assembly_resolver;
			}
			set
			{
				this.assembly_resolver = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0002CCE1 File Offset: 0x0002AEE1
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0002CCE9 File Offset: 0x0002AEE9
		public IMetadataResolver MetadataResolver
		{
			get
			{
				return this.metadata_resolver;
			}
			set
			{
				this.metadata_resolver = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0002CCF2 File Offset: 0x0002AEF2
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x0002CCFA File Offset: 0x0002AEFA
		public IMetadataImporterProvider MetadataImporterProvider
		{
			get
			{
				return this.metadata_importer_provider;
			}
			set
			{
				this.metadata_importer_provider = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0002CD03 File Offset: 0x0002AF03
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x0002CD0B File Offset: 0x0002AF0B
		public IReflectionImporterProvider ReflectionImporterProvider
		{
			get
			{
				return this.reflection_importer_provider;
			}
			set
			{
				this.reflection_importer_provider = value;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0002CD14 File Offset: 0x0002AF14
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x0002CD1C File Offset: 0x0002AF1C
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

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0002CD25 File Offset: 0x0002AF25
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x0002CD2D File Offset: 0x0002AF2D
		public ISymbolReaderProvider SymbolReaderProvider
		{
			get
			{
				return this.symbol_reader_provider;
			}
			set
			{
				this.symbol_reader_provider = value;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x0002CD36 File Offset: 0x0002AF36
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x0002CD3E File Offset: 0x0002AF3E
		public bool ReadSymbols
		{
			get
			{
				return this.read_symbols;
			}
			set
			{
				this.read_symbols = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x0002CD47 File Offset: 0x0002AF47
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0002CD4F File Offset: 0x0002AF4F
		public bool ThrowIfSymbolsAreNotMatching
		{
			get
			{
				return this.throw_symbols_mismatch;
			}
			set
			{
				this.throw_symbols_mismatch = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0002CD58 File Offset: 0x0002AF58
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x0002CD60 File Offset: 0x0002AF60
		public bool ReadWrite
		{
			get
			{
				return this.read_write;
			}
			set
			{
				this.read_write = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0002CD69 File Offset: 0x0002AF69
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x0002CD71 File Offset: 0x0002AF71
		public bool ApplyWindowsRuntimeProjections
		{
			get
			{
				return this.projections;
			}
			set
			{
				this.projections = value;
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0002CD7A File Offset: 0x0002AF7A
		public ReaderParameters()
			: this(ReadingMode.Deferred)
		{
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0002CD83 File Offset: 0x0002AF83
		public ReaderParameters(ReadingMode readingMode)
		{
			this.reading_mode = readingMode;
			this.throw_symbols_mismatch = true;
		}

		// Token: 0x04000406 RID: 1030
		private ReadingMode reading_mode;

		// Token: 0x04000407 RID: 1031
		internal IAssemblyResolver assembly_resolver;

		// Token: 0x04000408 RID: 1032
		internal IMetadataResolver metadata_resolver;

		// Token: 0x04000409 RID: 1033
		internal IMetadataImporterProvider metadata_importer_provider;

		// Token: 0x0400040A RID: 1034
		internal IReflectionImporterProvider reflection_importer_provider;

		// Token: 0x0400040B RID: 1035
		private Stream symbol_stream;

		// Token: 0x0400040C RID: 1036
		private ISymbolReaderProvider symbol_reader_provider;

		// Token: 0x0400040D RID: 1037
		private bool read_symbols;

		// Token: 0x0400040E RID: 1038
		private bool throw_symbols_mismatch;

		// Token: 0x0400040F RID: 1039
		private bool projections;

		// Token: 0x04000410 RID: 1040
		private bool in_memory;

		// Token: 0x04000411 RID: 1041
		private bool read_write;
	}
}
