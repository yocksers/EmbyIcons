using EmbyIcons.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmbyIcons.Helpers
{
    internal static class VersionHelper
    {
        private const int MaxVersions = 50;

        internal static string GroupKey(BaseItem item) =>
            string.IsNullOrEmpty(item.PresentationUniqueKey) ? "i:" + item.Id.ToString("N") : "k:" + item.PresentationUniqueKey;

        internal static List<List<BaseItem>> GroupVersions(IEnumerable<BaseItem> items) =>
            items.GroupBy(GroupKey, StringComparer.Ordinal).Select(g => g.ToList()).ToList();

        internal static List<BaseItem> GetVersions(ILibraryManager libraryManager, BaseItem item, ILogger? logger)
        {
            var versions = new List<BaseItem> { item };
            var key = item.PresentationUniqueKey;
            if (string.IsNullOrEmpty(key) || !(item is Movie || item is Episode)) return versions;

            try
            {
                var others = libraryManager.GetItemList(new InternalItemsQuery
                {
                    IncludeItemTypes = new[] { item is Movie ? "Movie" : Constants.Episode },
                    PresentationUniqueKey = key,
                    IsVirtualItem = false,
                    Recursive = true,
                    Limit = MaxVersions
                });
                foreach (var other in others)
                {
                    if (other.GetType() == item.GetType() && other.Id != item.Id && other.PresentationUniqueKey == key && versions.All(v => v.Id != other.Id))
                        versions.Add(other);
                }
            }
            catch (Exception ex)
            {
                if (PluginHelper.IsDebugLoggingEnabled)
                    logger?.Debug($"[EmbyIcons] Failed to query versions of '{item.Name}': {ex.Message}");
            }

            return versions;
        }

        internal static IReadOnlyList<MediaStream> CombinedStreams(IReadOnlyList<BaseItem> versions)
        {
            if (versions.Count == 1)
            {
                return versions[0].GetMediaStreams() ?? new List<MediaStream>();
            }

            var combined = new List<MediaStream>();
            foreach (var version in versions)
            {
                combined.AddRange(version.GetMediaStreams() ?? new List<MediaStream>());
            }
            return combined;
        }
    }
}
