using RNarvaezB.Vision.Interfaces;

namespace RNarvaezB.Vision.Base
{
    public abstract class BaseModel : IBaseModel
    {
        private bool isRunning = false;

        private CancellationToken cToken;

        public BaseModel(CancellationToken cToken)
        {
            this.cToken = cToken;
        }

        public abstract void RunModel();

        public abstract void StopModel();
    }
}
