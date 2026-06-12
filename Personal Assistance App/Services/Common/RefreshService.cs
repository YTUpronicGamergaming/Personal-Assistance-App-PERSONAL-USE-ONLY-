using System;

namespace Personal_Assistance_App.Services.Common
{
    public class RefreshService : IRefreshService
    {
        public event Action? RefreshRequested;
        public event Action<bool>? RefreshStateChanged;

        public void RequestRefresh() => RefreshRequested?.Invoke();
        public void Start() => RefreshStateChanged?.Invoke(true);
        public void Complete() => RefreshStateChanged?.Invoke(false);
    }
}
