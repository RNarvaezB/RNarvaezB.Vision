using System.Configuration;

namespace RNarvaezB.Vision.Settings
{
    public class FileSettings
    {
        public int id { get; set; } = 0;

        public string token { get; set; } = "";
        public string name  { get; set; } = "";
        public string path  { get; set; } = "";
    }

    public class HalconSettings
    {
        public int id     { get; set; } = 0;
        public int device { get; set; } = 0;

        public string token      { get; set; } = "";
        public string modelPath  { get; set; } = "";
        public string outputPath { get; set; } = "";
        public string modelName  { get; set; } = "";
    }

    public class HalconGigevisionSettings
    {
        public int id                   { get; set; } = 0;
        public int horizontalResolution { get; set; } = 0;
        public int verticalResolution   { get; set; } = 0;
        public int imageWidth           { get; set; } = 0;
        public int imageHeight          { get; set; } = 0;
        public int startRow             { get; set; } = 0;
        public int startColumn          { get; set; } = 0;
        public int bitsPerChannel       { get; set; } = -1;
        public int generic              { get; set; } = -1;
        public int port                 { get; set; } = 0;
        public int lineIn               { get; set; } = -1;

        public string token           { get; set; } = "";
        public string name            { get; set; } = "";
        public string field           { get; set; } = "progressive";
        public string colorSpace      { get; set; } = "default";
        public string externalTrigger { get; set; } = "false";
        public string cameraType      { get; set; } = "default";
        public string device          { get; set; } = "";
        public string outputPath      { get; set; } = "";
    }

    public class HeliosSettings
    {
        public int id { get; set; } = 0;

        public string token { get; set; } = "";
    }

    public class HikVisionSettings
    {
        public int id   { get; set; } = 0;
        public int port { get; set; } = 9000;

        public string token    { get; set; } = "";
        public string ip       { get; set; } = "";
        public string user     { get; set; } = "";
        public string password { get; set; } = "";
        public string path     { get; set; } = "";
    }

    public class SerilogSettings
    {
        public int id { get; set; } = 0;

        public string token    { get; set; } = "";
        public string path     { get; set; } = "";
        public string filename { get; set; } = "";
        public string template { get; set; } = "";
    }

    public class OnvifSettings
    {
        public int id          { get; set; } = 0;
        public string token    { get; set; } = "";
        public string ip       { get; set; } = "";
        public string user     { get; set; } = "";
        public string password { get; set; } = "";
        public string outPath  { get; set; } = "";
    }

    public class RtspSettings
    {
        public int id   { get; set; } = 0;
        public int port { get; set; } = 0;

        public string token    { get; set; } = "";
        public string scheme   { get; set; } = "";
        public string user     { get; set; } = "";
        public string password { get; set; } = "";
        public string ip       { get; set; } = "";
        public string rtspPath { get; set; } = "";
        public string path     { get; set; } = "";
    }

    public class StateMachineSettings
    {
        public int id           { get; set; } = 0;
        public int reconnect    { get; set; } = 0;
        public int timerElapsed { get; set; } = 1000;
        public int stateDelay   { get; set; } = 100;

        public string token { get; set; } = "";
    }

    public class TcpSettings
    {
        public int id       { get; set; } = 0;
        public int port     { get; set; } = 9000;
        public int capacity { get; set; } = 1;

        public string token { get; set; } = "";
        public string ip    { get; set; } = "127.0.0.1";
    }

    public class WebcamSettings
    {
        public int id { get; set; } = 0;

        public string token { get; set; } = "";
    }

    public class SettingsManager
    {
        public Dictionary<string, Dictionary<string, Dictionary<string, string>>> GeneralSettingsToken = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();
        public Dictionary<string, Dictionary<string, Dictionary<string, string>>> GeneralSettingsID    = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();

        public SettingsManager()
        {
            GeneralSection generalSection = (GeneralSection)ConfigurationManager.GetSection("GeneralSettings");

            foreach (KeyValuePair<string, GeneralCollection> entry in generalSection.Collections)
            {
                GeneralCollection generalCollection = entry.Value;

                var Group = new Dictionary<string, Dictionary<string, string>>();

                foreach (GeneralElement element in generalCollection)
                {
                    var Member = new Dictionary<string, string>();

                    foreach (var prop in element.GetAllAttributes())
                        Member[prop.Key] = prop.Value;

                    Group[element["Token"]] = Member;
                }

                GeneralSettingsToken[entry.Key] = Group;
            }

            foreach (KeyValuePair<string, GeneralCollection> entry in generalSection.Collections)
            {
                GeneralCollection generalCollection = entry.Value;

                var Group = new Dictionary<string, Dictionary<string, string>>();

                foreach (GeneralElement element in generalCollection)
                {
                    var Member = new Dictionary<string, string>();

                    foreach (var prop in element.GetAllAttributes())
                        Member[prop.Key] = prop.Value;

                    Group[element["ID"]] = Member;
                }

                GeneralSettingsID[entry.Key] = Group;
            }
        }

