using System;
using System.Collections;
using UnityEngine;

public class GrandmaController : MonoBehaviour
{
    [SerializeField] private Player player;
    public GameObject[] attacks;
    public Transform[] spawnPoints;
    public bool canCast;
    private bool _isPlayerFlipped;
    public float refreshCooldown;
    public enum DI {Neutral, Side, Up, Down};

    private void Start()
    {
        canCast = true;
    }
    public void ReadInput(Vector2 Di, bool flipped)
    {
        _isPlayerFlipped = !flipped;
        if (canCast) 
        {
            if (Di.x == 0 && Di.y == 0)
            {
                ExecuteAttack(DI.Neutral);
            }
            else if (Di.y > 0.15f)
            {
                ExecuteAttack(DI.Up);
            }
            else if (Di.y < -0.15f)
            {
                ExecuteAttack(DI.Down);
            }
            else if (Di.x != 0)
            {
                ExecuteAttack(DI.Side);
            }
        }
        
    }
    public void ExecuteAttack(DI directionalInput)
    {
        switch (directionalInput)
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
        StartCoroutine(GrandmaCooldown(refreshCooldown));
    }
    public void SideG()
    {
        attacks[1].GetComponent<Wolf>().isFlipped = _isPlayerFlipped;
        if (_isPlayerFlipped)
        {
            Vector3 positionToSpawn = spawnPoints[1].transform.position;

            attacks[1].transform.position = new Vector3(
                -positionToSpawn.x,
                positionToSpawn.y,
                positionToSpawn.z
            );
            
        }
        else
        {
            attacks[1].transform.position = spawnPoints[0].transform.position;
        }
        attacks[1].SetActive(true);
        StartCoroutine(GrandmaCooldown(refreshCooldown));
    }

    public void UpG()
    {
        attacks[2].GetComponent<Wolf>().isFlipped = _isPlayerFlipped;
        if (_isPlayerFlipped)
        {
            Vector3 positionToSpawn = spawnPoints[2].transform.position;

            attacks[2].transform.position = new Vector3(
                -positionToSpawn.x,
                positionToSpawn.y,
                positionToSpawn.z
            );

        }
        else
        {
            attacks[2].transform.position = spawnPoints[2].transform.position;
        }
        attacks[2].SetActive(true);
        StartCoroutine(GrandmaCooldown(refreshCooldown));
    }

    public void DownG()
    {
        attacks[3].GetComponent<Wolf>().isFlipped = _isPlayerFlipped;
        if (_isPlayerFlipped)
        {
            Vector3 positionToSpawn = spawnPoints[3].transform.position;

            attacks[3].transform.position = new Vector3(
                -positionToSpawn.x,
                positionToSpawn.y,
                positionToSpawn.z
            );

        }
        else
        {
            attacks[3].transform.position = spawnPoints[3].transform.position;
        }
        attacks[3].SetActive(true);
        StartCoroutine(GrandmaCooldown(refreshCooldown));
    }

    public IEnumerator GrandmaCooldown(float cd)
    {
        canCast = false;
        yield return new WaitForSeconds(cd);
        canCast = true;
        
    }
}
