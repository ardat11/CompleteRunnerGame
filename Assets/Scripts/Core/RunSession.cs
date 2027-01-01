using System;

namespace Runner
{
    public enum RunPhase { Waiting, Countdown, Running, Won, Lost }

    public sealed class RunSession
    {
        public RunPhase Phase { get; private set; }
        public bool Running => Phase == RunPhase.Running;
        public float SecondsLeft { get; private set; }
        public int Score { get; private set; }
        public int Health { get; private set; }
        public float ShotInterval { get; private set; }

        public RunSession(int health, int score, float shotInterval)
        {
            if (health <= 0) throw new ArgumentOutOfRangeException(nameof(health));
            Health = health;
            Score = score;
            ShotInterval = Math.Max(0.05f, shotInterval);
        }

        public void Begin(float delay)
        {
            if (Phase != RunPhase.Waiting) return;
            SecondsLeft = Math.Max(0, delay);
            Phase = RunPhase.Countdown;
        }

        public void Advance(float deltaTime)
        {
            if (Phase != RunPhase.Countdown || deltaTime <= 0) return;
            SecondsLeft -= deltaTime;
            // Keep the start cue on screen for one second.
            if (SecondsLeft <= -1f) Phase = RunPhase.Running;
        }

        public bool TryApply(string tag)
        {
            if (!Running) return false;
            switch (tag)
            {
                case "Coin":
                    if (Score < int.MaxValue) Score++;
                    break;
                case "HigherCoin":
                    // The boost also helps a player with a negative balance.
                    Score = Score > 0 ? (int)Math.Min(int.MaxValue, 2L * Score) : Score / 2;
                    break;
                case "LowerCoin":
                case "Enemy":
                    Score = (int)Math.Max(int.MinValue, Score - 10L);
                    break;
                case "HigherFR":
                    ShotInterval = Math.Max(0.05f, ShotInterval / 2);
                    break;
                case "EnemyBullet":
                    if (--Health == 0) Phase = RunPhase.Lost;
                    break;
                case "FinishLine":
                    Phase = RunPhase.Won;
                    break;
                default:
                    return false;
            }
            return true;
        }
    }
}
