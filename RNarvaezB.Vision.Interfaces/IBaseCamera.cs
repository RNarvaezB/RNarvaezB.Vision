namespace RNarvaezB.Vision.Interfaces
{
    public interface IBaseCamera
    {
        void Connect();

        void Disconnect();

        void GrabFrame();
    }
}
