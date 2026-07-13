using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace System.IO
{
	// Token: 0x02000393 RID: 915
	[ComVisible(true)]
	[Serializable]
	public class FileLoadException : IOException
	{
		// Token: 0x06002AAA RID: 10922 RVA: 0x000987D1 File Offset: 0x000969D1
		public FileLoadException()
			: base(Environment.GetResourceString("Could not load the specified file."))
		{
			base.SetErrorCode(-2146232799);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000987EE File Offset: 0x000969EE
		public FileLoadException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232799);
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x00098802 File Offset: 0x00096A02
		public FileLoadException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146232799);
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x00098817 File Offset: 0x00096A17
		public FileLoadException(string message, string fileName)
			: base(message)
		{
			base.SetErrorCode(-2146232799);
			this._fileName = fileName;
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x00098832 File Offset: 0x00096A32
		public FileLoadException(string message, string fileName, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146232799);
			this._fileName = fileName;
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002AAF RID: 10927 RVA: 0x0009884E File Offset: 0x00096A4E
		public override string Message
		{
			get
			{
				this.SetMessageField();
				return this._message;
			}
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x0009885C File Offset: 0x00096A5C
		private void SetMessageField()
		{
			if (this._message == null)
			{
				this._message = FileLoadException.FormatFileLoadExceptionMessage(this._fileName, base.HResult);
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x0009887D File Offset: 0x00096A7D
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x00098888 File Offset: 0x00096A88
		public override string ToString()
		{
			string text = base.GetType().FullName + ": " + this.Message;
			if (this._fileName != null && this._fileName.Length != 0)
			{
				text = text + Environment.NewLine + Environment.GetResourceString("File name: '{0}'", new object[] { this._fileName });
			}
			if (base.InnerException != null)
			{
				text = text + " ---> " + base.InnerException.ToString();
			}
			if (this.StackTrace != null)
			{
				text = text + Environment.NewLine + this.StackTrace;
			}
			try
			{
				if (this.FusionLog != null)
				{
					if (text == null)
					{
						text = " ";
					}
					text += Environment.NewLine;
					text += Environment.NewLine;
					text += this.FusionLog;
				}
			}
			catch (SecurityException)
			{
			}
			return text;
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x00098974 File Offset: 0x00096B74
		protected FileLoadException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._fileName = info.GetString("FileLoad_FileName");
			try
			{
				this._fusionLog = info.GetString("FileLoad_FusionLog");
			}
			catch
			{
				this._fusionLog = null;
			}
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000989C8 File Offset: 0x00096BC8
		private FileLoadException(string fileName, string fusionLog, int hResult)
			: base(null)
		{
			base.SetErrorCode(hResult);
			this._fileName = fileName;
			this._fusionLog = fusionLog;
			this.SetMessageField();
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x000989EC File Offset: 0x00096BEC
		public string FusionLog
		{
			[SecuritySafeCritical]
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.ControlEvidence | SecurityPermissionFlag.ControlPolicy)]
			get
			{
				return this._fusionLog;
			}
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000989F4 File Offset: 0x00096BF4
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("FileLoad_FileName", this._fileName, typeof(string));
			try
			{
				info.AddValue("FileLoad_FusionLog", this.FusionLog, typeof(string));
			}
			catch (SecurityException)
			{
			}
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x00098A54 File Offset: 0x00096C54
		[SecuritySafeCritical]
		internal static string FormatFileLoadExceptionMessage(string fileName, int hResult)
		{
			return string.Format(CultureInfo.InvariantCulture, "Could not load file or assembly '{0}' or one of its dependencies", fileName);
		}

		// Token: 0x04001685 RID: 5765
		private string _fileName;

		// Token: 0x04001686 RID: 5766
		private string _fusionLog;
	}
}
