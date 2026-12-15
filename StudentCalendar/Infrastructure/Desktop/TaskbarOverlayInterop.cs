using System.Runtime.InteropServices;

namespace StudentCalendar.Infrastructure.Desktop;

public static class TaskbarOverlayInterop
{
    [DllImport("shell32.dll", SetLastError = true)]
    private static extern void SetCurrentProcessExplicitAppUserModelID([MarshalAs(UnmanagedType.LPWStr)] string appId);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr hIcon);

    public static void SetProcessAppId(string appId)
    {
        SetCurrentProcessExplicitAppUserModelID(appId);
    }

    public static void BringWindowToFront(IntPtr windowHandle)
    {
        if (windowHandle != IntPtr.Zero)
        {
            SetForegroundWindow(windowHandle);
        }
    }

    public static void DestroyNativeIcon(IntPtr iconHandle)
    {
        if (iconHandle != IntPtr.Zero)
        {
            DestroyIcon(iconHandle);
        }
    }

    public static void SetBadgeIcon(IntPtr windowHandle, IntPtr iconHandle, string description)
    {
        if (windowHandle == IntPtr.Zero)
        {
            return;
        }

        ITaskbarList3 taskbarList = (ITaskbarList3)new TaskbarListClass();
        taskbarList.HrInit();
        taskbarList.SetOverlayIcon(windowHandle, iconHandle, description);
    }

    public static void ClearBadgeIcon(IntPtr windowHandle)
    {
        if (windowHandle == IntPtr.Zero)
        {
            return;
        }

        ITaskbarList3 taskbarList = (ITaskbarList3)new TaskbarListClass();
        taskbarList.HrInit();
        taskbarList.SetOverlayIcon(windowHandle, IntPtr.Zero, string.Empty);
    }

    [ComImport]
    [Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ITaskbarList3
    {
        void HrInit();
        void AddTab(IntPtr hwnd);
        void DeleteTab(IntPtr hwnd);
        void ActivateTab(IntPtr hwnd);
        void SetActiveAlt(IntPtr hwnd);
        void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fFullscreen);
        void SetProgressValue(IntPtr hwnd, ulong ullCompleted, ulong ullTotal);
        void SetProgressState(IntPtr hwnd, int tbpFlags);
        void RegisterTab(IntPtr hwndTab, IntPtr hwndMDI);
        void UnregisterTab(IntPtr hwndTab);
        void SetTabOrder(IntPtr hwndTab, IntPtr hwndInsertBefore);
        void SetTabActive(IntPtr hwndTab, IntPtr hwndMDI, uint dwReserved);
        void ThumbBarAddButtons(IntPtr hwnd, uint cButtons, IntPtr pButtons);
        void ThumbBarUpdateButtons(IntPtr hwnd, uint cButtons, IntPtr pButtons);
        void ThumbBarSetImageList(IntPtr hwnd, IntPtr himl);
        void SetOverlayIcon(IntPtr hwnd, IntPtr hIcon, [MarshalAs(UnmanagedType.LPWStr)] string pszDescription);
    }

    [ComImport]
    [Guid("56FDF344-FD6D-11d0-958A-006097C9A090")]
    [ClassInterface(ClassInterfaceType.None)]
    private class TaskbarListClass
    {
    }
}