using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace Alarmia.Services;

internal static class ShellShortcut
{
	[ComImport]
	[Guid("00021401-0000-0000-C000-000000000046")]
	[ClassInterface(ClassInterfaceType.None)]
	private class CShellLink
	{
	}

	[ComImport]
	[Guid("000214F9-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IShellLinkW
	{
		void GetPath([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cch, nint pfd, int fFlags);

		void GetIDList(out nint ppidl);

		void SetIDList(nint pidl);

		void GetDescription([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName, int cch);

		void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);

		void GetWorkingDirectory([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir, int cch);

		void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);

		void GetArguments([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cch);

		void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);

		void GetHotkey(out short pwHotkey);

		void SetHotkey(short wHotkey);

		void GetShowCmd(out int piShowCmd);

		void SetShowCmd(int iShowCmd);

		void GetIconLocation([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath, int cch, out int piIcon);

		void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);

		void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);

		void Resolve(nint hwnd, int fFlags);

		void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PropertyKey
	{
		public Guid FormatId;

		public uint PropertyId;
	}

	private struct PropVariant
	{
		public ushort VarType;

		public ushort Reserved1;

		public ushort Reserved2;

		public ushort Reserved3;

		public nint Pointer;

		public int Extra;
	}

	[ComImport]
	[Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IPropertyStore
	{
		[PreserveSig]
		int GetCount(out uint cProps);

		[PreserveSig]
		int GetAt(uint iProp, out PropertyKey pkey);

		[PreserveSig]
		int GetValue(ref PropertyKey key, out PropVariant pv);

		[PreserveSig]
		int SetValue(ref PropertyKey key, ref PropVariant pv);

		[PreserveSig]
		int Commit();
	}

	private const ushort VT_LPWSTR = 31;

	[DllImport("ole32.dll")]
	private static extern int PropVariantClear(ref PropVariant pvar);

	public static void Create(string shortcutPath, string targetExe, string appUserModelId, string description)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(shortcutPath));
		IShellLinkW shellLinkW = (IShellLinkW)new CShellLink();
		shellLinkW.SetPath(targetExe);
		shellLinkW.SetWorkingDirectory(Path.GetDirectoryName(targetExe) ?? "");
		shellLinkW.SetDescription(description);
		shellLinkW.SetIconLocation(targetExe, 0);
		IPropertyStore propertyStore = (IPropertyStore)shellLinkW;
		PropertyKey key = new PropertyKey
		{
			FormatId = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"),
			PropertyId = 5u
		};
		PropVariant pv = new PropVariant
		{
			VarType = 31,
			Pointer = Marshal.StringToCoTaskMemUni(appUserModelId)
		};
		try
		{
			Marshal.ThrowExceptionForHR(propertyStore.SetValue(ref key, ref pv));
			Marshal.ThrowExceptionForHR(propertyStore.Commit());
		}
		finally
		{
			PropVariantClear(ref pv);
		}
		((IPersistFile)shellLinkW).Save(shortcutPath, fRemember: true);
	}
}
