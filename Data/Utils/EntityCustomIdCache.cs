using System.Collections.Generic;
using System.Globalization;

namespace ModulesFramework.Data.Utils
{
    /// <summary>
    ///     Static cache for default entity custom id
    /// </summary>
    public static class EntityCustomIdCache
    {
        private static readonly Dictionary<int, string> _cache = new Dictionary<int, string>();

        public static string GetDefaultCustomId(int eid)
        {
            if (_cache.TryGetValue(eid, out var customId))
                return customId;

            customId = eid.ToString(CultureInfo.InvariantCulture);
            _cache[eid] = customId;
            return customId;
        }
    }
}
