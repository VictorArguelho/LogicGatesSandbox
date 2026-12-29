public class NotGate : CircuitComponent
{
    protected override void OnRefreshOutput() =>
        _outputs[0].SetSignal(!_inputs[0]);
}