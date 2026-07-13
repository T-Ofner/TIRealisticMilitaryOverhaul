using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x020003CE RID: 974
	[ComVisible(true)]
	[Serializable]
	public sealed class DriveInfo : ISerializable
	{
		// Token: 0x06002DC9 RID: 11721 RVA: 0x000A3AEF File Offset: 0x000A1CEF
		private DriveInfo(string path, string fstype)
		{
			this.drive_format = fstype;
			this.path = path;
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000A3B08 File Offset: 0x000A1D08
		public DriveInfo(string driveName)
		{
			if (!Environment.IsUnix)
			{
				if (driveName == null || driveName.Length == 0)
				{
					throw new ArgumentException("The drive name is null or empty", "driveName");
				}
				if (driveName.Length >= 2 && driveName[1] != ':')
				{
					throw new ArgumentException("Invalid drive name", "driveName");
				}
				driveName = char.ToUpperInvariant(driveName[0]).ToString() + ":\\";
			}
			foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
			{
				if (driveInfo.path == driveName)
				{
					this.path = driveInfo.path;
					this.drive_format = driveInfo.drive_format;
					this.path = driveInfo.path;
					return;
				}
			}
			throw new ArgumentException("The drive name does not exist", "driveName");
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000A3BDC File Offset: 0x000A1DDC
		private static void GetDiskFreeSpace(string path, out ulong availableFreeSpace, out ulong totalSize, out ulong totalFreeSpace)
		{
			MonoIOError monoIOError;
			if (!DriveInfo.GetDiskFreeSpaceInternal(path, out availableFreeSpace, out totalSize, out totalFreeSpace, out monoIOError))
			{
				throw MonoIO.GetException(path, monoIOError);
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x000A3C00 File Offset: 0x000A1E00
		public long AvailableFreeSpace
		{
			get
			{
				ulong num;
				ulong num2;
				ulong num3;
				DriveInfo.GetDiskFreeSpace(this.path, out num, out num2, out num3);
				if (num <= 9223372036854775807UL)
				{
					return (long)num;
				}
				return long.MaxValue;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x000A3C38 File Offset: 0x000A1E38
		public long TotalFreeSpace
		{
			get
			{
				ulong num;
				ulong num2;
				ulong num3;
				DriveInfo.GetDiskFreeSpace(this.path, out num, out num2, out num3);
				if (num3 <= 9223372036854775807UL)
				{
					return (long)num3;
				}
				return long.MaxValue;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x000A3C70 File Offset: 0x000A1E70
		public long TotalSize
		{
			get
			{
				ulong num;
				ulong num2;
				ulong num3;
				DriveInfo.GetDiskFreeSpace(this.path, out num, out num2, out num3);
				if (num2 <= 9223372036854775807UL)
				{
					return (long)num2;
				}
				return long.MaxValue;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000A3CA5 File Offset: 0x000A1EA5
		// (set) Token: 0x06002DD0 RID: 11728 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Currently get only works on Mono/Unix; set not implemented")]
		public string VolumeLabel
		{
			get
			{
				return this.path;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000A3CAD File Offset: 0x000A1EAD
		public string DriveFormat
		{
			get
			{
				return this.drive_format;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06002DD2 RID: 11730 RVA: 0x000A3CB5 File Offset: 0x000A1EB5
		public DriveType DriveType
		{
			get
			{
				return (DriveType)DriveInfo.GetDriveTypeInternal(this.path);
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x000A3CA5 File Offset: 0x000A1EA5
		public string Name
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06002DD4 RID: 11732 RVA: 0x000A3CC2 File Offset: 0x000A1EC2
		public DirectoryInfo RootDirectory
		{
			get
			{
				return new DirectoryInfo(this.path);
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x000A3CCF File Offset: 0x000A1ECF
		public bool IsReady
		{
			get
			{
				return Directory.Exists(this.Name);
			}
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000A3CDC File Offset: 0x000A1EDC
		[MonoTODO("In windows, alldrives are 'Fixed'")]
		public static DriveInfo[] GetDrives()
		{
			string[] logicalDrives = Environment.GetLogicalDrives();
			DriveInfo[] array = new DriveInfo[logicalDrives.Length];
			int num = 0;
			foreach (string text in logicalDrives)
			{
				array[num++] = new DriveInfo(text, DriveInfo.GetDriveFormat(text));
			}
			return array;
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x0002126B File Offset: 0x0001F46B
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000A3D23 File Offset: 0x000A1F23
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x06002DD9 RID: 11737
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool GetDiskFreeSpaceInternal(string pathName, out ulong freeBytesAvail, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes, out MonoIOError error);

		// Token: 0x06002DDA RID: 11738
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern uint GetDriveTypeInternal(string rootPathName);

		// Token: 0x06002DDB RID: 11739
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetDriveFormat(string rootPathName);

		// Token: 0x040017B9 RID: 6073
		private string drive_format;

		// Token: 0x040017BA RID: 6074
		private string path;
	}
}
