using System;
using System.IO;

namespace Mono.Cecil
{
	// Token: 0x02000213 RID: 531
	internal sealed class EmbeddedResource : Resource
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x000196B5 File Offset: 0x000178B5
		public override ResourceType ResourceType
		{
			get
			{
				return ResourceType.Embedded;
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x000276C0 File Offset: 0x000258C0
		public EmbeddedResource(string name, ManifestResourceAttributes attributes, byte[] data)
			: base(name, attributes)
		{
			this.data = data;
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x000276D1 File Offset: 0x000258D1
		public EmbeddedResource(string name, ManifestResourceAttributes attributes, Stream stream)
			: base(name, attributes)
		{
			this.stream = stream;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000276E2 File Offset: 0x000258E2
		internal EmbeddedResource(string name, ManifestResourceAttributes attributes, uint offset, MetadataReader reader)
			: base(name, attributes)
		{
			this.offset = new uint?(offset);
			this.reader = reader;
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00027700 File Offset: 0x00025900
		public Stream GetResourceStream()
		{
			if (this.stream != null)
			{
				return this.stream;
			}
			if (this.data != null)
			{
				return new MemoryStream(this.data);
			}
			if (this.offset != null)
			{
				return new MemoryStream(this.reader.GetManagedResource(this.offset.Value));
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00027760 File Offset: 0x00025960
		public byte[] GetResourceData()
		{
			if (this.stream != null)
			{
				return EmbeddedResource.ReadStream(this.stream);
			}
			if (this.data != null)
			{
				return this.data;
			}
			if (this.offset != null)
			{
				return this.reader.GetManagedResource(this.offset.Value);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x000277BC File Offset: 0x000259BC
		private static byte[] ReadStream(Stream stream)
		{
			int num3;
			if (stream.CanSeek)
			{
				int num = (int)stream.Length;
				byte[] array = new byte[num];
				int num2 = 0;
				while ((num3 = stream.Read(array, num2, num - num2)) > 0)
				{
					num2 += num3;
				}
				return array;
			}
			byte[] array2 = new byte[8192];
			MemoryStream memoryStream = new MemoryStream();
			while ((num3 = stream.Read(array2, 0, array2.Length)) > 0)
			{
				memoryStream.Write(array2, 0, num3);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x0400030C RID: 780
		private readonly MetadataReader reader;

		// Token: 0x0400030D RID: 781
		private uint? offset;

		// Token: 0x0400030E RID: 782
		private byte[] data;

		// Token: 0x0400030F RID: 783
		private Stream stream;
	}
}
