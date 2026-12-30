public class ToggablePort : Module
{
    protected override void OnInteract() =>
        _outputs[0].InvertSignal();
}