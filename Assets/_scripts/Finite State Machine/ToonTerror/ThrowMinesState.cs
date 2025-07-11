using Enemy;
using FiniteStateMachine;
using UnityEngine;

namespace FSM_ToonTerror
{
    public class ThrowMinesState : State<ToonTerror>
    {
        public ThrowMinesState(ToonTerror enemy, StateMachine<ToonTerror> stateMachine) : base(enemy, stateMachine) { }

        public override void Enter()
        {
            enemy.RotateToPlayer();
            Explosion();
            stateMachine.ChangeState(enemy.ChaseState);
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }

        private void Explosion()
        {
            for (int i = 0; i < enemy.MinesToThrow; i++)
            {
                //GameObject bomb = GameObject.Instantiate(enemy.MinePrefab, enemy.transform.position);
                Debug.Log("DetonateBomb");
            }
        }
    }
}
