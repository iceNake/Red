using UnityEngine;

[CreateAssetMenu(fileName = "Grandma", menuName = "Scriptable Objects/Grandma")]
public class Grandma : ScriptableObject
{
    public GameObject[] attacks;
    public Transform[] spawnPoints;
    public enum DI {Neutral, Side, Up, Down};
    public Player player;
    private bool _isPlayerFlipped;

    public void ExecuteAttack(DI directionalInput, bool flipped)
    {
        _isPlayerFlipped = flipped;
        switch(directionalInput)
        {
            case DI.Neutral:
                NeutralG();
                break;
            
            case DI.Side:
                SideG();
                break;
            
            case DI.Up:
                UpG();
                break;
            
            case DI.Down:
                DownG();
                break;
        }
    }
    public void NeutralG()
    {
        attacks[0].transform.position = spawnPoints[0].transform.position;
        attacks[0].SetActive(true);
    }
    public void SideG()
    {
        
    }

    public void UpG()
    {
       
    }

    public void DownG()
    {
        
    }

}
