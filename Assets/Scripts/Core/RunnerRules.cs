using System;

namespace Runner
{
    public static class RunnerRules
    {
        public static float MoveSideways(float position, float input, float speed,
            float deltaTime, float left, float right)
        {
            float direction = Math.Max(-1f, Math.Min(1f, input));
            return Math.Max(left, Math.Min(right, position + direction * speed * deltaTime));
        }

        public static bool InRange(float distanceAhead, float limit) =>
            distanceAhead > 0 && distanceAhead < limit;
    }
}
