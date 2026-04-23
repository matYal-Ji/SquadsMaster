using System.Collections.Concurrent;
using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public class ResponseStore
    {
        private static readonly ConcurrentDictionary<string, ResponseBucket> _store = new();

        // ── Write ─────────────────────────────────────────────────────────────

        public ResponseBucket Create(List<ParticipantField> fields, DateTime? expiresAt = null)
        {
            var bucket = new ResponseBucket
            {
                Fields = fields,
                ExpiresAt = expiresAt ?? DateTime.UtcNow.AddDays(7)
            };
            _store[bucket.Id] = bucket;
            return bucket;
        }

        public bool Add(string id, Dictionary<string, string> response)
        {
            if (!_store.TryGetValue(id, out var bucket)) return false;
            if (bucket.IsExpired) return false;  // reject submissions to expired lobbies
            lock (bucket.Lock)
                bucket.Responses.Add(response);
            return true;
        }

        // ── Read + Fetch ──────────────────────────────────────────────────────

        public ResponseBucket? GetById(string id) =>
            _store.TryGetValue(id, out var b) ? b : null;

        /// <summary>
        /// Returns responses and immediately clears them from the server.
        /// The bucket itself (fields, expiry) stays — only responses are removed.
        /// </summary>
        public (ResponseBucket Bucket, List<Dictionary<string, string>> Responses)? FetchAndClear(string id)
        {
            if (!_store.TryGetValue(id, out var bucket)) return null;

            List<Dictionary<string, string>> snapshot;
            lock (bucket.Lock)
            {
                snapshot = [.. bucket.Responses];   // copy
                bucket.Responses.Clear();            // delete from server
            }

            return (bucket, snapshot);
        }

        // ── Lifecycle ─────────────────────────────────────────────────────────

        /// <summary>
        /// Renews an expired or active lobby with a new expiry date.
        /// Does not create a new lobby — same GUID and alias are preserved.
        /// </summary>
        public bool Renew(string id, DateTime newExpiresAt)
        {
            if (!_store.TryGetValue(id, out var bucket)) return false;
            bucket.ExpiresAt = newExpiresAt;
            bucket.Status = LobbyStatus.Active;  // reactivate if it was expired
            return true;
        }

        /// <summary>
        /// Marks the bucket as deleted and removes it from the store.
        /// Caller is responsible for also removing the alias.
        /// </summary>
        public bool Delete(string id) => _store.TryRemove(id, out _);

        // ── Cleanup ───────────────────────────────────────────────────────────

        /// <summary>
        /// Called hourly by StaleResponseCleanupService.
        /// - Marks active buckets as Expired when past ExpiresAt
        /// - Evicts responses from expired buckets older than 7 days
        /// - Does NOT delete the bucket itself — keeps the shell for the expired view
        /// </summary>
        public void EvictStale()
        {
            var now = DateTime.UtcNow;
            foreach (var (_, bucket) in _store)
            {
                // Transition Active → Expired
                if (bucket.Status == LobbyStatus.Active && now >= bucket.ExpiresAt)
                {
                    bucket.Status = LobbyStatus.Expired;
                    // Clear responses immediately on expiry
                    lock (bucket.Lock)
                        bucket.Responses.Clear();
                }

                // Evict the bucket shell itself after 7 days post-expiry
                // so the alias and store don't grow forever
                if (bucket.Status == LobbyStatus.Expired
                    && (now - bucket.ExpiresAt).TotalDays >= 7)
                {
                    _store.TryRemove(bucket.Id, out _);
                }
            }
        }
    }
}