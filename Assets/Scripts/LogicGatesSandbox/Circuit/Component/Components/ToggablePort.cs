public class ToggablePort : CircuitComponent
{
    protected override void OnInteract() =>
        _outputs[0].InvertSignal();
}