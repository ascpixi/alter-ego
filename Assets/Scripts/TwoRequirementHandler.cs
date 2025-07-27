using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

class TwoRequirementHandler : MonoBehaviour {
    bool first, second;
    bool bothWereMet = false;
    public UnityEvent onCriteriaMeet;
    public UnityEvent onCriteriaChange;

    public void SetFirst(bool value)
    {
        first = value;
        if (first && second) { onCriteriaMeet.Invoke(); bothWereMet = true; }
        else if(bothWereMet) { onCriteriaChange.Invoke(); bothWereMet = false; }
    }

    public void SetSecond(bool value)
    {
        second = value;
        if (first && second) { onCriteriaMeet.Invoke(); bothWereMet = true; }
        else if (bothWereMet) { onCriteriaChange.Invoke(); bothWereMet = false; }
    }
}
