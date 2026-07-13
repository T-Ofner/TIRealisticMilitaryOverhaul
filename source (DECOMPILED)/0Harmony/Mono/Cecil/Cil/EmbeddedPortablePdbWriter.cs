using System;
using System.IO;
using System.IO.Compression;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002E5 RID: 741
	internal sealed class EmbeddedPortablePdbWriter : ISymbolWriter, IDisposable
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x0003D4A0 File Offset: 0x0003B6A0
		internal EmbeddedPortablePdbWriter(Stream stream, PortablePdbWriter writer)
		{
			this.stream = stream;
			this.writer = writer;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0003D4B6 File Offset: 0x0003B6B6
		public ISymbolReaderProvider GetReaderProvider()
		{
			return new EmbeddedPortablePdbReaderProvider();
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0003D4BD File Offset: 0x0003B6BD
		public void Write(MethodDebugInformation info)
		{
			this.writer.Write(info);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0003D4CC File Offset: 0x0003B6CC
		public ImageDebugHeader GetDebugHeader()
		{
			ImageDebugHeader debugHeader = this.writer.GetDebugHeader();
			ImageDebugDirectory imageDebugDirectory = new ImageDebugDirectory
			{
				Type = ImageDebugType.EmbeddedPortablePdb,
				MajorVersion = 256,
				MinorVersion = 256
			};
			MemoryStream memoryStream = new MemoryStream();
			BinaryStreamWriter binaryStreamWriter = new BinaryStreamWriter(memoryStream);
			binaryStreamWriter.WriteByte(77);
			binaryStreamWriter.WriteByte(80);
			binaryStreamWriter.WriteByte(68);
			binaryStreamWriter.WriteByte(66);
			binaryStreamWriter.WriteInt32((int)this.stream.Length);
			this.stream.Position = 0L;
			using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress, true))
			{
				this.stream.CopyTo(deflateStream);
			}
			imageDebugDirectory.SizeOfData = (int)memoryStream.Length;
			ImageDebugHeaderEntry[] array = new ImageDebugHeaderEntry[debugHeader.Entries.Length + 1];
			for (int i = 0; i < debugHeader.Entries.Length; i++)
			{
				array[i] = debugHeader.Entries[i];
			}
			array[array.Length - 1] = new ImageDebugHeaderEntry(imageDebugDirectory, memoryStream.ToArray());
			return new ImageDebugHeader(array);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0003D5EC File Offset: 0x0003B7EC
		public void Write()
		{
			this.writer.Write();
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0003D5F9 File Offset: 0x0003B7F9
		public void Dispose()
		{
			this.writer.Dispose();
		}

		// Token: 0x04000963 RID: 2403
		private readonly Stream stream;

		// Token: 0x04000964 RID: 2404
		private readonly PortablePdbWriter writer;
	}
}
