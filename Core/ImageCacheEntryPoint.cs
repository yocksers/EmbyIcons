using MediaBrowser.Controller.Plugins;

namespace EmbyIcons
{
    public sealed class ImageCacheEntryPoint : IServerEntryPoint
    {
        public void Run() => Plugin.Instance?.InitializeImageCache();
        public void Dispose() => Plugin.Instance?.ImageState?.Flush();
    }
}