        public List<FileSettings> GetAllFileSettings()
        {
            List<FileSettings> allFileSettings = new List<FileSettings>();

            for (int i = 0; i < GeneralSettingsID["Files"].Count; i++)
            {
                string sid = i.ToString();
                allFileSettings.Add(new FileSettings
                {
                    id    = Convert.ToInt32(GeneralSettingsID["Files"][sid]["ID"]),
                    token = GeneralSettingsID["Files"][sid]["Token"],
                    name  = GeneralSettingsID["Files"][sid]["Nombre"],
                    path  = GeneralSettingsID["Files"][sid]["Ruta"]
                });
            }

            return allFileSettings;
        }

        public List<HalconSettings> GetAllHalconSettings()
        {
            List<HalconSettings> allHalconSettings = new List<HalconSettings>();

            for (int i = 0; i < GeneralSettingsID["Halcons"].Count; i++)
            {
                string sid = i.ToString();
                allHalconSettings.Add(new HalconSettings
                {
                    id         = Convert.ToInt32(GeneralSettingsID["Halcons"][sid]["ID"]),
                    token      = GeneralSettingsID["Halcons"][sid]["Token"],
                    modelPath  = GeneralSettingsID["Halcons"][sid]["RutaModelo"],
                    modelName  = GeneralSettingsID["Halcons"][sid]["NombreModelo"],
                    outputPath = GeneralSettingsID["Halcons"][sid]["RutaSalida"],
                    device     = Convert.ToInt32(GeneralSettingsID["Halcons"][sid]["Dispositivo"])
                });
            }

            return allHalconSettings;
        }

