using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace EscapeRoom.Tests.Helpers
{
    public sealed class TestConfiguration : IConfiguration
    {
        private readonly Dictionary<string, string?> values;

        public TestConfiguration(IDictionary<string, string?> values)
        {
            this.values = new Dictionary<string, string?>(values);
        }

        public string? this[string key]
        {
            get => values.TryGetValue(key, out string? value) ? value : null;
            set => values[key] = value;
        }

        public IEnumerable<IConfigurationSection> GetChildren()
        {
            return Array.Empty<IConfigurationSection>();
        }

        public IChangeToken GetReloadToken()
        {
            return new CancellationChangeToken(CancellationToken.None);
        }

        public IConfigurationSection GetSection(string key)
        {
            throw new NotSupportedException();
        }
    }
}
