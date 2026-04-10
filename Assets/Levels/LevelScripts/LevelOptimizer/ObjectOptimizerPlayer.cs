using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectOptimizerPlayer : ObjectOptimizer
{
    public bool isPillars;
    private int firstActive = -1;
    private int firstInactive = -1;

    public int FirstInactive { get => firstInactive; }

    public override void Initialize(GameObject[][] objects, int yOffset, float objectOffset, float visibleDistance)
    {
        base.Initialize(objects, yOffset, objectOffset, visibleDistance);

        this.visibleDistance = -float.MaxValue;
        OptimizeFor(Vector3.zero);
        this.visibleDistance = visibleDistance;
    }

    public override void OptimizeFor(Vector3 position)
    {
        if (!isInitialized) return;

        if (firstActive == -1)
        {
            base.OptimizeFor(position);
            firstActive = 0;
            return;
        }

        bool resetFirstActive = true;

        firstInactive = -1;
        for (int i = firstActive; i < rowsActive.Length; i++)
        {
            float distance = Mathf.Abs(position.z - (i + yOffset) * objectOffset);
            float sign = Mathf.Sign(position.z - (i + yOffset) * objectOffset);
            bool active = distance <= visibleDistance;

            if (!active)
            {
                if (!resetFirstActive)
                {
                    firstInactive = i;
                    break;
                }
                continue;
            }

            if (resetFirstActive)
            {
                resetFirstActive = false;
                firstActive = i;
            }

            SetRowActive(i, active = true);
        }

        if (FirstInactive == -1)
        {
            firstInactive = rowsActive.Length;
        }
    }

    protected override void SetRowActive(int index, bool active)
    {
        if (index >= objects.Length - 1) return;

        base.SetRowActive(index, active);
 
        if (active && isPillars)
        {
            PillarLifter.CalculateTheRow(index);
        }
    }
}

