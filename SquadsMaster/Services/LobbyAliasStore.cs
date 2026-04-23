using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace SquadsMaster.Services
{
    public class LobbyAliasStore
    {
        // alias → GUID
        private static readonly ConcurrentDictionary<string, string> _aliases = new();

        /// <summary>
        /// Creates a short alias for the given lobby GUID and returns it.
        /// Retries on the rare collision.
        /// </summary>
        public string CreateAlias(string lobbyId)
        {
            string alias;
            do { alias = GenerateAlias(); }
            while (!_aliases.TryAdd(alias, lobbyId));  // retry if collision

            return alias;
        }

        /// <summary>
        /// Resolves a short alias to a lobby GUID. Returns null if not found.
        /// </summary>
        public string? Resolve(string alias) =>
            _aliases.TryGetValue(alias.ToUpper(), out var id) ? id : null;

        /// <summary>
        /// Removes the alias when the lobby is deleted.
        /// </summary>
        public void Remove(string alias) =>
            _aliases.TryRemove(alias.ToUpper(), out _);

        /// <summary>
        /// Removes all aliases pointing to a given lobby GUID.
        /// Called when the lobby is deleted by the admin.
        /// </summary>
        public void RemoveByLobbyId(string lobbyId)
        {
            foreach (var (alias, id) in _aliases)
                if (id == lobbyId)
                    _aliases.TryRemove(alias, out _);
        }

        private static string GenerateAlias()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var bytes = new byte[6];
            RandomNumberGenerator.Fill(bytes);
            return new string(bytes.Select(b => chars[b % chars.Length]).ToArray());
        }
    }
}