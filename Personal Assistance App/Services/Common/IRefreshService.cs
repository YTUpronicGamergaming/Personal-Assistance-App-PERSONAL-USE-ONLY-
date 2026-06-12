using System;

namespace Personal_Assistance_App.Services.Common
{
    public interface IRefreshService
    {
        event Action? RefreshRequested;
        event Action<bool>? RefreshStateChanged; // true = started, false = finished

        void RequestRefresh();
        void Start();
        void Complete();
    }
}