        public List<HalconGigevisionSettings> GetAllHalconGEVSettings()
        {
            List<HalconGigevisionSettings> allHalconGEVSettings = new List<HalconGigevisionSettings>();

            for (int i = 0; i < GeneralSettingsID["HalconGEVs"].Count; i++)
            {
                string sid = i.ToString();
                allHalconGEVSettings.Add(new HalconGigevisionSettings
                {
                    id                   = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["ID"]),
                    token                = GeneralSettingsID["HalconGEVs"][sid]["Token"],
                    horizontalResolution = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["ResolucionHorizontal"]),
                    verticalResolution   = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["ResolucionVertigal"]),
                    imageWidth           = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["Ancho"]),
                    imageHeight          = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["Alto"]),
                    startRow             = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["FilaInicial"]),
                    startColumn          = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["ColumnaInicial"]),
                    bitsPerChannel       = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["BitsPorCanal"]),
                    generic              = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["Generico"]),
                    port                 = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["Puerto"]),
                    lineIn               = Convert.ToInt32(GeneralSettingsID["HalconGEVs"][sid]["LineaEntrada"]),
                    name                 = GeneralSettingsID["HalconGEVs"][sid]["Nombre"],
                    field                = GeneralSettingsID["HalconGEVs"][sid]["Campo"],
                    colorSpace           = GeneralSettingsID["HalconGEVs"][sid]["EspacioColor"],
                    externalTrigger      = GeneralSettingsID["HalconGEVs"][sid]["TriggerExterno"],
                    cameraType           = GeneralSettingsID["HalconGEVs"][sid]["TipoCamara"],
                    device               = GeneralSettingsID["HalconGEVs"][sid]["Dispositivo"],
                    outputPath           = GeneralSettingsID["HalconGEVs"][sid]["RutaSalida"]
                });
            }

            return allHalconGEVSettings;
        }

        public List<HeliosSettings> GetAllHeliosSettings()
        {
            List<HeliosSettings> allHeliosSettings = new List<HeliosSettings>();

            for (int i = 0; i < GeneralSettingsID["Helios"].Count; i++)
            {
                string sid = i.ToString();
                allHeliosSettings.Add(new HeliosSettings
                {
                    id    = Convert.ToInt32(GeneralSettingsID["Helios"][sid]["ID"]),
                    token = GeneralSettingsID["Helios"][sid]["Token"]
                });
            }

            return allHeliosSettings;
        }

        public List<HikVisionSettings> GetAllHikVisionSettings()
        {
            List<HikVisionSettings> allHikVisionSettings = new List<HikVisionSettings>();

            for (int i = 0; i < GeneralSettingsID["HikVisions"].Count; i++)
            {
                string sid = i.ToString();
                allHikVisionSettings.Add(new HikVisionSettings
                {
                    id       = Convert.ToInt32(GeneralSettingsID["HikVisions"][sid]["ID"]),
                    port     = Convert.ToInt32(GeneralSettingsID["HikVisions"][sid]["Puerto"]),
                    token    = GeneralSettingsID["HikVisions"][sid]["Token"],
                    ip       = GeneralSettingsID["HikVisions"][sid]["IP"],
                    user     = GeneralSettingsID["HikVisions"][sid]["Usuario"],
                    password = GeneralSettingsID["HikVisions"][sid]["Pass"],
                    path     = GeneralSettingsID["HikVisions"][sid]["Ruta"]
                });
            }

            return allHikVisionSettings;
        }

        public List<SerilogSettings> GetAllSerilogSettings()
        {
            List<SerilogSettings> allSerilogSettings = new List<SerilogSettings>();

            for (int i = 0; i < GeneralSettingsID["Logs"].Count; i++)
            {
                string sid = i.ToString();
                allSerilogSettings.Add(new SerilogSettings
                {
                    id       = Convert.ToInt32(GeneralSettingsID["Logs"][sid]["ID"]),
                    token    = GeneralSettingsID["Logs"][sid]["Token"],
                    path     = GeneralSettingsID["Logs"][sid]["Ruta"],
                    filename = GeneralSettingsID["Logs"][sid]["Nombre"],
                    template = GeneralSettingsID["Logs"][sid]["Plantilla"]
                });
            }

            return allSerilogSettings;
        }

        public List<StateMachineSettings> GetAllStateMachinesSettings()
        {
            List<StateMachineSettings> allStateMachinesSettings = new List<StateMachineSettings>();

            for (int i = 0; i < GeneralSettingsID["StateMachines"].Count; i++)
            {
                string sid = i.ToString();
                allStateMachinesSettings.Add(new StateMachineSettings
                {
                    id           = Convert.ToInt32(GeneralSettingsID["StateMachines"][sid]["ID"]),
                    reconnect    = Convert.ToInt32(GeneralSettingsID["StateMachines"][sid]["Reconexion"]),
                    timerElapsed = Convert.ToInt32(GeneralSettingsID["StateMachines"][sid]["Intervalo"]),
                    stateDelay   = Convert.ToInt32(GeneralSettingsID["StateMachines"][sid]["Milisegundos"]),
                    token        = GeneralSettingsID["StateMachines"][sid]["Token"]
                });
            }

            return allStateMachinesSettings;
        }

        public List<TcpSettings> GetAllTcpSettings()
        {
            List<TcpSettings> allTcpSettings = new List<TcpSettings>();

            for (int i = 0; i < GeneralSettingsID["TCPs"].Count; i++)
            {
                string sid = i.ToString();
                allTcpSettings.Add(new TcpSettings
                {
                    id       = Convert.ToInt32(GeneralSettingsID["TCPs"][sid]["ID"]),
                    port     = Convert.ToInt32(GeneralSettingsID["TCPs"][sid]["Puerto"]),
                    token    = GeneralSettingsID["TCPs"][sid]["Token"],
                    ip       = GeneralSettingsID["TCPs"][sid]["IP"],
                    capacity = Convert.ToInt32(GeneralSettingsID["TCPs"][sid]["Capacidad"])
                });
            }

            return allTcpSettings;
        }

        public List<WebcamSettings> GetAllWebcamSettings()
        {
            List<WebcamSettings> allWebcamSettings = new List<WebcamSettings>();

            for (int i = 0; i < GeneralSettingsID["WebCams"].Count; i++)
            {
                string sid = i.ToString();
                allWebcamSettings.Add(new WebcamSettings
                {
                    id    = Convert.ToInt32(GeneralSettingsID["WebCams"][sid]["ID"]),
                    token = GeneralSettingsID["WebCams"][sid]["Token"]
                });
            }

            return allWebcamSettings;
        }

        public List<OnvifSettings> GetAllOnvifSettings()
        {
            List<OnvifSettings> allOnvifSettings = new List<OnvifSettings>();

            for (int i = 0; i < GeneralSettingsID["Onvifs"].Count; i++)
            {
                string sid = i.ToString();
                allOnvifSettings.Add(new OnvifSettings
                {
                    id       = Convert.ToInt32(GeneralSettingsID["Onvifs"][sid]["ID"]),
                    token    = GeneralSettingsID["Onvifs"][sid]["Token"],
                    ip       = GeneralSettingsID["Onvifs"][sid]["IP"],
                    user     = GeneralSettingsID["Onvifs"][sid]["Usuario"],
                    password = GeneralSettingsID["Onvifs"][sid]["Password"],
                    outPath  = GeneralSettingsID["Onvifs"][sid]["RutaSalida"]
                });
            }

            return allOnvifSettings;
        }

        public List<RtspSettings> GetAllRtspSettings()
        {
            List<RtspSettings> allRtspSettings = new List<RtspSettings>();

            for (int i = 0; i < GeneralSettingsID["RTSPs"].Count; i++)
            {
                string sid = i.ToString();
                allRtspSettings.Add(new RtspSettings
                {
                    id       = Convert.ToInt32(GeneralSettingsID["RTSPs"][sid]["ID"]),
                    token    = GeneralSettingsID["RTSPs"][sid]["Token"],
                    scheme   = GeneralSettingsID["RTSPs"][sid]["Esquema"],
                    ip       = GeneralSettingsID["RTSPs"][sid]["IP"],
                    port     = GeneralSettingsID["RTSPs"][sid]["Puerto"] == "" ? 0 : Convert.ToInt32(GeneralSettingsID["RTSPs"][sid]["Puerto"]),
                    user     = GeneralSettingsID["RTSPs"][sid]["Usuario"],
                    password = GeneralSettingsID["RTSPs"][sid]["Pass"],
                    rtspPath = GeneralSettingsID["RTSPs"][sid]["RtspRuta"],
                    path     = GeneralSettingsID["RTSPs"][sid]["Ruta"]
                });
            }

            return allRtspSettings;
        }
    }
}
