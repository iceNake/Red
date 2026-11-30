using System;
using UnityEngine;

public class RoomReward : MonoBehaviour
{
    private int _clusterID;
    private bool _collected;

    public void Init(int clusterID)
    {
        _clusterID = clusterID;
        _collected = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_collected) return;
        
        Player player = other.GetComponentInParent<Player>();

        if (player != null)
        {
            _collected = true;
            GameEvents.OnRoomRewardCollected?.Invoke(_clusterID);
            gameObject.SetActive(false);
        }
    }
}
