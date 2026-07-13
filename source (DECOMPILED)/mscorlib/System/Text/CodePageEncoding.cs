using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Text
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	internal sealed class CodePageEncoding : ISerializable, IObjectReference
	{
		// Token: 0x06001C37 RID: 7223 RVA: 0x0006A964 File Offset: 0x00068B64
		internal CodePageEncoding(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_codePage = (int)info.GetValue("m_codePage", typeof(int));
			try
			{
				this.m_isReadOnly = (bool)info.GetValue("m_isReadOnly", typeof(bool));
				this.encoderFallback = (EncoderFallback)info.GetValue("encoderFallback", typeof(EncoderFallback));
				this.decoderFallback = (DecoderFallback)info.GetValue("decoderFallback", typeof(DecoderFallback));
			}
			catch (SerializationException)
			{
				this.m_deserializedFromEverett = true;
				this.m_isReadOnly = true;
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x0006AA28 File Offset: 0x00068C28
		[SecurityCritical]
		public object GetRealObject(StreamingContext context)
		{
			this.realEncoding = Encoding.GetEncoding(this.m_codePage);
			if (!this.m_deserializedFromEverett && !this.m_isReadOnly)
			{
				this.realEncoding = (Encoding)this.realEncoding.Clone();
				this.realEncoding.EncoderFallback = this.encoderFallback;
				this.realEncoding.DecoderFallback = this.decoderFallback;
			}
			return this.realEncoding;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x0006AA94 File Offset: 0x00068C94
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new ArgumentException(Environment.GetResourceString("Internal error in the runtime."));
		}

		// Token: 0x04000FB9 RID: 4025
		[NonSerialized]
		private int m_codePage;

		// Token: 0x04000FBA RID: 4026
		[NonSerialized]
		private bool m_isReadOnly;

		// Token: 0x04000FBB RID: 4027
		[NonSerialized]
		private bool m_deserializedFromEverett;

		// Token: 0x04000FBC RID: 4028
		[NonSerialized]
		private EncoderFallback encoderFallback;

		// Token: 0x04000FBD RID: 4029
		[NonSerialized]
		private DecoderFallback decoderFallback;

		// Token: 0x04000FBE RID: 4030
		[NonSerialized]
		private Encoding realEncoding;

		// Token: 0x02000265 RID: 613
		[Serializable]
		internal sealed class Decoder : ISerializable, IObjectReference
		{
			// Token: 0x06001C3A RID: 7226 RVA: 0x0006AAA5 File Offset: 0x00068CA5
			internal Decoder(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				this.realEncoding = (Encoding)info.GetValue("encoding", typeof(Encoding));
			}

			// Token: 0x06001C3B RID: 7227 RVA: 0x0006AADB File Offset: 0x00068CDB
			[SecurityCritical]
			public object GetRealObject(StreamingContext context)
			{
				return this.realEncoding.GetDecoder();
			}

			// Token: 0x06001C3C RID: 7228 RVA: 0x0006AA94 File Offset: 0x00068C94
			[SecurityCritical]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				throw new ArgumentException(Environment.GetResourceString("Internal error in the runtime."));
			}

			// Token: 0x04000FBF RID: 4031
			[NonSerialized]
			private Encoding realEncoding;
		}
	}
}
