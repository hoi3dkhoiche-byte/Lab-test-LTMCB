namespace Clinic.Client.Network;

public static class UiThreadHelper
{
    public static void SafeInvoke(this Control control, Action action)
    {
        if (control.IsDisposed || !control.IsHandleCreated)
            return;

        if (control.InvokeRequired)
        {
            try
            {
                control.BeginInvoke(action);
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }
        else
        {
            action();
        }
    }

    public static Image? LoadImageSafe(string filePath)
    {
        using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var temp = Image.FromStream(fs);
        return new Bitmap(temp);
    }

    public static Image? LoadImageSafe(byte[] bytes)
    {
        using var ms = new MemoryStream(bytes);
        using var temp = Image.FromStream(ms);
        return new Bitmap(temp);
    }
}
