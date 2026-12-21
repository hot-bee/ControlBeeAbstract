using Dict = System.Collections.Generic.Dictionary<string, object?>;

namespace ControlBeeAbstract.Devices;

public interface ISpecialCommand
{
    object? SpecialCommand(int channel, Dict data);
}
