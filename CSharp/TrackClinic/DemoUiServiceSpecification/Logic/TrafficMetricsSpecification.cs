using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using AwesomeAssertions;
using DemoUi.Logic;

namespace DemoUiServiceSpecification.Logic;

public class TrafficMetricsSpecification
{
  [Test]
  public void ShouldCountOnlyTimestampsWithinLastSecondInTrafficStats()
  {
    // GIVEN
    var metrics = new TrafficMetrics();
    var timestamps = GetRequestTimestamps(metrics);
    var now = Stopwatch.GetTimestamp();
    timestamps.Enqueue(now - Stopwatch.Frequency - 1);
    timestamps.Enqueue(now);

    // WHEN
    var stats = metrics.CreateTrafficStats(false, 0);

    // THEN
    stats.CurrentRps.Should().Be(1);
  }

  [Test]
  public void ShouldNotRemoveExpiredTimestampsWhenCreatingTrafficStats()
  {
    // GIVEN
    var metrics = new TrafficMetrics();
    var timestamps = GetRequestTimestamps(metrics);
    timestamps.Enqueue(Stopwatch.GetTimestamp() - Stopwatch.Frequency * 2);

    // WHEN
    var firstSnapshot = metrics.CreateTrafficStats(false, 0);
    var secondSnapshot = metrics.CreateTrafficStats(false, 0);

    // THEN
    firstSnapshot.CurrentRps.Should().Be(0);
    secondSnapshot.CurrentRps.Should().Be(0);
    timestamps.Count.Should().Be(1);
  }

  private static ConcurrentQueue<long> GetRequestTimestamps(TrafficMetrics metrics)
  {
    var field = typeof(TrafficMetrics).GetField("_requestTimestamps", BindingFlags.Instance | BindingFlags.NonPublic);
    field.Should().NotBeNull();
    return (ConcurrentQueue<long>)field!.GetValue(metrics)!;
  }
}