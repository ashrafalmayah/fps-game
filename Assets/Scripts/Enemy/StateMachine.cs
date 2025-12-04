using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public BaseState ActiveState;
    public PatrolState patrolState;

    public void Initialise(){
        patrolState = new PatrolState();
        ChangeState(patrolState);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(ActiveState != null){
            ActiveState.Perform();
        }
    }
    public void ChangeState(BaseState NewState)
    {
        if(ActiveState != null){
            ActiveState.Exit();
        }
        
        ActiveState = NewState;

        if(ActiveState != null){
            ActiveState.stateMachine = this;
            ActiveState.enemy = GetComponent<Enemy>();
            ActiveState.Enter();
        }

    }
}
