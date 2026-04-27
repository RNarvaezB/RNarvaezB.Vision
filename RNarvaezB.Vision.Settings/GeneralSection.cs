using System.Configuration;
using System.Xml;

namespace RNarvaezB.Vision.Settings
{
    public class GeneralSection : ConfigurationSection
    {
        private Dictionary<string, GeneralCollection> _collections = new Dictionary<string, GeneralCollection>();

        public IReadOnlyDictionary<string, GeneralCollection> Collections => _collections;

        protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
        {
            if (reader.NodeType != XmlNodeType.Element || reader.IsEmptyElement)
                return false;

            var collection = new GeneralCollection();

            string parentElementName = elementName;
            if (!reader.Read())
                return false;

            while (!(reader.NodeType == XmlNodeType.EndElement && reader.Name == parentElementName))
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name == "add")
                {
                    var element = new GeneralElement();
                    if (reader.HasAttributes)
                    {
                        while (reader.MoveToNextAttribute())
                        {
                            element[reader.Name] = reader.Value;
                        }
                        reader.MoveToElement();
                    }
                    collection.Add(element);
                }
                if (!reader.Read())
                    break;
            }
            _collections[elementName] = collection;
            return true;
        }
    }
}
