namespace EyeScenceApp.Application.IServices
{
    public interface ICacheService
    {
        /// <summary>
        /// Retrieves an item from the cache.
        /// If the item does not exist, executes the factory,
        /// stores the result, and returns it.
        /// </summary>
        Task<T> GetOrCreateAsync<T>(
            string key,
            Func<CancellationToken, ValueTask<T>> factory,
            TimeSpan? expiration = null,
            IEnumerable<string>? tags = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes an item from the cache using its key.
        /// </summary>
        ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes all cache entries associated with a tag.
        /// </summary>
        ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);
    }
}