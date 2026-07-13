using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000126 RID: 294
	[ComVisible(true)]
	[Serializable]
	public class ArgumentException : SystemException, ISerializable
	{
		// Token: 0x06000A45 RID: 2629 RVA: 0x00032894 File Offset: 0x00030A94
		public ArgumentException()
			: base(Environment.GetResourceString("Value does not fall within the expected range."))
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x000328B1 File Offset: 0x00030AB1
		public ArgumentException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x000328C5 File Offset: 0x00030AC5
		public ArgumentException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x000328DA File Offset: 0x00030ADA
		public ArgumentException(string message, string paramName, Exception innerException)
			: base(message, innerException)
		{
			this.m_paramName = paramName;
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x000328F6 File Offset: 0x00030AF6
		public ArgumentException(string message, string paramName)
			: base(message)
		{
			this.m_paramName = paramName;
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00032911 File Offset: 0x00030B11
		protected ArgumentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.m_paramName = info.GetString("ParamName");
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0003292C File Offset: 0x00030B2C
		public override string Message
		{
			get
			{
				string message = base.Message;
				if (!string.IsNullOrEmpty(this.m_paramName))
				{
					string resourceString = Environment.GetResourceString("Parameter name: {0}", new object[] { this.m_paramName });
					return message + Environment.NewLine + resourceString;
				}
				return message;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00032975 File Offset: 0x00030B75
		public virtual string ParamName
		{
			get
			{
				return this.m_paramName;
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0003297D File Offset: 0x00030B7D
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("ParamName", this.m_paramName, typeof(string));
		}

		// Token: 0x0400079C RID: 1948
		private string m_paramName;
	}
}
