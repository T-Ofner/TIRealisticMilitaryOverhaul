using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Mono.Security.Authenticode;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020006AD RID: 1709
	[ComVisible(true)]
	[MonoTODO("X509ContentType.SerializedCert isn't supported (anywhere in the class)")]
	[Serializable]
	public class X509Certificate : IDeserializationCallback, ISerializable, IDisposable
	{
		// Token: 0x060048CC RID: 18636 RVA: 0x00106A32 File Offset: 0x00104C32
		public static X509Certificate CreateFromCertFile(string filename)
		{
			return new X509Certificate(File.ReadAllBytes(filename));
		}

		// Token: 0x060048CD RID: 18637 RVA: 0x00106A40 File Offset: 0x00104C40
		[MonoTODO("Incomplete - minimal validation in this version")]
		public static X509Certificate CreateFromSignedFile(string filename)
		{
			try
			{
				AuthenticodeDeformatter authenticodeDeformatter = new AuthenticodeDeformatter(filename);
				if (authenticodeDeformatter.SigningCertificate != null)
				{
					return new X509Certificate(authenticodeDeformatter.SigningCertificate.RawData);
				}
			}
			catch (SecurityException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new COMException(Locale.GetText("Couldn't extract digital signature from {0}.", new object[] { filename }), ex);
			}
			throw new CryptographicException(Locale.GetText("{0} isn't signed.", new object[] { filename }));
		}

		// Token: 0x060048CE RID: 18638 RVA: 0x00106AC8 File Offset: 0x00104CC8
		internal X509Certificate(byte[] data, bool dates)
		{
			if (data != null)
			{
				this.Import(data, null, X509KeyStorageFlags.DefaultKeySet);
				this.hideDates = !dates;
			}
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x00106AE6 File Offset: 0x00104CE6
		public X509Certificate(byte[] data)
			: this(data, true)
		{
		}

		// Token: 0x060048D0 RID: 18640 RVA: 0x00106AF0 File Offset: 0x00104CF0
		public X509Certificate(IntPtr handle)
		{
			if (handle == IntPtr.Zero)
			{
				throw new ArgumentException("Invalid handle.");
			}
			this.impl = X509Helper.InitFromHandle(handle);
		}

		// Token: 0x060048D1 RID: 18641 RVA: 0x00106B1C File Offset: 0x00104D1C
		internal X509Certificate(X509CertificateImpl impl)
		{
			if (impl == null)
			{
				throw new ArgumentNullException("impl");
			}
			this.impl = X509Helper.InitFromCertificate(impl);
		}

		// Token: 0x060048D2 RID: 18642 RVA: 0x00106B3E File Offset: 0x00104D3E
		public X509Certificate(X509Certificate cert)
		{
			if (cert == null)
			{
				throw new ArgumentNullException("cert");
			}
			this.impl = X509Helper.InitFromCertificate(cert);
			this.hideDates = false;
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x00106B67 File Offset: 0x00104D67
		internal void ImportHandle(X509CertificateImpl impl)
		{
			this.Reset();
			this.impl = impl;
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060048D4 RID: 18644 RVA: 0x00106B76 File Offset: 0x00104D76
		internal X509CertificateImpl Impl
		{
			get
			{
				X509Helper.ThrowIfContextInvalid(this.impl);
				return this.impl;
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x060048D5 RID: 18645 RVA: 0x00106B89 File Offset: 0x00104D89
		internal bool IsValid
		{
			get
			{
				return X509Helper.IsValid(this.impl);
			}
		}

		// Token: 0x060048D6 RID: 18646 RVA: 0x00106B96 File Offset: 0x00104D96
		internal void ThrowIfContextInvalid()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
		}

		// Token: 0x060048D7 RID: 18647 RVA: 0x00106BA4 File Offset: 0x00104DA4
		public virtual bool Equals(X509Certificate other)
		{
			if (other == null)
			{
				return false;
			}
			if (X509Helper.IsValid(other.impl))
			{
				return object.Equals(this.impl, other.impl);
			}
			if (!X509Helper.IsValid(this.impl))
			{
				return true;
			}
			throw new CryptographicException(Locale.GetText("Certificate instance is empty."));
		}

		// Token: 0x060048D8 RID: 18648 RVA: 0x00106BF3 File Offset: 0x00104DF3
		public virtual byte[] GetCertHash()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetCertHash();
		}

		// Token: 0x060048D9 RID: 18649 RVA: 0x00106C0B File Offset: 0x00104E0B
		public virtual string GetCertHashString()
		{
			return X509Helper.ToHexString(this.GetCertHash());
		}

		// Token: 0x060048DA RID: 18650 RVA: 0x00106C18 File Offset: 0x00104E18
		public virtual string GetEffectiveDateString()
		{
			if (this.hideDates)
			{
				return null;
			}
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetValidFrom().ToLocalTime().ToString();
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x00106C58 File Offset: 0x00104E58
		public virtual string GetExpirationDateString()
		{
			if (this.hideDates)
			{
				return null;
			}
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetValidUntil().ToLocalTime().ToString();
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x00106C95 File Offset: 0x00104E95
		public virtual string GetFormat()
		{
			return "X509";
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x00106C9C File Offset: 0x00104E9C
		public override int GetHashCode()
		{
			if (!X509Helper.IsValid(this.impl))
			{
				return 0;
			}
			return this.impl.GetHashCode();
		}

		// Token: 0x060048DE RID: 18654 RVA: 0x00106CB8 File Offset: 0x00104EB8
		[Obsolete("Use the Issuer property.")]
		public virtual string GetIssuerName()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetIssuerName(true);
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x00106CD1 File Offset: 0x00104ED1
		public virtual string GetKeyAlgorithm()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetKeyAlgorithm();
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x00106CE9 File Offset: 0x00104EE9
		public virtual byte[] GetKeyAlgorithmParameters()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			byte[] keyAlgorithmParameters = this.impl.GetKeyAlgorithmParameters();
			if (keyAlgorithmParameters == null)
			{
				throw new CryptographicException(Locale.GetText("Parameters not part of the certificate"));
			}
			return keyAlgorithmParameters;
		}

		// Token: 0x060048E1 RID: 18657 RVA: 0x00106D14 File Offset: 0x00104F14
		public virtual string GetKeyAlgorithmParametersString()
		{
			return X509Helper.ToHexString(this.GetKeyAlgorithmParameters());
		}

		// Token: 0x060048E2 RID: 18658 RVA: 0x00106D21 File Offset: 0x00104F21
		[Obsolete("Use the Subject property.")]
		public virtual string GetName()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetSubjectName(true);
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x00106D3A File Offset: 0x00104F3A
		public virtual byte[] GetPublicKey()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetPublicKey();
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x00106D52 File Offset: 0x00104F52
		public virtual string GetPublicKeyString()
		{
			return X509Helper.ToHexString(this.GetPublicKey());
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x00106D5F File Offset: 0x00104F5F
		public virtual byte[] GetRawCertData()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetRawCertData();
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x00106D77 File Offset: 0x00104F77
		public virtual string GetRawCertDataString()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return X509Helper.ToHexString(this.impl.GetRawCertData());
		}

		// Token: 0x060048E7 RID: 18663 RVA: 0x00106D94 File Offset: 0x00104F94
		public virtual byte[] GetSerialNumber()
		{
			X509Helper.ThrowIfContextInvalid(this.impl);
			return this.impl.GetSerialNumber();
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x00106DAC File Offset: 0x00104FAC
		public virtual string GetSerialNumberString()
		{
			byte[] serialNumber = this.GetSerialNumber();
			Array.Reverse<byte>(serialNumber);
			return X509Helper.ToHexString(serialNumber);
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x00106DBF File Offset: 0x00104FBF
		public override string ToString()
		{
			return base.ToString();
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x00106DC7 File Offset: 0x00104FC7
		public virtual string ToString(bool fVerbose)
		{
			if (!fVerbose || !X509Helper.IsValid(this.impl))
			{
				return base.ToString();
			}
			return this.impl.ToString(true);
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x0002126B File Offset: 0x0001F46B
		protected static string FormatDate(DateTime date)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x00002111 File Offset: 0x00000311
		public X509Certificate()
		{
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x00106DEC File Offset: 0x00104FEC
		public X509Certificate(byte[] rawData, string password)
		{
			this.Import(rawData, password, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x00106DFD File Offset: 0x00104FFD
		[MonoTODO("SecureString support is incomplete")]
		public X509Certificate(byte[] rawData, SecureString password)
		{
			this.Import(rawData, password, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x00106E0E File Offset: 0x0010500E
		public X509Certificate(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
			this.Import(rawData, password, keyStorageFlags);
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x00106E1F File Offset: 0x0010501F
		[MonoTODO("SecureString support is incomplete")]
		public X509Certificate(byte[] rawData, SecureString password, X509KeyStorageFlags keyStorageFlags)
		{
			this.Import(rawData, password, keyStorageFlags);
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x00106E30 File Offset: 0x00105030
		public X509Certificate(string fileName)
		{
			this.Import(fileName, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x00106E41 File Offset: 0x00105041
		public X509Certificate(string fileName, string password)
		{
			this.Import(fileName, password, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x00106E52 File Offset: 0x00105052
		[MonoTODO("SecureString support is incomplete")]
		public X509Certificate(string fileName, SecureString password)
		{
			this.Import(fileName, password, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x00106E63 File Offset: 0x00105063
		public X509Certificate(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
		{
			this.Import(fileName, password, keyStorageFlags);
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x00106E74 File Offset: 0x00105074
		[MonoTODO("SecureString support is incomplete")]
		public X509Certificate(string fileName, SecureString password, X509KeyStorageFlags keyStorageFlags)
		{
			this.Import(fileName, password, keyStorageFlags);
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x00106E88 File Offset: 0x00105088
		public X509Certificate(SerializationInfo info, StreamingContext context)
		{
			byte[] array = (byte[])info.GetValue("RawData", typeof(byte[]));
			this.Import(array, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x060048F7 RID: 18679 RVA: 0x00106EBF File Offset: 0x001050BF
		public string Issuer
		{
			get
			{
				X509Helper.ThrowIfContextInvalid(this.impl);
				if (this.issuer_name == null)
				{
					this.issuer_name = this.impl.GetIssuerName(false);
				}
				return this.issuer_name;
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060048F8 RID: 18680 RVA: 0x00106EEC File Offset: 0x001050EC
		public string Subject
		{
			get
			{
				X509Helper.ThrowIfContextInvalid(this.impl);
				if (this.subject_name == null)
				{
					this.subject_name = this.impl.GetSubjectName(false);
				}
				return this.subject_name;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060048F9 RID: 18681 RVA: 0x00106F19 File Offset: 0x00105119
		[ComVisible(false)]
		public IntPtr Handle
		{
			get
			{
				if (X509Helper.IsValid(this.impl))
				{
					return this.impl.Handle;
				}
				return IntPtr.Zero;
			}
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x00106F3C File Offset: 0x0010513C
		[ComVisible(false)]
		public override bool Equals(object obj)
		{
			X509Certificate x509Certificate = obj as X509Certificate;
			return x509Certificate != null && this.Equals(x509Certificate);
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x00106F5C File Offset: 0x0010515C
		[ComVisible(false)]
		[MonoTODO("X509ContentType.Pfx/Pkcs12 and SerializedCert are not supported")]
		public virtual byte[] Export(X509ContentType contentType)
		{
			return this.Export(contentType, null);
		}

		// Token: 0x060048FC RID: 18684 RVA: 0x00106F68 File Offset: 0x00105168
		[MonoTODO("X509ContentType.Pfx/Pkcs12 and SerializedCert are not supported")]
		[ComVisible(false)]
		public virtual byte[] Export(X509ContentType contentType, string password)
		{
			byte[] array = ((password == null) ? null : Encoding.UTF8.GetBytes(password));
			return this.Export(contentType, array);
		}

		// Token: 0x060048FD RID: 18685 RVA: 0x00106F90 File Offset: 0x00105190
		[MonoTODO("X509ContentType.Pfx/Pkcs12 and SerializedCert are not supported. SecureString support is incomplete.")]
		public virtual byte[] Export(X509ContentType contentType, SecureString password)
		{
			byte[] array = ((password == null) ? null : password.GetBuffer());
			return this.Export(contentType, array);
		}

		// Token: 0x060048FE RID: 18686 RVA: 0x00106FB4 File Offset: 0x001051B4
		internal byte[] Export(X509ContentType contentType, byte[] password)
		{
			byte[] array;
			try
			{
				X509Helper.ThrowIfContextInvalid(this.impl);
				array = this.impl.Export(contentType, password);
			}
			finally
			{
				if (password != null)
				{
					Array.Clear(password, 0, password.Length);
				}
			}
			return array;
		}

		// Token: 0x060048FF RID: 18687 RVA: 0x00106FFC File Offset: 0x001051FC
		[ComVisible(false)]
		public virtual void Import(byte[] rawData)
		{
			this.Import(rawData, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x00107007 File Offset: 0x00105207
		[MonoTODO("missing KeyStorageFlags support")]
		[ComVisible(false)]
		public virtual void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
			this.Reset();
			this.impl = X509Helper.Import(rawData, password, keyStorageFlags);
		}

		// Token: 0x06004901 RID: 18689 RVA: 0x0010701D File Offset: 0x0010521D
		[MonoTODO("SecureString support is incomplete")]
		public virtual void Import(byte[] rawData, SecureString password, X509KeyStorageFlags keyStorageFlags)
		{
			this.Import(rawData, null, keyStorageFlags);
		}

		// Token: 0x06004902 RID: 18690 RVA: 0x00107028 File Offset: 0x00105228
		[ComVisible(false)]
		public virtual void Import(string fileName)
		{
			byte[] array = File.ReadAllBytes(fileName);
			this.Import(array, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x06004903 RID: 18691 RVA: 0x00107048 File Offset: 0x00105248
		[ComVisible(false)]
		[MonoTODO("missing KeyStorageFlags support")]
		public virtual void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
		{
			byte[] array = File.ReadAllBytes(fileName);
			this.Import(array, password, keyStorageFlags);
		}

		// Token: 0x06004904 RID: 18692 RVA: 0x00107068 File Offset: 0x00105268
		[MonoTODO("SecureString support is incomplete, missing KeyStorageFlags support")]
		public virtual void Import(string fileName, SecureString password, X509KeyStorageFlags keyStorageFlags)
		{
			byte[] array = File.ReadAllBytes(fileName);
			this.Import(array, null, keyStorageFlags);
		}

		// Token: 0x06004905 RID: 18693 RVA: 0x00002194 File Offset: 0x00000394
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x06004906 RID: 18694 RVA: 0x00107085 File Offset: 0x00105285
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (!X509Helper.IsValid(this.impl))
			{
				throw new NullReferenceException();
			}
			info.AddValue("RawData", this.impl.GetRawCertData());
		}

		// Token: 0x06004907 RID: 18695 RVA: 0x001070B0 File Offset: 0x001052B0
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x001070B9 File Offset: 0x001052B9
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Reset();
			}
		}

		// Token: 0x06004909 RID: 18697 RVA: 0x001070C4 File Offset: 0x001052C4
		[ComVisible(false)]
		public virtual void Reset()
		{
			if (this.impl != null)
			{
				this.impl.Dispose();
				this.impl = null;
			}
			this.issuer_name = null;
			this.subject_name = null;
			this.hideDates = false;
		}

		// Token: 0x04002665 RID: 9829
		private X509CertificateImpl impl;

		// Token: 0x04002666 RID: 9830
		private bool hideDates;

		// Token: 0x04002667 RID: 9831
		private string issuer_name;

		// Token: 0x04002668 RID: 9832
		private string subject_name;
	}
}
