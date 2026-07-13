using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Globalization
{
	// Token: 0x02000400 RID: 1024
	[ComVisible(true)]
	[Serializable]
	public class CultureNotFoundException : ArgumentException, ISerializable
	{
		// Token: 0x0600308D RID: 12429 RVA: 0x000ADA86 File Offset: 0x000ABC86
		public CultureNotFoundException()
			: base(CultureNotFoundException.DefaultMessage)
		{
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x000ADA93 File Offset: 0x000ABC93
		public CultureNotFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x000ADA9C File Offset: 0x000ABC9C
		public CultureNotFoundException(string paramName, string message)
			: base(message, paramName)
		{
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x000ADAA6 File Offset: 0x000ABCA6
		public CultureNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x000ADAB0 File Offset: 0x000ABCB0
		public CultureNotFoundException(string paramName, int invalidCultureId, string message)
			: base(message, paramName)
		{
			this.m_invalidCultureId = new int?(invalidCultureId);
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x000ADAC6 File Offset: 0x000ABCC6
		public CultureNotFoundException(string message, int invalidCultureId, Exception innerException)
			: base(message, innerException)
		{
			this.m_invalidCultureId = new int?(invalidCultureId);
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x000ADADC File Offset: 0x000ABCDC
		public CultureNotFoundException(string paramName, string invalidCultureName, string message)
			: base(message, paramName)
		{
			this.m_invalidCultureName = invalidCultureName;
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x000ADAED File Offset: 0x000ABCED
		public CultureNotFoundException(string message, string invalidCultureName, Exception innerException)
			: base(message, innerException)
		{
			this.m_invalidCultureName = invalidCultureName;
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x000ADB00 File Offset: 0x000ABD00
		protected CultureNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.m_invalidCultureId = (int?)info.GetValue("InvalidCultureId", typeof(int?));
			this.m_invalidCultureName = (string)info.GetValue("InvalidCultureName", typeof(string));
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x000ADB58 File Offset: 0x000ABD58
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			int? num = null;
			num = this.m_invalidCultureId;
			info.AddValue("InvalidCultureId", num, typeof(int?));
			info.AddValue("InvalidCultureName", this.m_invalidCultureName, typeof(string));
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x000ADBC0 File Offset: 0x000ABDC0
		public virtual int? InvalidCultureId
		{
			get
			{
				return this.m_invalidCultureId;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x000ADBC8 File Offset: 0x000ABDC8
		public virtual string InvalidCultureName
		{
			get
			{
				return this.m_invalidCultureName;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x000ADBD0 File Offset: 0x000ABDD0
		private static string DefaultMessage
		{
			get
			{
				return Environment.GetResourceString("Culture is not supported.");
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x000ADBDC File Offset: 0x000ABDDC
		private string FormatedInvalidCultureId
		{
			get
			{
				if (this.InvalidCultureId != null)
				{
					return string.Format(CultureInfo.InvariantCulture, "{0} (0x{0:x4})", this.InvalidCultureId.Value);
				}
				return this.InvalidCultureName;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x000ADC24 File Offset: 0x000ABE24
		public override string Message
		{
			get
			{
				string message = base.Message;
				if (this.m_invalidCultureId == null && this.m_invalidCultureName == null)
				{
					return message;
				}
				string resourceString = Environment.GetResourceString("{0} is an invalid culture identifier.", new object[] { this.FormatedInvalidCultureId });
				if (message == null)
				{
					return resourceString;
				}
				return message + Environment.NewLine + resourceString;
			}
		}

		// Token: 0x0400193E RID: 6462
		private string m_invalidCultureName;

		// Token: 0x0400193F RID: 6463
		private int? m_invalidCultureId;
	}
}
