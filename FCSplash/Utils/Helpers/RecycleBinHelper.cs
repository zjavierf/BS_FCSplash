using System;
using System.Runtime.InteropServices;

namespace FCSplash.Utils.Helpers;

public static class RecycleBinHelper
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct ShFileOpStruct
    {
        public IntPtr hwnd;
        public uint wFunc;
        [MarshalAs(UnmanagedType.LPTStr)]
        public string pFrom;
        [MarshalAs(UnmanagedType.LPTStr)]
        public string pTo;
        public ushort fFlags;
        [MarshalAs(UnmanagedType.Bool)]
        public bool fAnyOperationsAborted;
        public IntPtr hNameMappings;
        [MarshalAs(UnmanagedType.LPTStr)]
        public string lpszProgressTitle;
    }

    private const uint FoDelete = 0x0003;
    private const ushort FofAllowUndo = 0x0040;
    private const ushort FofNoConfirmation = 0x0010;
    private const ushort FofNoErrorUi = 0x0400;
    private const ushort FofSilent = 0x0004;

    public static bool MoveToRecycleBin(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;

        try
        {
            var fileOp = new ShFileOpStruct
            {
                wFunc = FoDelete,
                pFrom = path + "\0\0",
                pTo = string.Empty,
                lpszProgressTitle = string.Empty,
                fFlags = FofAllowUndo | FofNoConfirmation | FofNoErrorUi | FofSilent
            };
            return SHFileOperation(ref fileOp) == 0 && !fileOp.fAnyOperationsAborted;
        }
        catch
        {
            return false;
        }
    }

    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    private static extern int SHFileOperation(ref ShFileOpStruct fileOp);
}