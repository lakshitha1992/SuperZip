using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace SuperZip;

// Explorer supplies the entire selection as CF_HDROP in one COM activation.
[ComVisible(true), Guid("00000001-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IShellFactory
{
    [PreserveSig] int CreateInstance(IntPtr outer, ref Guid iid, out IntPtr instance);
    void LockServer(int locked);
}

[ComVisible(true), Guid("00000122-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ISelectionTarget
{
    void DragEnter(IDataObject data, uint keys, long point, ref uint effect);
    void DragOver(uint keys, long point, ref uint effect);
    void DragLeave();
    void Drop(IDataObject data, uint keys, long point, ref uint effect);
}

[ComVisible(true), ClassInterface(ClassInterfaceType.None)]
public sealed class ExplorerSelection : IShellFactory, ISelectionTarget
{
    readonly TaskCompletionSource<List<string>> result = new(TaskCreationOptions.RunContinuationsAsynchronously);

    [DllImport("ole32.dll")]
    static extern int CoRegisterClassObject(ref Guid clsid, [MarshalAs(UnmanagedType.IUnknown)] object factory,
        uint context, uint flags, out uint cookie);
    [DllImport("ole32.dll")]
    static extern int CoRevokeClassObject(uint cookie);
    [DllImport("ole32.dll")]
    static extern void ReleaseStgMedium(ref STGMEDIUM medium);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern uint DragQueryFile(IntPtr drop, uint index, StringBuilder? path, uint length);

    public async Task<List<string>> Receive(int mode)
    {
        var id = new Guid($"761F60AD-FD45-4BDF-A123-08453C07000{mode}");
        Marshal.ThrowExceptionForHR(CoRegisterClassObject(ref id, this, 4, 0, out var cookie));
        try { return await result.Task.WaitAsync(TimeSpan.FromSeconds(30)); }
        finally { CoRevokeClassObject(cookie); }
    }

    public int CreateInstance(IntPtr outer, ref Guid iid, out IntPtr instance)
    {
        var unknown = Marshal.GetIUnknownForObject(this);
        try { return Marshal.QueryInterface(unknown, in iid, out instance); }
        finally { Marshal.Release(unknown); }
    }

    public void LockServer(int locked) {}
    public void DragEnter(IDataObject data, uint keys, long point, ref uint effect) => effect = 1;
    public void DragOver(uint keys, long point, ref uint effect) => effect = 1;
    public void DragLeave() {}
    public void Drop(IDataObject data, uint keys, long point, ref uint effect)
    {
        effect = 0;
        try
        {
            var format = new FORMATETC { cfFormat = 15, dwAspect = DVASPECT.DVASPECT_CONTENT,
                lindex = -1, tymed = TYMED.TYMED_HGLOBAL };
            data.GetData(ref format, out var medium);
            try
            {
                var paths = new List<string>();
                uint count = DragQueryFile(medium.unionmember, uint.MaxValue, null, 0);
                for (uint i = 0; i < count; i++)
                {
                    uint size = DragQueryFile(medium.unionmember, i, null, 0) + 1;
                    var path = new StringBuilder((int)size);
                    if (DragQueryFile(medium.unionmember, i, path, size) == 0)
                        throw new IOException("Cannot read selection.");
                    paths.Add(path.ToString());
                }
                if (paths.Count == 0) throw new IOException("No files selected.");
                result.TrySetResult(paths);
                effect = 1;
            }
            finally { ReleaseStgMedium(ref medium); }
        }
        catch (Exception ex) { result.TrySetException(ex); }
    }
}
