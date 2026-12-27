using Core.Scenario;
using Xunit;

namespace OpenRCS.Tests;

public class ScenarioTests
{
    [Fact]
    public void RouteLibraryHasUniqueScenarioIds()
    {
        var scenarios = ScenarioTester.CreateTestScenarios();
        Assert.NotEmpty(scenarios);
        Assert.Distinct(scenarios.Select(s => s.Id));
    }

    [Fact]
    public void TrackGeometryConnectsItsDeclaredNodes()
    {
        foreach (var scenario in ScenarioTester.CreateTestScenarios())
        {
            var layout = scenario.SimulationLayout;
            Assert.NotEmpty(layout.TrackEdges);
            foreach (var edge in layout.TrackEdges.Values)
            {
                Assert.Equal(layout.TrackNodes[edge.From].Position, edge.Geometry.First());
                Assert.Equal(layout.TrackNodes[edge.To].Position, edge.Geometry.Last());
            }
        }
    }

    [Fact]
    public void DiagramReferencesExistingLayoutObjects()
    {
        foreach (var scenario in ScenarioTester.CreateTestScenarios())
        {
            var diagram = scenario.SignalDiagram;
            var layout = scenario.SimulationLayout;
            foreach (var signal in diagram.Signals)
                Assert.Contains(signal.SignalId, layout.Signals);
            foreach (var turnout in diagram.Switches.Values)
                Assert.Contains(turnout.SwitchId, layout.Switches);
            foreach (var circuit in diagram.Tracks.SelectMany(track => track.TrackCircuitIds))
                Assert.Contains(circuit, layout.TrackCircuits);
        }
    }
}
