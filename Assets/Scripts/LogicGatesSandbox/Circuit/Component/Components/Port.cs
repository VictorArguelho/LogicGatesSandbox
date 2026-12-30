public class Port : CircuitComponent
{
    protected override void OnEnable()
    {
        base.OnEnable();
        PortManger.Register(this);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        PortManger.Unregister(this);
    }
}