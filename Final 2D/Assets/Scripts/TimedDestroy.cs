using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _time;
    
    private void Update()
    {
        _time -= Time.deltaTime;
        if (_time <= 0)
            Destroy(gameObject);
    }
}
//         if (_runGame)
//{
//    _timeRemaining -= Time.deltaTime;
//    _hud.UpdateTimerText(_timeRemaining);
//
//    if (_timeRemaining <= 0)
//    {
//        EndGame();
//    }
//}