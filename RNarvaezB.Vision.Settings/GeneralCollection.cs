using System.Configuration;

namespace RNarvaezB.Vision.Settings
{
    [ConfigurationCollection(typeof(GeneralElement), AddItemName = "add")]
    public class GeneralCollection : ConfigurationElementCollection, IEnumerable<GeneralElement>
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new GeneralElement();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((GeneralElement)element)["Token"];
        }

        public new IEnumerator<GeneralElement> GetEnumerator()
        {
            foreach (var key in BaseGetAllKeys())
                yield return (GeneralElement)BaseGet(key);
        }

        public void Add(GeneralElement element)
        {
            var key = GetElementKey(element);
            if (BaseGet(key) != null)
                BaseRemove(key);

            BaseAdd(element);
        }

        public override bool IsReadOnly() => false;
    }
}
