namespace SalesAnalytics.Services
{
    public static class RefreshLock
    {
        private static bool _isRunning = false;

        public static bool TryStart()
        {
            if (_isRunning) return false;
            _isRunning = true;
            return true;
        }

        public static void End()
        {
            _isRunning = false;
        }
    }

}
