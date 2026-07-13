using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x020005AB RID: 1451
	[ComVisible(true)]
	[FileIOPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
	[Serializable]
	public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
	{
		// Token: 0x06003561 RID: 13665 RVA: 0x000B1D0C File Offset: 0x000B0D0C
		protected FileSystemInfo()
		{
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x000B1D1C File Offset: 0x000B0D1C
		protected FileSystemInfo(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.FullPath = Path.GetFullPathInternal(info.GetString("FullPath"));
			this.OriginalPath = info.GetString("OriginalPath");
			this._dataInitialised = -1;
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06003563 RID: 13667 RVA: 0x000B1D74 File Offset: 0x000B0D74
		public virtual string FullName
		{
			get
			{
				string text;
				if (this is DirectoryInfo)
				{
					text = Directory.GetDemandDir(this.FullPath, true);
				}
				else
				{
					text = this.FullPath;
				}
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, text).Demand();
				return this.FullPath;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06003564 RID: 13668 RVA: 0x000B1DB4 File Offset: 0x000B0DB4
		public string Extension
		{
			get
			{
				int length = this.FullPath.Length;
				int num = length;
				while (--num >= 0)
				{
					char c = this.FullPath[num];
					if (c == '.')
					{
						return this.FullPath.Substring(num, length - num);
					}
					if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar || c == Path.VolumeSeparatorChar)
					{
						break;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06003565 RID: 13669
		public abstract string Name { get; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06003566 RID: 13670
		public abstract bool Exists { get; }

		// Token: 0x06003567 RID: 13671
		public abstract void Delete();

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06003568 RID: 13672 RVA: 0x000B1E18 File Offset: 0x000B0E18
		// (set) Token: 0x06003569 RID: 13673 RVA: 0x000B1E33 File Offset: 0x000B0E33
		public DateTime CreationTime
		{
			get
			{
				return this.CreationTimeUtc.ToLocalTime();
			}
			set
			{
				this.CreationTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x0600356A RID: 13674 RVA: 0x000B1E44 File Offset: 0x000B0E44
		// (set) Token: 0x0600356B RID: 13675 RVA: 0x000B1EA8 File Offset: 0x000B0EA8
		[ComVisible(false)]
		public DateTime CreationTimeUtc
		{
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.OriginalPath);
				}
				long num = (long)(((ulong)this._data.ftCreationTimeHigh << 32) | (ulong)this._data.ftCreationTimeLow);
				return DateTime.FromFileTimeUtc(num);
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetCreationTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetCreationTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x0600356C RID: 13676 RVA: 0x000B1ED4 File Offset: 0x000B0ED4
		// (set) Token: 0x0600356D RID: 13677 RVA: 0x000B1EEF File Offset: 0x000B0EEF
		public DateTime LastAccessTime
		{
			get
			{
				return this.LastAccessTimeUtc.ToLocalTime();
			}
			set
			{
				this.LastAccessTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x000B1F00 File Offset: 0x000B0F00
		// (set) Token: 0x0600356F RID: 13679 RVA: 0x000B1F64 File Offset: 0x000B0F64
		[ComVisible(false)]
		public DateTime LastAccessTimeUtc
		{
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.OriginalPath);
				}
				long num = (long)(((ulong)this._data.ftLastAccessTimeHigh << 32) | (ulong)this._data.ftLastAccessTimeLow);
				return DateTime.FromFileTimeUtc(num);
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetLastAccessTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetLastAccessTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x000B1F90 File Offset: 0x000B0F90
		// (set) Token: 0x06003571 RID: 13681 RVA: 0x000B1FAB File Offset: 0x000B0FAB
		public DateTime LastWriteTime
		{
			get
			{
				return this.LastWriteTimeUtc.ToLocalTime();
			}
			set
			{
				this.LastWriteTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06003572 RID: 13682 RVA: 0x000B1FBC File Offset: 0x000B0FBC
		// (set) Token: 0x06003573 RID: 13683 RVA: 0x000B2020 File Offset: 0x000B1020
		[ComVisible(false)]
		public DateTime LastWriteTimeUtc
		{
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.OriginalPath);
				}
				long num = (long)(((ulong)this._data.ftLastWriteTimeHigh << 32) | (ulong)this._data.ftLastWriteTimeLow);
				return DateTime.FromFileTimeUtc(num);
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetLastWriteTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetLastWriteTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x000B204B File Offset: 0x000B104B
		public void Refresh()
		{
			this._dataInitialised = File.FillAttributeInfo(this.FullPath, ref this._data, false, false);
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06003575 RID: 13685 RVA: 0x000B2068 File Offset: 0x000B1068
		// (set) Token: 0x06003576 RID: 13686 RVA: 0x000B20B4 File Offset: 0x000B10B4
		public FileAttributes Attributes
		{
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.OriginalPath);
				}
				return (FileAttributes)this._data.fileAttributes;
			}
			set
			{
				new FileIOPermission(FileIOPermissionAccess.Write, this.FullPath).Demand();
				if (!Win32Native.SetFileAttributes(this.FullPath, (int)value))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error == 87)
					{
						throw new ArgumentException(Environment.GetResourceString("Arg_InvalidFileAttrs"));
					}
					if (lastWin32Error == 5)
					{
						throw new ArgumentException(Environment.GetResourceString("UnauthorizedAccess_IODenied_NoPathName"));
					}
					__Error.WinIOError(lastWin32Error, this.OriginalPath);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x000B2124 File Offset: 0x000B1124
		[ComVisible(false)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.FullPath).Demand();
			info.AddValue("OriginalPath", this.OriginalPath, typeof(string));
			info.AddValue("FullPath", this.FullPath, typeof(string));
		}

		// Token: 0x04001C1A RID: 7194
		private const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x04001C1B RID: 7195
		internal const int ERROR_ACCESS_DENIED = 5;

		// Token: 0x04001C1C RID: 7196
		internal Win32Native.WIN32_FILE_ATTRIBUTE_DATA _data;

		// Token: 0x04001C1D RID: 7197
		internal int _dataInitialised = -1;

		// Token: 0x04001C1E RID: 7198
		protected string FullPath;

		// Token: 0x04001C1F RID: 7199
		protected string OriginalPath;
	}
}
