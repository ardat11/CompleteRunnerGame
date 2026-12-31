using Runner;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float horspeed;
    [SerializeField] private float verspeed;
    [SerializeField] private float leftlimit;
    [SerializeField] private float rightlimit;
    private DynamicJoystick joystick;
    public RunSession Session { get; private set; }

    public void Bind(RunSession session, DynamicJoystick controls)
    {
        Session = session;
        joystick = controls;
    }

    private void Update()
    {
        if (Session == null || !Session.Running) return;
        var position = transform.position;
        position.x = RunnerRules.MoveSideways(position.x, joystick.ReadHorizontal(),
            horspeed, Time.deltaTime, leftlimit, rightlimit);
        position.z += verspeed * Time.deltaTime;
        transform.position = position;
    }
}
