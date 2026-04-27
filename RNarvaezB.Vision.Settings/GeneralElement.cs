using System.Configuration;

namespace RNarvaezB.Vision.Settings
{
    public class GeneralElement : ConfigurationElement
    {
        private readonly Dictionary<string, string> customAttributes = new Dictionary<string, string>();

        public new string this[string propertyName]
        {
            get => customAttributes.TryGetValue(propertyName, out var value) ? value : null;
            set => customAttributes[propertyName] = value;
        }

        public IDictionary<string, string> GetAllAttributes() => new Dictionary<string, string>(customAttributes);
    }
}
