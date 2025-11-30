namespace BGame.Services.Common.Tools.UpdateExtentions;

public static class UpdateExtensions
{
        /// <summary>
        /// Sets the field only if the new value is different.
        /// Handles value types, strings, and nullable types.
        /// Returns true if field was updated.
        /// </summary>
        public static bool SetIfChanged<T>(T currentValue, T newValue, Action<T> setAction)
        {
            if (EqualityComparer<T>.Default.Equals(currentValue, newValue))
                return false;

            setAction(newValue);
            return true;
        }

        /// <summary>
        /// Syncs a simple list: adds missing items, removes extra items.
        /// Optimized with HashSet for performance.
        /// </summary>
        public static void SyncList<T>(this ICollection<T> current, IEnumerable<T> updated)
        {
            var updatedSet = new HashSet<T>(updated);
            var toRemove = current.Where(x => !updatedSet.Contains(x)).ToList();

            foreach (var item in toRemove)
                current.Remove(item);

            var currentSet = new HashSet<T>(current);
            foreach (var item in updatedSet)
            {
                if (!currentSet.Contains(item))
                    current.Add(item);
            }
        }

        /// <summary>
        /// Syncs an entity collection by key.
        /// Removes items not in updatedKeys, keeps existing items, adds new ones.
        /// Optimized for large lists.
        /// </summary>
        public static bool SyncByKey<T, TKey>(
            this ICollection<T> current,
            IEnumerable<TKey> updatedKeys,
            Func<T, TKey> keySelector,
            Func<TKey, T> createItem)
        {
            bool hasChanged = false;
            var updatedSet = new HashSet<TKey>(updatedKeys);
            var toRemove = current
                .Where(x => !updatedSet.Contains(keySelector(x))).ToList();

            foreach (var item in toRemove)
            {
                current.Remove(item);
            }

            hasChanged = toRemove.Any() || current.Count == updatedSet.Count;

            var currentSet = new HashSet<TKey>(current.Select(keySelector));
            foreach (var key in updatedSet)
            {
                if (!currentSet.Contains(key))
                {
                    current.Add(createItem(key));
                }
            }

            return hasChanged;
        }
}