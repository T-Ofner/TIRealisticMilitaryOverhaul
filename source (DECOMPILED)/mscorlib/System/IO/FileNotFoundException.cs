using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace System.IO
{
	// Token: 0x02000394 RID: 916
	[ComVisible(true)]
	[Serializable]
	public class FileNotFoundException : IOException
	{
		// Token: 0x06002AB8 RID: 10936 RVA: 0x00098A66 File Offset: 0x00096C66
		public FileNotFoundException()
			: base(Environment.GetResourceString("Unable to find the specified file."))
		{
			base.SetErrorCode(-2147024894);
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x00098A83 File Offset: 0x00096C83
		public FileNotFoundException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024894);
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x00098A97 File Offset: 0x00096C97
		public FileNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024894);
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x00098AAC File Offset: 0x00096CAC
		public FileNotFoundException(string message, string fileName)
			: base(message)
		{
			base.SetErrorCode(-2147024894);
			this._fileName = fileName;
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x00098AC7 File Offset: 0x00096CC7
		public FileNotFoundException(string message, string fileName, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024894);
			this._fileName = fileName;
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002ABD RID: 10941 RVA: 0x00098AE3 File Offset: 0x00096CE3
		public override string Message
		{
			get
			{
				this.SetMessageField();
				return this._message;
			}
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x00098AF4 File Offset: 0x00096CF4
		private void SetMessageField()
		{
			if (this._message == null)
			{
				if (this._fileName == null && base.HResult == -2146233088)
				{
					this._message = Environment.GetResourceString("Unable to find the specified file.");
					return;
				}
				if (this._fileName != null)
				{
					this._message = FileLoadException.FormatFileLoadExceptionMessage(this._fileName, base.HResult);
				}
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x00098B4E File Offset: 0x00096D4E
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x00098B58 File Offset: 0x00096D58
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

		// Token: 0x06002AC1 RID: 10945 RVA: 0x00098C44 File Offset: 0x00096E44
		protected FileNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._fileName = info.GetString("FileNotFound_FileName");
			try
			{
				this._fusionLog = info.GetString("FileNotFound_FusionLog");
			}
			catch
			{
				this._fusionLog = null;
			}
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x00098C98 File Offset: 0x00096E98
		private FileNotFoundException(string fileName, string fusionLog, int hResult)
			: base(null)
		{
			base.SetErrorCode(hResult);
			this._fileName = fileName;
			this._fusionLog = fusionLog;
			this.SetMessageField();
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x00098CBC File Offset: 0x00096EBC
		public string FusionLog
		{
			[SecuritySafeCritical]
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.ControlEvidence | SecurityPermissionFlag.ControlPolicy)]
			get
			{
				return this._fusionLog;
			}
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x00098CC4 File Offset: 0x00096EC4
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("FileNotFound_FileName", this._fileName, typeof(string));
			try
			{
				info.AddValue("FileNotFound_FusionLog", this.FusionLog, typeof(string));
			}
			catch (SecurityException)
			{
			}
		}

		// Token: 0x04001687 RID: 5767
		private string _fileName;

		// Token: 0x04001688 RID: 5768
		private string _fusionLog;
	}
}
