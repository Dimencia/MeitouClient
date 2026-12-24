using Meitou.Simulation.Player;

namespace Meitou.Tests.Simulation;

/// <summary>
/// Map pin interface commands publish their changes while time is paused.
/// </summary>
public class MapPinTests
{
    /// <summary>
    /// Adding, editing and removing a pin updates the visible snapshot without advancing the world or replaying the commands on resume.
    /// </summary>
    [Fact]
    public void Map_pins_apply_while_paused_without_replaying_on_resume()
    {
        var (world, _, _, _) = ServerTown.Started(null);
        using var cleanup = world;
        long tick = world.Tick;

        world.Commands.Enqueue(new AddMapPinCommand("Camp", 100, -200, MapPinScope.Private, 2) { Tick = tick });
        world.ApplyPausedInterfaceCommands();

        var pin = Assert.Single(world.Snapshot.MapPins);
        Assert.Equal("Camp", pin.Name);
        Assert.Equal(100f, pin.X);
        Assert.Equal(-200f, pin.Z);
        Assert.Equal(tick, world.Tick);

        world.Commands.Enqueue(new UpdateMapPinCommand(pin.Id, "Home", MapPinScope.Private, 3) { Tick = tick });
        world.ApplyPausedInterfaceCommands();

        var updated = Assert.Single(world.Snapshot.MapPins);
        Assert.Equal(pin.Id, updated.Id);
        Assert.Equal("Home", updated.Name);
        Assert.Equal(3, updated.ColourIndex);
        Assert.Equal(tick, world.Tick);

        world.Commands.Enqueue(new RemoveMapPinCommand(pin.Id) { Tick = tick });
        world.ApplyPausedInterfaceCommands();

        Assert.Empty(world.Snapshot.MapPins);
        Assert.Equal(tick, world.Tick);

        world.RunTick();
        Assert.Empty(world.Snapshot.MapPins);

        world.Commands.Enqueue(new AddMapPinCommand("Trail", 300, 400, MapPinScope.Private, 0) { Tick = world.Tick });
        world.RunTick();
        Assert.Equal("Trail", Assert.Single(world.Snapshot.MapPins).Name);
    }
}
