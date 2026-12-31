namespace Runner
{
    public sealed class ShotClock
    {
        private float elapsed;
        private bool fired;

        public bool Tick(float deltaTime, float interval)
        {
            if (deltaTime <= 0 || interval <= 0) return false;
            elapsed += deltaTime;
            if (fired && elapsed < interval) return false;
            elapsed = fired ? elapsed % interval : 0;
            fired = true;
            return true;
        }
    }
}
