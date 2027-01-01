using NUnit.Framework;
using Runner;

public class RunSessionTests
{
    private static RunSession Running(int health = 1, int score = 0)
    {
        var run = new RunSession(health, score, 1);
        run.Begin(0);
        run.Advance(1);
        return run;
    }

    [Test]
    public void CountdownCannotRestartOrAcceptEarlyCollisions()
    {
        var run = new RunSession(1, 0, 1);
        Assert.IsFalse(run.TryApply("Coin"));
        run.Begin(3.5f);
        run.Advance(2);
        run.Begin(5);
        Assert.AreEqual(1.5f, run.SecondsLeft);
        run.Advance(1.5f);
        Assert.AreEqual(RunPhase.Countdown, run.Phase);
        Assert.IsFalse(run.TryApply("FinishLine"));
        run.Advance(1);
        Assert.IsTrue(run.Running);
        Assert.AreEqual(0, run.Score);
    }

    [TestCase("Coin", 4, 5)]
    [TestCase("HigherCoin", 4, 8)]
    [TestCase("HigherCoin", -9, -4)]
    [TestCase("LowerCoin", 4, -6)]
    [TestCase("Enemy", 12, 2)]
    public void PickupsAndEnemyContactKeepExistingScoreRules(string tag, int initial, int expected)
    {
        var run = Running(score: initial);
        Assert.IsTrue(run.TryApply(tag));
        Assert.AreEqual(expected, run.Score);
        Assert.AreEqual(1, run.Health);
    }

    [TestCase("OurBullet")]
    [TestCase("Untagged")]
    [TestCase("Player")]
    public void UnhandledTriggersAreNotConsumed(string tag)
    {
        var run = Running();
        Assert.IsFalse(run.TryApply(tag));
        Assert.AreEqual(0, run.Score);
        Assert.AreEqual(1, run.Health);
    }

    [Test]
    public void HostileShotsTakeOneLifeAndOnlyLastHitEndsRun()
    {
        var run = Running(2, 7);
        run.TryApply("EnemyBullet");
        Assert.AreEqual(1, run.Health);
        Assert.IsTrue(run.Running);
        run.TryApply("EnemyBullet");
        Assert.AreEqual(RunPhase.Lost, run.Phase);
        Assert.AreEqual(0, run.Health);
        Assert.AreEqual(7, run.Score);
    }

    [TestCase("EnemyBullet", RunPhase.Lost)]
    [TestCase("FinishLine", RunPhase.Won)]
    public void FirstTerminalEventLocksControlsAndScore(string tag, RunPhase expected)
    {
        var run = Running(score: 9);
        Assert.IsTrue(run.TryApply(tag));
        foreach (string next in new[] { "FinishLine", "EnemyBullet", "Enemy", "Coin", "HigherFR" })
            Assert.IsFalse(run.TryApply(next));
        run.Begin(0);
        run.Advance(10);
        Assert.AreEqual(expected, run.Phase);
        Assert.AreEqual(9, run.Score);
        Assert.AreEqual(1f, run.ShotInterval);
    }

    [Test]
    public void RepeatedBoostsHaveABoundedInterval()
    {
        var run = Running();
        run.TryApply("HigherFR");
        Assert.AreEqual(0.5f, run.ShotInterval);
        for (int i = 0; i < 100; i++) run.TryApply("HigherFR");
        Assert.AreEqual(0.05f, run.ShotInterval);
    }

    [Test]
    public void ShotClockHonoursBoostDuringCooldown()
    {
        var clock = new ShotClock();
        Assert.IsFalse(clock.Tick(0, 1));
        Assert.IsTrue(clock.Tick(0.1f, 1));
        Assert.IsFalse(clock.Tick(0.25f, 1));
        Assert.IsTrue(clock.Tick(0.25f, 0.5f));
        Assert.IsFalse(clock.Tick(0.25f, 0.5f));
    }

    [TestCase(-1, false)]
    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(40, false)]
    [TestCase(41, false)]
    public void EnemyFiresOnlyAheadAndInsideRange(int distance, bool expected)
    {
        Assert.AreEqual(expected, RunnerRules.InRange(distance, 40));
    }

    [TestCase(0, 0.5f, 2)]
    [TestCase(9, 1, 10)]
    [TestCase(-9, -1, -10)]
    [TestCase(0, 2, 4)]
    public void SteeringUsesHorizontalSpeedAndLaneLimits(float x, float input, float expected)
    {
        Assert.AreEqual(expected, RunnerRules.MoveSideways(x, input, 8, 0.5f, -10, 10));
    }

    [TestCase("HigherCoin", 1500000000, int.MaxValue)]
    [TestCase("Coin", int.MaxValue, int.MaxValue)]
    [TestCase("Enemy", int.MinValue, int.MinValue)]
    [TestCase("LowerCoin", int.MinValue + 9, int.MinValue)]
    public void ScoreCannotWrapAround(string tag, int initial, int expected)
    {
        var run = Running(score: initial);
        Assert.IsTrue(run.TryApply(tag));
        Assert.AreEqual(expected, run.Score);
    }
}
