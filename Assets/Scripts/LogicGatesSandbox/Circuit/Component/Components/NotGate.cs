public class NotGate : CircuitComponent
{
    protected override void OnInputNodeChange(bool signal) =>
        _outputs[0].SetSignal(!signal);
}