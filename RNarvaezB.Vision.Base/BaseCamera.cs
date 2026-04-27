using RNarvaezB.Vision.Interfaces;

namespace RNarvaezB.Vision.Base
{
    public abstract class BaseCamera : IBaseCamera
    {
        public abstract void Connect();

        public abstract void Disconnect();

        public abstract void GrabFrame();
    }
}
