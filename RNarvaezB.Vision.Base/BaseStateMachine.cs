using RNarvaezB.Vision.Interfaces;
using RNarvaezB.Vision.Settings;
using Timer = System.Timers.Timer;

namespace RNarvaezB.Vision.Base
{
    public enum VntStates
    {
        noLastState,
        connectionState,
        acquisitionState,
        processingState,
        outputState,
        restartState,
        stopState,
        noNextState
    }

    public class BaseStateMachineEventArgs : EventArgs
    {
        public string Message { get; }

        public BaseStateMachineEventArgs(string message)
        {
            Message = message;
        }
    }

    public abstract class BaseStateMachine : IDisposable
    {
        public event EventHandler<BaseStateMachineEventArgs>? StateMachineMessage;


        protected readonly StateMachineSettings stateMachineSettings;

        protected Timer? eventTimer;

        public VntStates LastState { get; protected set; }

        public VntStates NextState { get; protected set; }


        public BaseStateMachine(int id, bool setEventTimer = false)
        {
            SettingsManager settingsManager = new SettingsManager();
            List<StateMachineSettings> allStateMachineSettings = settingsManager.GetAllStateMachinesSettings();

            if (allStateMachineSettings.Count <= id)
                throw new ArgumentOutOfRangeException($"No settings for State Machine {id} were found.");

            stateMachineSettings = allStateMachineSettings[id];

            if (setEventTimer)
            {
                eventTimer = new Timer(stateMachineSettings.timerElapsed);
                eventTimer.AutoReset = true;
                eventTimer.Elapsed += OnElapsed;
                eventTimer.Start();
            }
        }

        protected abstract void OnElapsed(object? sender, EventArgs e);

        protected virtual void SendMessage(string message)
        {
            StateMachineMessage?.Invoke(this, new BaseStateMachineEventArgs(message));
        }

        protected abstract void ConnectionState();

        protected abstract void AcquisitionState();

        protected abstract void ProcessingState();

        protected abstract void OutputState();

        protected abstract void RestartState();

        protected abstract void StopState();

        public async Task RunStateAsync()
        {
            while (NextState != VntStates.noNextState)
            {
                switch (NextState)
                {
                    case VntStates.connectionState:
                        ConnectionState();
                        break;

                    case VntStates.acquisitionState:
                        AcquisitionState();
                        break;

                    case VntStates.processingState:
                        ProcessingState();
                        break;

                    case VntStates.outputState:
                        OutputState();
                        break;

                    case VntStates.restartState:
                        RestartState();
                        await Task.Delay(stateMachineSettings.reconnect);
                        break;

                    case VntStates.stopState:
                        StopState();
                        break;

                    default:
                        break;
                }

                await Task.Delay(stateMachineSettings.stateDelay);
            }
        }

        public virtual void Dispose()
        {
            if (eventTimer != null)
            {
                eventTimer.Elapsed -= OnElapsed;
                eventTimer.Stop();
                eventTimer.Dispose();
                eventTimer = null;
            }
        }
    }
}
